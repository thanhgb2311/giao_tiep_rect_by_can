/*
 * Copyright (c) 2016, Freescale Semiconductor, Inc.
 * Copyright 2016-2022 NXP
 *
 * SPDX-License-Identifier: BSD-3-Clause
 */
#include <assert.h>
#include <stdio.h>
#include <string.h>
#include "fsl_debug_console.h"
#include "fsl_mcan.h"
#include "board.h"
#include "app.h"
#include "stdlib.h"
#include "can.h"
#include "rect.h"

#include "FreeRTOS.h"
#include "task.h"
#include "timers.h"
#include "queue.h"
#include "fsl_device_registers.h"
#include "fsl_debug_console.h"

#ifndef USE_EXT_FILTER
#define USE_EXT_FILTER 1
#endif
/*******************************************************************************
 * Definitions
 ******************************************************************************/
#define STD_FILTER_OFS 0x0
#if (defined(USE_EXT_FILTER) && USE_EXT_FILTER)
#define EXT_FILTER_OFS 0x4
#endif
#define RX_FIFO0_OFS 0x10U
#if (defined(USE_CANFD) && USE_CANFD)
#define TX_BUFFER_OFS 0x60U
#else
#define TX_BUFFER_OFS 0x20U
#endif
#define MSG_RAM_SIZE (TX_BUFFER_OFS + 8 + CAN_DATASIZE)
#define SW_TIMER_PERIOD_MS (10000 / portTICK_PERIOD_MS)

#define MAX_QUEUE_LENGTH 8

static QueueHandle_t log_queue = NULL;
static void task_send_cmd(void *pvParameters);
void send_all_cmd_queue(void);
const uint8_t cmd_table[][2] =
{  
    {0x10,0x01},
    {0x10,0x02},
    {0x10,0x10},
    {0x11,0x01},
    {0x11,0x02},
    {0x11,0x03},
    {0x11,0x04},
    {0x11,0x05},
    {0x11,0x06},
    {0x11,0x10},
    {0x11,0x11},
    {0x11,0x20},
    {0x11,0x30},
    {0x11,0x31},
    {0x11,0x32},
    {0x11,0x33},
    {0x21,0x01},
    {0x21,0x02},
    {0x21,0x03},
    {0x21,0x04},
    {0x21,0x05},
    {0x21,0x06},
    {0x21,0x07},
    {0x21,0x08},
    {0x21,0x09},
    {0x21,0x0A},
    {0x21,0x0B},
    {0x21,0x0C},
    {0x21,0x0D},
    {0x21,0x0E},
    {0x21,0x0F},
    {0x21,0x10},
    {0x21,0x11},
    {0x21,0x12},
    {0x21,0x13},
    {0x41,0x01},
    {0x41,0x02},
};
/*******************************************************************************
 * Prototypes
 ******************************************************************************/
/* The callback function. */

/*******************************************************************************
 * Prototypes
 ******************************************************************************/

/*******************************************************************************
 * Variables
 ******************************************************************************/
volatile bool txComplete = false;
volatile bool rxComplete = false;
mcan_tx_buffer_frame_t txFrame;
mcan_rx_buffer_frame_t rxFrame;
uint8_t tx_data[CAN_DATASIZE];
uint8_t rx_data[CAN_DATASIZE];
mcan_handle_t mcanHandle;
mcan_buffer_transfer_t txXfer;  
mcan_fifo_transfer_t rxXfer;
uint32_t txIdentifier;
uint32_t rxIdentifier;



#ifndef MSG_RAM_BASE
/* The MCAN IP stipulates that the Message RAM start address must align with 0x10000, but in some devices, the single
 * available RAM block size is less than this value, so we must try to place the Message RAM variables at the start of
 * the RAM block to avoid memory overflow during link application. By default, the data section is before of the bss
 * section, so adds the initial value for Message RAM variables to confirm it be placed in the data section, and it must
 * be initialized with 0 before used. */
