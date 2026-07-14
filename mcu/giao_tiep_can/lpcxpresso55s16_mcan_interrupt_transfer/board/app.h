/*
 * Copyright (c) 2015, Freescale Semiconductor, Inc.
 * Copyright 2016-2019 NXP
 * All rights reserved.
 *
 * SPDX-License-Identifier: BSD-3-Clause
 */

#ifndef _APP_H_
#define _APP_H_
#include <stdint.h>
/*******************************************************************************
 * Definitions
 ******************************************************************************/
/*${macro:start}*/
#define USE_CANFD (0U)
/*
 *    CAN_DATASIZE   DLC    BYTES_IN_MB
 *    8              8      kMCAN_8ByteDatafield
 *    12             9      kMCAN_12ByteDatafield
 *    16             10     kMCAN_16ByteDatafield
 *    20             11     kMCAN_20ByteDatafield
 *    24             12     kMCAN_24ByteDatafield
 *    32             13     kMCAN_32ByteDatafield
 *    48             14     kMCAN_48ByteDatafield
 *    64             15     kMCAN_64ByteDatafield
 *
 *  CAN data size (pay load size), DLC and Bytes in Message buffer must align.
 *
 */
#define DLC         (8)
#define BYTES_IN_MB kMCAN_64ByteDatafield
#define CMD_NUM 37u
/* If not define USE_CANFD or define it 0, CAN_DATASIZE should be 8. */
#define CAN_DATASIZE (8U)
/* If user need to auto execute the improved timming configuration. */
#define USE_IMPROVED_TIMING_CONFIG (1U)
#define EXAMPLE_MCAN_IRQHandler    CAN0_IRQ0_IRQHandler
#define EXAMPLE_MCAN_IRQn          CAN0_IRQ0_IRQn
#define EXAMPLE_MCAN               CAN0
#define MCAN_CLK_FREQ              CLOCK_GetMCanClkFreq()
#define STDID_OFFSET               (18U)
#define MSG_RAM_BASE               0x04000000U
/*${macro:end}*/
#define DEMO_USART          USART0
#define DEMO_USART_CLK_SRC  kCLOCK_Flexcomm0
#define DEMO_USART_CLK_FREQ CLOCK_GetFlexCommClkFreq(0U)
#define DEMO_USART_IRQHandler FLEXCOMM0_IRQHandler
#define DEMO_USART_IRQn       FLEXCOMM0_IRQn

extern uint32_t R_System_DC_side_Voltag;
extern uint32_t R_System_DC_side_Total_Current;
extern uint16_t R_System_Power_module_number;

extern uint32_t R_Power_module_DC_side_Voltage;
extern uint32_t R_Power_module_DC_side_current;
extern uint32_t R_AC_AB_line_Voltage;
extern uint32_t R_AC_BC_line_Voltage;
extern uint32_t R_AC_CA_line_Voltage;
extern uint32_t R_Power_module_Ambient_temperature;
extern uint8_t  R_Power_module_status2;
extern uint8_t  R_Power_module_status1;
extern uint8_t  R_Power_module_status0;
extern uint8_t  R_Inverter_Status2;
extern uint8_t  R_Inverter_Status1;
extern uint8_t  R_Inverter_Status0;
extern uint16_t R_module_group_number;
extern uint32_t R_DC_max_output_voltage;
extern uint32_t R_DC_min_output_voltage;
extern uint32_t R_DC_max_output_current;
extern uint32_t R_DC_rated_output_power;
extern uint32_t R_AC_A_phase_Voltage;
extern uint32_t R_AC_B_phase_Voltage;
extern uint32_t R_AC_C_phase_Voltage;
extern uint32_t R_AC_A_phase_current;
extern uint32_t R_AC_B_phase_current;
extern uint32_t R_AC_C_phase_current;
extern uint32_t R_AC_frequency;
extern uint32_t R_Total_active_power;
extern uint32_t R_AC_A_phase_active_power;
extern uint32_t R_AC_B_phase_active_power;
extern uint32_t R_AC_C_phase_active_power;
extern uint32_t R_Total_reactive_power;
extern uint32_t R_AC_A_phase_reactive_power;
extern uint32_t R_AC_B_phase_reactive_power;
extern uint32_t R_AC_C_phase_reactive_power;
extern uint32_t R_Total_apparent_power;
extern uint32_t R_AC_A_phase_apparent_power;
extern uint32_t R_AC_B_phase_apparent_power;
extern uint32_t R_AC_C_phase_apparent_power;
extern uint32_t R_PM_DC_high_voltage_side_voltage;
extern uint32_t R_PM_DC_high_voltage_side_current;
typedef union _rect_id
{
    struct
    {
        uint32_t emty :3;
        uint32_t err : 3;
        uint32_t device : 4;
        uint32_t cmd : 6;
        uint32_t da : 8;
        uint32_t sa : 8;

    };
} rect_id;

typedef struct _rect_info
{
	uint32_t header;
	 uint32_t System_DC_side_Voltag;
	 uint32_t System_DC_side_Total_Current;
	 uint16_t System_Power_module_number;
	 uint32_t Power_module_DC_side_Voltage;
	 uint32_t Power_module_DC_side_current;
	 uint32_t AC_AB_line_Voltage;
	 uint32_t AC_BC_line_Voltage;
	 uint32_t AC_CA_line_Voltage;
	 uint32_t Power_module_Ambient_temperature;
	 uint8_t  Power_module_status2;
	 uint8_t  Power_module_status1;
	 uint8_t  Power_module_status0;
	 uint8_t  Inverter_Status2;
	 uint8_t  Inverter_Status1;
	 uint8_t  Inverter_Status0;
	 uint16_t module_group_number;
	 uint32_t DC_max_output_voltage;
	 uint32_t DC_min_output_voltage;
	 uint32_t DC_max_output_current;
	 uint32_t DC_rated_output_power;
	 uint32_t AC_A_phase_Voltage;
	 uint32_t AC_B_phase_Voltage;
	 uint32_t AC_C_phase_Voltage;
	 uint32_t AC_A_phase_current;
	 uint32_t AC_B_phase_current;
	 uint32_t AC_C_phase_current;
	 uint32_t AC_frequency;
	 uint32_t Total_active_power;
	 uint32_t AC_A_phase_active_power;
	 uint32_t AC_B_phase_active_power;
	 uint32_t AC_C_phase_active_power;
	 uint32_t Total_reactive_power;
	 uint32_t AC_A_phase_reactive_power;
	 uint32_t AC_B_phase_reactive_power;
	 uint32_t AC_C_phase_reactive_power;
	 uint32_t Total_apparent_power;
	 uint32_t AC_A_phase_apparent_power;
	 uint32_t AC_B_phase_apparent_power;
	 uint32_t AC_C_phase_apparent_power;
	 uint32_t PM_DC_high_voltage_side_voltage;
	 uint32_t PM_DC_high_voltage_side_current;
	 uint32_t end;
}rect_info;
/*******************************************************************************
 * Prototypes
 ******************************************************************************/
/*${prototype:start}*/
 
void BOARD_InitHardware(void);
/*${prototype:end}*/

#endif /* _APP_H_ */
