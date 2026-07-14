#include"can.h"
#include "fsl_debug_console.h"
#include "fsl_mcan.h"
#include "board.h"
#include "app.h"
#include "fsl_usart.h"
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



void memcpy32(uint32_t *b,uint8_t *a,uint8_t c){
	*b =
	    ((uint32_t)a[0] << 24) |
	    ((uint32_t)a[1] << 16) |
	    ((uint32_t)a[2] << 8 ) |
	    ((uint32_t)a[3]);
}
void memcpy16(uint16_t *b,uint8_t *a,uint8_t c){
	*b =
	    ((uint32_t)a[0] << 8 ) |
	    ((uint32_t)a[1]);
}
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
                memcpy32(&R_System_DC_side_Voltag, &data[4], sizeof(uint32_t));
                break;
            case 0x02:
                memcpy32(&R_System_DC_side_Total_Current, &data[4], sizeof(uint32_t));
                break;
            case 0x10:
                memcpy16(&R_System_Power_module_number, &data[6], sizeof(uint16_t));
                break;
            default:
                break;
            }
        break;
    case 0x11:
            switch (data[1])
            {
            case 0x01:
                memcpy32(&R_Power_module_DC_side_Voltage , &data[4], sizeof(uint32_t));
                break;
            case 0x02:
                memcpy32(&R_Power_module_DC_side_current, &data[4], sizeof(uint32_t));
                break;
            case 0x03:
                memcpy32(&R_AC_AB_line_Voltage, &data[4], sizeof(uint32_t));
                break;
            case 0x04:
                memcpy32(&R_AC_BC_line_Voltage, &data[4], sizeof(uint32_t));
                break;
            case 0x05:
                memcpy32(&R_AC_CA_line_Voltage, &data[4], sizeof(uint32_t));
                break;
            case 0x06:
                memcpy32(&R_Power_module_Ambient_temperature, &data[4], sizeof(uint32_t));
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
                memcpy16(&R_module_group_number, &data[6], sizeof(uint16_t));
                break;
            case 0x30:
                memcpy32(&R_DC_max_output_voltage, &data[4], sizeof(uint32_t));
                break;
            case 0x31:
                memcpy32(&R_DC_min_output_voltage, &data[4], sizeof(uint32_t));
                break;
            case 0x32:
                memcpy32(&R_DC_max_output_current, &data[4], sizeof(uint32_t));
                break;
            case 0x33:  
                memcpy32(&R_DC_rated_output_power, &data[4], sizeof(uint32_t));
                break;

            default:
                break;
            }
        break;
    case 0x21:
        switch (data[1])
            {
            case 0x01:
                memcpy32(&R_AC_A_phase_Voltage , &data[4], sizeof(uint32_t));
                break;
            case 0x02:
                memcpy32(&R_AC_B_phase_Voltage, &data[4], sizeof(uint32_t));
                break;
            case 0x03:
                memcpy32(&R_AC_C_phase_Voltage, &data[4], sizeof(uint32_t));
                break;
            case 0x04:
                memcpy32(&R_AC_A_phase_current, &data[4], sizeof(uint32_t));
                break;
            case 0x05:
                memcpy32(&R_AC_B_phase_current, &data[4], sizeof(uint32_t));
                break;
            case 0x06:
                memcpy32(&R_AC_C_phase_current, &data[4], sizeof(uint32_t));
                break;
            case 0x07:
                memcpy32(&R_AC_frequency, &data[4], sizeof(uint32_t));
                break;
            case 0x08:
                memcpy32(&R_Total_active_power, &data[4], sizeof(uint32_t));
                break;
            case 0x09:
                memcpy32(&R_AC_A_phase_active_power, &data[4], sizeof(uint32_t));
                break;
            case 0x0A:
                memcpy32(&R_AC_B_phase_active_power, &data[4], sizeof(uint32_t));
                break;
            case 0x0B:
                memcpy32(&R_AC_C_phase_active_power , &data[4], sizeof(uint32_t));
                break;
            case 0x0C:
                memcpy32(&R_Total_reactive_power, &data[4], sizeof(uint32_t));
                break;
            case 0x0D:
                memcpy32(&R_AC_A_phase_reactive_power, &data[4], sizeof(uint32_t));
                break;
            case 0x0E:
                memcpy32(&R_AC_B_phase_reactive_power, &data[4], sizeof(uint32_t));
                break;
            case 0x0F:
                memcpy32(&R_AC_C_phase_reactive_power, &data[4], sizeof(uint32_t));
                break;
            case 0x10:
                memcpy32(&R_Total_apparent_power, &data[4], sizeof(uint32_t));
                break;
            case 0x11:
                memcpy32(&R_AC_A_phase_apparent_power, &data[4], sizeof(uint32_t));
                break;
            case 0x12:
                memcpy32(&R_AC_B_phase_apparent_power, &data[4], sizeof(uint32_t));
                break;
            case 0x13:
                memcpy32(&R_AC_C_phase_apparent_power, &data[4], sizeof(uint32_t));
                break;
            default:
                break;
            }
        break;
    case 0x41:
        switch (data[1])
            {
            case 0x01:
                memcpy32(&R_PM_DC_high_voltage_side_voltage, &data[4], sizeof(uint32_t));
                break;
            case 0x02:
                memcpy32(&R_PM_DC_high_voltage_side_current, &data[4], sizeof(uint32_t));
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