#if defined(__CC_ARM) || defined(__ARMCC_VERSION)
/* The KEIL --sort=algorithm only impacts code sections, and the data sections is sorted by name, so by specifying the
 * memory as .data to ensure that it is put in the first place of RAM. */
__attribute__((aligned(1U << CAN_MRBAf_BA_SHIFT), section(".data"))) uint8_t msgRam[MSG_RAM_SIZE] = {1U};
#else
SDK_ALIGN(uint8_t msgRam[MSG_RAM_SIZE], 1U << CAN_MRBA_BA_SHIFT) = {1U};
#endif
#else
#define msgRam MSG_RAM_BASE
#endif

/*******************************************************************************
 * Code
 ******************************************************************************/
/*!
 * @brief MCAN Call Back function
 */
mcan_config_t mcanConfig;
  mcan_memory_config_t memoryConfig          = {0};
  mcan_frame_filter_config_t rxFilter        = {0};
  mcan_std_filter_element_config_t stdFilter = {0};
#if (defined(USE_EXT_FILTER) && USE_EXT_FILTER)
  mcan_frame_filter_config_t extRxFilter     = {0};
  mcan_ext_filter_element_config_t extFilter = {0};
#endif
  mcan_rx_fifo_config_t rxFifo0    = {0};
  mcan_tx_buffer_config_t txBuffer = {0};
  uint8_t node_type;
  uint8_t numMessage = 0;
  uint8_t cnt        = 0;
  static void SwTimerCallback(TimerHandle_t xTimer);
static void mcan_callback(CAN_Type *base, mcan_handle_t *handle, status_t status, uint32_t result, void *userData)
{
    switch (status)
    {
        case kStatus_MCAN_RxFifo0Idle:
        {
            rxComplete = true;
             memset(rx_data, 0, sizeof(uint8_t) * CAN_DATASIZE);
//           if(rxFrame.id&(0x01<<26))
//           {
//        	   break;
//           }
             memcpy(rx_data, rxFrame.data, rxFrame.size);
            data_process(rx_data);
        }
        break;

        case kStatus_MCAN_TxIdle:
        {
            txComplete = true;
        }
        break;

        default:
            break;
    }
}

/*!
 * @brief Main function
 */
