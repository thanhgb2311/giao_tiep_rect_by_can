################################################################################
# Automatically-generated file. Do not edit!
################################################################################

# Add inputs and outputs from these tool invocations to the build variables 
C_SRCS += \
../freertos/freertos-kernel-upstream/croutine.c \
../freertos/freertos-kernel-upstream/event_groups.c \
../freertos/freertos-kernel-upstream/list.c \
../freertos/freertos-kernel-upstream/queue.c \
../freertos/freertos-kernel-upstream/stream_buffer.c \
../freertos/freertos-kernel-upstream/tasks.c \
../freertos/freertos-kernel-upstream/timers.c 

C_DEPS += \
./freertos/freertos-kernel-upstream/croutine.d \
./freertos/freertos-kernel-upstream/event_groups.d \
./freertos/freertos-kernel-upstream/list.d \
./freertos/freertos-kernel-upstream/queue.d \
./freertos/freertos-kernel-upstream/stream_buffer.d \
./freertos/freertos-kernel-upstream/tasks.d \
./freertos/freertos-kernel-upstream/timers.d 

OBJS += \
./freertos/freertos-kernel-upstream/croutine.o \
./freertos/freertos-kernel-upstream/event_groups.o \
./freertos/freertos-kernel-upstream/list.o \
./freertos/freertos-kernel-upstream/queue.o \
./freertos/freertos-kernel-upstream/stream_buffer.o \
./freertos/freertos-kernel-upstream/tasks.o \
./freertos/freertos-kernel-upstream/timers.o 


# Each subdirectory must supply rules for building sources it contributes
freertos/freertos-kernel-upstream/%.o: ../freertos/freertos-kernel-upstream/%.c freertos/freertos-kernel-upstream/subdir.mk
	@echo 'Building file: $<'
	@echo 'Invoking: MCU C Compiler'
	arm-none-eabi-gcc -std=gnu99 -D__REDLIB__ -DCPU_LPC55S16JBD100 -DCPU_LPC55S16JBD100_cm33 -DMCUXPRESSO_SDK -DSDK_DEBUGCONSOLE=1 -DMCUX_META_BUILD -DLPC55S16_SERIES -DCR_INTEGER_PRINTF -DPRINTF_FLOAT_ENABLE=0 -D__MCUXPRESSO -D__USE_CMSIS -DDEBUG -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\source" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\freertos\freertos-kernel-upstream\include" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\freertos\freertos-kernel\include" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\drivers" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\CMSIS" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\CMSIS\m-profile" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\device" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\device\periph2" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\utilities" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\utilities\str" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\utilities\debug_console_lite" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\component\uart" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\board" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\freertos\freertos-kernel\portable\GCC\ARM_CM33_NTZ\non_secure" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\freertos\freertos-kernel\template" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\freertos\freertos-kernel\template\ARM_CM33_3_priority_bits" -O0 -fno-common -g3 -gdwarf-4 -mcpu=cortex-m33 -c -ffunction-sections -fdata-sections -fno-builtin -imacros "D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\source\mcux_config.h" -imacros "D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\source\mcuxsdk_version.h" -fmerge-constants -fmacro-prefix-map="$(<D)/"= -mcpu=cortex-m33 -mfpu=fpv5-sp-d16 -mfloat-abi=hard -mthumb -D__REDLIB__ -fstack-usage -specs=redlib.specs -MMD -MP -MF"$(@:%.o=%.d)" -MT"$(@:%.o=%.o)" -MT"$(@:%.o=%.d)" -o "$@" "$<"
	@echo 'Finished building: $<'
	@echo ' '


clean: clean-freertos-2f-freertos-2d-kernel-2d-upstream

clean-freertos-2f-freertos-2d-kernel-2d-upstream:
	-$(RM) ./freertos/freertos-kernel-upstream/croutine.d ./freertos/freertos-kernel-upstream/croutine.o ./freertos/freertos-kernel-upstream/event_groups.d ./freertos/freertos-kernel-upstream/event_groups.o ./freertos/freertos-kernel-upstream/list.d ./freertos/freertos-kernel-upstream/list.o ./freertos/freertos-kernel-upstream/queue.d ./freertos/freertos-kernel-upstream/queue.o ./freertos/freertos-kernel-upstream/stream_buffer.d ./freertos/freertos-kernel-upstream/stream_buffer.o ./freertos/freertos-kernel-upstream/tasks.d ./freertos/freertos-kernel-upstream/tasks.o ./freertos/freertos-kernel-upstream/timers.d ./freertos/freertos-kernel-upstream/timers.o

.PHONY: clean-freertos-2f-freertos-2d-kernel-2d-upstream

