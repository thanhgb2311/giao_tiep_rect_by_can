#include "rect.h"
void send_cmd(mcan_handle_t *handle,rect_id id,uint8_t tx_data[CAN_DATASIZE])
{
    mcan_tx_buffer_frame_t tx_frame;
//    mcan_buffer_transfer_t txXfer;
//    txFrame.xtd = kMCAN_FrameIDExtend;
//    txFrame.id  |= id<<3;
//    txFrame.rtr  = kMCAN_FrameTypeData;
//        txFrame.fdf  = 0;
//        txFrame.brs  = 0;
//        txFrame.dlc  = 8U;
//        txFrame.data = tx_data;
//        txFrame.size = CAN_DATASIZE;
//    txXfer.frame     = &txFrame;
//    txXfer.bufferIdx = 0;
//    MCAN_TransferSendNonBlocking(EXAMPLE_MCAN, &mcanHandle, &txXfer);

}
// void recive_can(mcan_handle_t *handle,mcan_rx_buffer_frame_t rxFrame)
// {
//     rect_id id;
//     id=rxFrame.id;
//     switch (id.cmd)
//     {
//     case 0x00:
//         //nomal
//         break;
//     case 0x01:
//         //
//         break;
//     case 0x02:
//         //Command invalid
//         break;
//     case 0x03:
//         //data invalid
//         break;
//     case 0x07:
//         //In start processing
//         break;
//     default:
//         break;
//     }
//     switch (id.device)
//     {
//     case 0x0A:
//         //single module
//         break;
//     case 0x0B:
//         //module group
//         break;
//     default:
//         break;
//     }


// }
