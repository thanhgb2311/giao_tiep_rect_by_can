#include"can.h"
#include "fsl_debug_console.h"
#include "fsl_mcan.h"
#include "board.h"
#include "app.h"
#include "stdlib.h"
//volatile bool rxComplete = false;
 //volatile bool txComplete = false;
// uint32_t txIdentifier;
//uint32_t rxIdentifier;
// #define CMD_NUM 37u
#ifndef USE_IMPROVED_TIMING_CONFIG
#define USE_IMPROVED_TIMING_CONFIG 1
#endif
// mcan_handle_t mcanHandle;
 uint32_t R_System_DC_side_Voltag;
 uint32_t R_System_DC_side_Total_Current;
 uint16_t R_System_Power_module_number;

 uint32_t R_Power_module_DC_side_Voltage;
 uint32_t R_Power_module_DC_side_current;
 uint32_t R_AC_AB_line_Voltage;
 uint32_t R_AC_BC_line_Voltage;
 uint32_t R_AC_CA_line_Voltage;
 uint32_t R_Power_module_Ambient_temperature;
 uint8_t  R_Power_module_status2;
 uint8_t  R_Power_module_status1;
 uint8_t  R_Power_module_status0;
 uint8_t  R_Inverter_Status2;
 uint8_t  R_Inverter_Status1;
 uint8_t  R_Inverter_Status0;
 uint16_t R_module_group_number;
 uint32_t R_DC_max_output_voltage;
 uint32_t R_DC_min_output_voltage;
 uint32_t R_DC_max_output_current;
 uint32_t R_DC_rated_output_power;
 uint32_t R_AC_A_phase_Voltage;
 uint32_t R_AC_B_phase_Voltage;
 uint32_t R_AC_C_phase_Voltage;
 uint32_t R_AC_A_phase_current;
 uint32_t R_AC_B_phase_current;
 uint32_t R_AC_C_phase_current;
 uint32_t R_AC_frequency;
 uint32_t R_Total_active_power;
 uint32_t R_AC_A_phase_active_power;
 uint32_t R_AC_B_phase_active_power;
 uint32_t R_AC_C_phase_active_power;
 uint32_t R_Total_reactive_power;
 uint32_t R_AC_A_phase_reactive_power;
 uint32_t R_AC_B_phase_reactive_power;
 uint32_t R_AC_C_phase_reactive_power;
 uint32_t R_Total_apparent_power;
 uint32_t R_AC_A_phase_apparent_power;
 uint32_t R_AC_B_phase_apparent_power;
 uint32_t R_AC_C_phase_apparent_power;
 uint32_t R_PM_DC_high_voltage_side_voltage;
 uint32_t R_PM_DC_high_voltage_side_current;
/*******************************************************************************
 * Definitions
 ******************************************************************************/


/*******************************************************************************
 * Prototypes
 ******************************************************************************/

/*******************************************************************************
 * Variables
 ******************************************************************************/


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


/*!
 * @brief Main function
 */