int main(void)
{

    TimerHandle_t SwTimerHandle = NULL;

    /* Initialize board hardware. */
    BOARD_InitHardware();

    /* Get MCAN module default Configuration. */
    /*
     * mcanConfig.baudRate               = 500000U;
     * mcanConfig.baudRateFD             = 2000000U;
     * mcanConfig.enableCanfdNormal      = false;
     * mcanConfig.enableCanfdSwitch      = false;
     * mcanConfig.enableLoopBackInt      = false;
     * mcanConfig.enableLoopBackExt      = false;
     * mcanConfig.enableBusMon           = false;
     */
    MCAN_GetDefaultConfig(&mcanConfig);
#if (defined(USE_CANFD) && USE_CANFD)
    /* Enable Bit Rate Switch to make baudRateD make sense.*/
    mcanConfig.enableCanfdSwitch = true;
#endif

#if (defined(USE_IMPROVED_TIMING_CONFIG) && USE_IMPROVED_TIMING_CONFIG)
    mcan_timing_config_t timing_config;
    memset(&timing_config, 0, sizeof(timing_config));
#if (defined(USE_CANFD) && USE_CANFD)
    if (MCAN_FDCalculateImprovedTimingValues(mcanConfig.baudRateA, mcanConfig.baudRateD, MCAN_CLK_FREQ, &timing_config))
    {
        /* Update the improved timing configuration*/
        memcpy(&(mcanConfig.timingConfig), &timing_config, sizeof(mcan_timing_config_t));
    }
    else
    {
        PRINTF("No found Improved Timing Configuration. Just used default configuration\r\n\r\n");
    }
#else
    if (MCAN_CalculateImprovedTimingValues(mcanConfig.baudRateA, MCAN_CLK_FREQ, &timing_config))
    {
        /* Update the improved timing configuration*/
        memcpy(&(mcanConfig.timingConfig), &timing_config, sizeof(mcan_timing_config_t));
    }
    else
    {
        PRINTF("No found Improved Timing Configuration. Just used default configuration\r\n\r\n");
    }
#endif
#endif
    MCAN_Init(EXAMPLE_MCAN, &mcanConfig, MCAN_CLK_FREQ);

    memoryConfig.baseAddr = (uint32_t)msgRam;
    /* STD filter config. */
    rxFilter.address          = STD_FILTER_OFS;
    rxFilter.idFormat         = kMCAN_FrameIDExtend;
    rxFilter.listSize         = 1U;
    rxFilter.nmFrame          = kMCAN_reject0;
    rxFilter.remFrame         = kMCAN_rejectFrame;
    memoryConfig.stdFilterCfg = &rxFilter;
#if (defined(USE_EXT_FILTER) && USE_EXT_FILTER)
    /* EXT filter config. */
    extRxFilter.address       = EXT_FILTER_OFS;
    extRxFilter.idFormat      = kMCAN_FrameIDExtend;
    extRxFilter.listSize      = 1U;
    extRxFilter.nmFrame       = kMCAN_reject0;
    extRxFilter.remFrame      = kMCAN_rejectFrame;
    memoryConfig.extFilterCfg = &extRxFilter;
#endif
    /* RX fifo0 config. */
    rxFifo0.address       = RX_FIFO0_OFS;
    rxFifo0.elementSize   = 1U;
    rxFifo0.watermark     = 0;
    rxFifo0.opmode        = kMCAN_FifoBlocking;
    rxFifo0.datafieldSize = kMCAN_8ByteDatafield;
#if (defined(USE_CANFD) && USE_CANFD)
    rxFifo0.datafieldSize = BYTES_IN_MB;
#endif
    memoryConfig.rxFifo0Cfg = &rxFifo0;
    /* TX buffer config. */
    txBuffer.address       = TX_BUFFER_OFS;
    txBuffer.dedicatedSize = 1U;
    txBuffer.fqSize        = 0;
    txBuffer.datafieldSize = kMCAN_8ByteDatafield;
#if (defined(USE_CANFD) && USE_CANFD)
    txBuffer.datafieldSize = BYTES_IN_MB;
#endif
    memoryConfig.txBufferCfg = &txBuffer;
    /* Set Message RAM config and clear memory to avoid BEU/BEC error. */
    memset((void *)msgRam, 0, MSG_RAM_SIZE * sizeof(uint8_t));
    if (kStatus_Success != MCAN_SetMessageRamConfig(EXAMPLE_MCAN, &memoryConfig))
    {
        PRINTF("MCAN Message RAM configuration failed, please check parameters!\r\n");
        return -1;
    }

    /* Filling Standard ID filter element with Classic filter mode, which only filter matching ID. */
    stdFilter.sfec  = kMCAN_storeinFifo0;
    stdFilter.sft   = kMCAN_classic;
    stdFilter.sfid1 = rxIdentifier;
    stdFilter.sfid2 = 0x7FFU;
    MCAN_SetSTDFilterElement(EXAMPLE_MCAN, &rxFilter, &stdFilter, 0);
#if (defined(USE_EXT_FILTER) && USE_EXT_FILTER)
    /* Filling extended ID filter element with range filter (0x0 ~ 0x1FFFFFFF) mode, which make it actually accept all
     * extended frame. */
    extFilter.efec  = kMCAN_storeinFifo0;
    extFilter.eft   = kMCAN_range;
    extFilter.efid1 = 0x0123456u;
    extFilter.efid2 = 0x1FFFFFFFU;
    MCAN_SetEXTFilterElement(EXAMPLE_MCAN, &extRxFilter, &extFilter, 0);
#endif

    /* Create MCAN handle structure and set call back function. */
    MCAN_TransferCreateHandle(EXAMPLE_MCAN, &mcanHandle, mcan_callback, NULL);

        /* Config TX frame data. */
        memset(tx_data, 0, sizeof(uint8_t) * CAN_DATASIZE);


         log_queue = xQueueCreate(80, CAN_DATASIZE);
    /* Enable queue view in MCUX IDE FreeRTOS TAD plugin. */
    if (log_queue != NULL)
    {
        vQueueAddToRegistry(log_queue, "LogQ");
    }
      if (xTaskCreate(task_send_cmd, "TASK_SEND_CMD", configMINIMAL_STACK_SIZE + 166, NULL, tskIDLE_PRIORITY + 2, NULL) !=
        pdPASS)
    {
        PRINTF("Task creation failed!.\r\n");
        while (1)
            ;
    }


            /* Init board hardware. */
            BOARD_InitHardware();
            SystemCoreClockUpdate();
            /* Create the software timer. */
          SwTimerHandle = xTimerCreate("SwTimer",          /* Text name. */
                                       SW_TIMER_PERIOD_MS, /* Timer period. */
                                       pdTRUE,             /* Enable auto reload. */
                                       0,                  /* ID is not used. */
                                       SwTimerCallback);   /* The callback function. */
            /* Start timer. */
           xTimerStart(SwTimerHandle, 0);
           /* Start scheduling. */
           vTaskStartScheduler();
           for (;;)
               ;
    while (1)
    {

    		    // Send_can(&mcanHandle,tx_data,id,0x11,0x02);
    	    //     rxFrame.size = CAN_DATASIZE;
    	    //     rxXfer.frame = &rxFrame;
    	    //     MCAN_TransferReceiveFifoNonBlocking(EXAMPLE_MCAN, 0, &mcanHandle, &rxXfer);

    	    //     while (!rxComplete)
    	    //               {
    	    //               }
    	    //               rxComplete = false;
    	    //   memcpy(&tx_data[4], &R_System_DC_side_Total_Current, sizeof(uint32_t));
    	    //  Send_can(&mcanHandle,tx_data,id,0x11,0x02);
//    	     SDK_DelayAtLeastUs(10000000,CLOCK_GetFreq(kCLOCK_CoreSysClk));
//           rxFrame.size = CAN_DATASIZE;
//           rxXfer.frame = &rxFrame;
//           MCAN_TransferReceiveFifoNonBlocking(EXAMPLE_MCAN, 0, &mcanHandle, &rxXfer);
//           while (!rxComplete)
//           {
//           }
//           rxComplete = false;
    }
}

