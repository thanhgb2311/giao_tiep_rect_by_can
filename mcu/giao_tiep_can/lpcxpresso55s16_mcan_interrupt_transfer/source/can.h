#ifndef CAN_H
#define CAN_H
#include "app.h"
#include <stdint.h>
#include "fsl_mcan.h"
#include "fsl_debug_console.h"
#include "fsl_mcan.h"
#include "board.h"
#include "app.h"
#include "stdlib.h"
#include "app.h"
#include "rect.h"
#ifndef USE_EXT_FILTER
#define USE_EXT_SFILTER 1
#endif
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
void Send_can(mcan_handle_t *mcanHandle,uint8_t tx_data[CAN_DATASIZE],rect_id id_rect);
// void can_init(mcan_handle_t *mcanHandle,void (*mcan_callback)(CAN_Type *,mcan_handle_t *,status_t,uint32_t,void *));
void data_process(uint8_t data[CAN_DATASIZE]);
//void send_all_cmd(mcan_handle_t *mcanHandle,rect_id id_rect);
#endif