//void can_init(mcan_handle_t *mcanHandle,void (*mcan_callback)(CAN_Type *,mcan_handle_t *,status_t,uint32_t,void *))
    //         {
    //             mcan_memory_config_t memoryConfig          = {0};
    //             mcan_frame_filter_config_t rxFilter        = {0};
    //             mcan_std_filter_element_config_t stdFilter = {0};
    //             mcan_config_t mcanConfig;

    //         #if (defined(USE_EXT_FILTER) && USE_EXT_FILTER)
    //             mcan_frame_filter_config_t extRxFilter     = {0};
    //             mcan_ext_filter_element_config_t extFilter = {0};
    //         #endif
    //             mcan_rx_fifo_config_t rxFifo0    = {0};
    //             mcan_tx_buffer_config_t txBuffer = {0};


    //             uint8_t cnt        = 0;

    //             /* Initialize board hardware. */            

    //             /* Select mailbox ID. */

    //                 // txIdentifier = 0x321U;
    //                 //rxIdentifier = 0x123U;
    //              /* Get MCAN module default Configuration. */
    // /*
    //  * mcanConfig.baudRate               = 500000U;
    //  * mcanConfig.baudRateFD             = 2000000U;
    //  * mcanConfig.enableCanfdNormal      = false;
    //  * mcanConfig.enableCanfdSwitch      = false;
    //  * mcanConfig.enableLoopBackInt      = false;
    //  * mcanConfig.enableLoopBackExt      = false;
    //  * mcanConfig.enableBusMon           = false;
    //  */
    //             MCAN_GetDefaultConfig(&mcanConfig);
    //         #if (defined(USE_CANFD) && USE_CANFD)
    //             /* Enable Bit Rate Switch to make baudRateD make sense.*/
    //             mcanConfig.enableCanfdSwitch = true;
    //         #endif

    //         #if (defined(USE_IMPROVED_TIMING_CONFIG) && USE_IMPROVED_TIMING_CONFIG)
    //             mcan_timing_config_t timing_config;
    //             memset(&timing_config, 0, sizeof(timing_config));
    //         #if (defined(USE_CANFD) && USE_CANFD)
    //             if (MCAN_FDCalculateImprovedTimingValues(mcanConfig.baudRateA, mcanConfig.baudRateD, MCAN_CLK_FREQ, &timing_config))
    //             {
    //                 /* Update the improved timing configuration*/
    //                 memcpy(&(mcanConfig.timingConfig), &timing_config, sizeof(mcan_timing_config_t));
    //             }
    //             else
    //             {
    //                 PRINTF("No found Improved Timing Configuration. Just used default configuration\r\n\r\n");
    //             }
    //         #else
    //             if (MCAN_CalculateImprovedTimingValues(mcanConfig.baudRateA, MCAN_CLK_FREQ, &timing_config))
    //             {
    //                 /* Update the improved timing configuration*/
    //                 memcpy(&(mcanConfig.timingConfig), &timing_config, sizeof(mcan_timing_config_t));
    //             }
    //             else
    //             {
    //                 PRINTF("No found Improved Timing Configuration. Just used default configuration\r\n\r\n");
    //             }
    //         #endif
    //         #endif

    //             MCAN_Init(EXAMPLE_MCAN, &mcanConfig, MCAN_CLK_FREQ);

    //             memoryConfig.baseAddr = (uint32_t)msgRam;
    //             /* STD filter config. */
    //             rxFilter.address          = STD_FILTER_OFS;
    //             rxFilter.idFormat         = kMCAN_FrameIDExtend;
    //             rxFilter.listSize         = 1U;
    //             rxFilter.nmFrame          = kMCAN_reject0;
    //             rxFilter.remFrame         = kMCAN_rejectFrame;
    //             memoryConfig.stdFilterCfg = &rxFilter;
    //         #if (defined(USE_EXT_FILTER) && USE_EXT_FILTER)
    //             /* EXT filter config. */
    //             extRxFilter.address       = EXT_FILTER_OFS;
    //             extRxFilter.idFormat      = kMCAN_FrameIDExtend;
    //             extRxFilter.listSize      = 1U;
    //             extRxFilter.nmFrame       = kMCAN_reject0;
    //             extRxFilter.remFrame      = kMCAN_rejectFrame;
    //             memoryConfig.extFilterCfg = &extRxFilter;
    //         #endif
    //             /* RX fifo0 config. */
    //             rxFifo0.address       = RX_FIFO0_OFS;
    //             rxFifo0.elementSize   = 1U;
    //             rxFifo0.watermark     = 0;
    //             rxFifo0.opmode        = kMCAN_FifoBlocking;
    //             rxFifo0.datafieldSize = kMCAN_8ByteDatafield;
    //         #if (defined(USE_CANFD) && USE_CANFD)
    //             rxFifo0.datafieldSize = BYTES_IN_MB;
    //         #endif
    //             memoryConfig.rxFifo0Cfg = &rxFifo0;
    //             /* TX buffer config. */
    //             txBuffer.address       = TX_BUFFER_OFS;
    //             txBuffer.dedicatedSize = 1U;
    //             txBuffer.fqSize        = 0;
    //             txBuffer.datafieldSize = kMCAN_8ByteDatafield;
    //         #if (defined(USE_CANFD) && USE_CANFD)
    //             txBuffer.datafieldSize = BYTES_IN_MB;
    //         #endif
    //             memoryConfig.txBufferCfg = &txBuffer;
    //             /* Set Message RAM config and clear memory to avoid BEU/BEC error. */
    //             memset((void *)msgRam, 0, MSG_RAM_SIZE * sizeof(uint8_t));
    //             status_t status;

    //             status = MCAN_SetMessageRamConfig(EXAMPLE_MCAN, &memoryConfig);
    //             //if (kStatus_Success != MCAN_SetMessageRamConfig(EXAMPLE_MCAN, &memoryConfig))
    //             if(status != kStatus_Success)
    //             {
    //                 PRINTF("MCAN Message RAM configuration failed, please check parameters!\r\n");
    //                 while (1)
    //                 {
    //                 }
                    
    //             }

    //             /* Filling Standard ID filter element with Classic filter mode, which only filter matching ID. */
    //             stdFilter.sfec  = kMCAN_storeinFifo0;
    //             stdFilter.sft   = kMCAN_classic;
    //             stdFilter.sfid1 = 0x123u;
    //             stdFilter.sfid2 = 0;
    //             MCAN_SetSTDFilterElement(EXAMPLE_MCAN, &rxFilter, &stdFilter, 0);
    //         #if (defined(USE_EXT_FILTER) && USE_EXT_FILTER)
    //             /* Filling extended ID filter element with range filter (0x0 ~ 0x1FFFFFFF) mode, which make it actually accept all
    //             * extended frame. */
    //             extFilter.efec  = kMCAN_storeinFifo0;
    //             extFilter.eft   = kMCAN_range;
    //             extFilter.efid1 = 0;
    //             extFilter.efid2 = 0x1FFFFFFFU;
    //             MCAN_SetEXTFilterElement(EXAMPLE_MCAN, &extRxFilter, &extFilter, 0);
    //         #endif

    //             /* Create MCAN handle structure and set call back function. */
    //             MCAN_TransferCreateHandle(EXAMPLE_MCAN, mcanHandle, mcan_callback, NULL);
    //                 /* Config TX frame data. */
                    