static void SwTimerCallback(TimerHandle_t xTimer)
{

	    send_all_cmd_queue();

}
static void task_send_cmd(void *pvParameters)
{
    uint8_t data[CAN_DATASIZE + 1];
    while (1)
    {
        rect_id id;
	    		    id.err=0;
	    		    id.device=0x0B;
	    		    id.cmd=0x23;
	    		    id.da=0x00;
	    		    id.sa=0xF0;
        if (xQueueReceive(log_queue, data, portMAX_DELAY) != pdTRUE)
        {
            PRINTF("Failed to receive queue.\r\n");
        }
        Send_can(&mcanHandle,data,id);
        SDK_DelayAtLeastUs(10000,CLOCK_GetFreq(kCLOCK_CoreSysClk));
        // rxFrame.size = CAN_DATASIZE;
        //   rxXfer.frame = &rxFrame;
        //   MCAN_TransferReceiveFifoNonBlocking(EXAMPLE_MCAN, 0, &mcanHandle, &rxXfer);
        //   while (!rxComplete)
        //   {
        //   }
        //   rxComplete = false;
    }
}

void send_all_cmd_queue(void)
{   
    uint8_t tx_data[CAN_DATASIZE];
    for(int i=0;i<CMD_NUM;i++)
{
    memset(tx_data, 0, sizeof(uint8_t) * CAN_DATASIZE);
    tx_data[0] = cmd_table[i][0];
    tx_data[1] = cmd_table[i][1];
    xQueueSend(log_queue, tx_data, 0);

}
}