//            }
void Send_can(mcan_handle_t *mcanHandle,uint8_t tx_data[CAN_DATASIZE],rect_id id_rect)

{


	uint32_t can_id;
	  mcan_buffer_transfer_t txXfer;
	            mcan_tx_buffer_frame_t txFrame;
	            mcan_fifo_transfer_t rxXfer;
	            mcan_rx_buffer_frame_t rxFrame;
	can_id = 0;
	can_id |= (id_rect.err    & 0x7)<<26;
	can_id |= (id_rect.device & 0xF)  << 22;
	can_id |= (id_rect.cmd    & 0x3F) << 16;
	can_id |= (id_rect.da     & 0xFF) << 8;
	can_id |= (id_rect.sa     & 0xFF);


            //            GETCHAR();                    
            #if (defined(USE_EXT_FILTER) && USE_EXT_FILTER)
                    txFrame.xtd = kMCAN_FrameIDExtend;
                    txFrame.id  = id;
            #else
                    txFrame.xtd = kMCAN_FrameIDExtend;
                    txFrame.id  = can_id;
            #endif
                    txFrame.rtr  = kMCAN_FrameTypeData;
                    txFrame.fdf  = 0;
                    txFrame.brs  = 0;
                    txFrame.dlc  = 8U;
                    txFrame.data = tx_data;
                    txFrame.size = CAN_DATASIZE;
            #if (defined(USE_CANFD) && USE_CANFD)
                    txFrame.fdf = 1;
                    txFrame.brs = 1;
                    txFrame.dlc = DLC;
            #endif
                    txXfer.frame     = &txFrame;
                    txXfer.bufferIdx = 0;
                 MCAN_TransferSendNonBlocking(EXAMPLE_MCAN,mcanHandle, &txXfer);

                }
                

void data_process(uint8_t data[CAN_DATASIZE]){
    switch (data[0])
    {
    case 0x10:
            switch (data[1])
            {
            case 0x01:
                memcpy(&R_System_DC_side_Voltag, &data[4], sizeof(uint32_t));
                break;
            case 0x02:
                memcpy(&R_System_DC_side_Total_Current, &data[4], sizeof(uint32_t));
                break;
            case 0x10:
                memcpy(&R_System_Power_module_number, &data[6], sizeof(uint16_t));
                break;
            default:
                break;
            }
        break;
    case 0x11:
            switch (data[1])
            {
            case 0x01:
                memcpy(&R_Power_module_DC_side_Voltage , &data[4], sizeof(uint32_t));
                break;
            case 0x02:
                memcpy(&R_Power_module_DC_side_current, &data[4], sizeof(uint32_t));
                break;
            case 0x03:
                memcpy(&R_AC_AB_line_Voltage, &data[4], sizeof(uint32_t));
                break;
            case 0x04:
                memcpy(&R_AC_BC_line_Voltage, &data[4], sizeof(uint32_t));
                break;
            case 0x05:
                memcpy(&R_AC_CA_line_Voltage, &data[4], sizeof(uint32_t));
                break;
            case 0x06:
                memcpy(&R_Power_module_Ambient_temperature, &data[4], sizeof(uint32_t));
                break;
            case 0x10:
                memcpy(&R_Power_module_status2, &data[5], sizeof(uint8_t));
                memcpy(&R_Power_module_status1, &data[6], sizeof(uint8_t));
                memcpy(&R_Power_module_status0, &data[7], sizeof(uint8_t));
                break;
                case 0x11:
                memcpy(&R_Inverter_Status2, &data[5], sizeof(uint8_t));
                memcpy(&R_Inverter_Status1, &data[6], sizeof(uint8_t));
                memcpy(&R_Inverter_Status0, &data[7], sizeof(uint8_t));
                break;
            case 0x20:
                memcpy(&R_module_group_number, &data[6], sizeof(uint16_t));
                break;
            case 0x30:
                memcpy(&R_DC_max_output_voltage, &data[4], sizeof(uint32_t));
                break;
            case 0x31:
                memcpy(&R_DC_min_output_voltage, &data[4], sizeof(uint32_t));
                break;
            case 0x32:
                memcpy(&R_DC_max_output_current, &data[4], sizeof(uint32_t));
                break;
            case 0x33:  
                memcpy(&R_DC_rated_output_power, &data[4], sizeof(uint32_t));
                break;

            default:
                break;
            }
        break;
    case 0x21:
        switch (data[1])
            {
            case 0x01:
                memcpy(&R_AC_A_phase_Voltage , &data[4], sizeof(uint32_t));
                break;
            case 0x02:
                memcpy(&R_AC_B_phase_Voltage, &data[4], sizeof(uint32_t));
                break;
            case 0x03:
                memcpy(&R_AC_C_phase_Voltage, &data[4], sizeof(uint32_t));
                break;
            case 0x04:
                memcpy(&R_AC_A_phase_current, &data[4], sizeof(uint32_t));
                break;
            case 0x05:
                memcpy(&R_AC_B_phase_current, &data[4], sizeof(uint32_t));
                break;
            case 0x06:
                memcpy(&R_AC_C_phase_current, &data[4], sizeof(uint32_t));
                break;
            case 0x07:
                memcpy(&R_AC_frequency, &data[4], sizeof(uint32_t));
                break;
            case 0x08:
                memcpy(&R_Total_active_power, &data[4], sizeof(uint32_t));
                break;
            case 0x09:
                memcpy(&R_AC_A_phase_active_power, &data[4], sizeof(uint32_t));
                break;
            case 0x0A:
                memcpy(&R_AC_B_phase_active_power, &data[4], sizeof(uint32_t));
                break;
            case 0x0B:
                memcpy(&R_AC_C_phase_active_power , &data[4], sizeof(uint32_t));
                break;
            case 0x0C:
                memcpy(&R_Total_reactive_power, &data[4], sizeof(uint32_t));
                break;
            case 0x0D:
                memcpy(&R_AC_A_phase_reactive_power, &data[4], sizeof(uint32_t));
                break;
            case 0x0E:
                memcpy(&R_AC_B_phase_reactive_power, &data[4], sizeof(uint32_t));
                break;
            case 0x0F:
                memcpy(&R_AC_C_phase_reactive_power, &data[4], sizeof(uint32_t));
                break;
            case 0x10:
                memcpy(&R_Total_apparent_power, &data[4], sizeof(uint32_t));
                break;
            case 0x11:
                memcpy(&R_AC_A_phase_apparent_power, &data[4], sizeof(uint32_t));
                break;
            case 0x12:
                memcpy(&R_AC_B_phase_apparent_power, &data[4], sizeof(uint32_t));
                break;
            case 0x13:
                memcpy(&R_AC_C_phase_apparent_power, &data[4], sizeof(uint32_t));
                break;
            default:
                break;
            }
        break;
    case 0x41:
        switch (data[1])
            {
            case 0x01:
                memcpy(&R_PM_DC_high_voltage_side_voltage, &data[4], sizeof(uint32_t));
                break;
            case 0x02:
                memcpy(&R_PM_DC_high_voltage_side_current, &data[4], sizeof(uint32_t));
                break;
            default:
                break;
            }
        break;
    default:
        break;
    }
}

// void send_all_cmd(mcan_handle_t *mcanHandle,rect_id id_rect)
// {   
//     uint8_t tx_data[CAN_DATASIZE];
//     for(int i=0;i<CMD_NUM;i++)
// {
//     memset(tx_data, 0, sizeof(uint8_t) * CAN_DATASIZE);
//     tx_data[0] = cmd_table[i][0];
//     tx_data[1] = cmd_table[i][1];
//     Send_can(mcanHandle,tx_data,id_rect);
//     SDK_DelayAtLeastUs(20000,CLOCK_GetFreq(kCLOCK_CoreSysClk));

// }
    

// }




