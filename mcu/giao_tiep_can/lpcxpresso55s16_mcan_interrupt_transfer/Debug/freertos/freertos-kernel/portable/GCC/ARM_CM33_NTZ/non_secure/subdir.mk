################################################################################
# Automatically-generated file. Do not edit!
################################################################################

# Add inputs and outputs from these tool invocations to the build variables 
C_SRCS += \
../freertos/freertos-kernel/portable/GCC/ARM_CM33_NTZ/non_secure/mpu_wrappers_v2_asm.c \
../freertos/freertos-kernel/portable/GCC/ARM_CM33_NTZ/non_secure/port.c \
../freertos/freertos-kernel/portable/GCC/ARM_CM33_NTZ/non_secure/portasm.c 

C_DEPS += \
./freertos/freertos-kernel/portable/GCC/ARM_CM33_NTZ/non_secure/mpu_wrappers_v2_asm.d \
./freertos/freertos-kernel/portable/GCC/ARM_CM33_NTZ/non_secure/port.d \
./freertos/freertos-kernel/portable/GCC/ARM_CM33_NTZ/non_secure/portasm.d 

OBJS += \
./freertos/freertos-kernel/portable/GCC/ARM_CM33_NTZ/non_secure/mpu_wrappers_v2_asm.o \
./freertos/freertos-kernel/portable/GCC/ARM_CM33_NTZ/non_secure/port.o \
./freertos/freertos-kernel/portable/GCC/ARM_CM33_NTZ/non_secure/portasm.o 


# Each subdirectory must supply rules for building sources it contributes
freertos/freertos-kernel/portable/GCC/ARM_CM33_NTZ/non_secure/%.o: ../freertos/freertos-kernel/portable/GCC/ARM_CM33_NTZ/non_secure/%.c freertos/freertos-kernel/portable/GCC/ARM_CM33_NTZ/non_secure/subdir.mk
	@echo 'Building file: $<'
	@echo 'Invoking: MCU C Compiler'
	arm-none-eabi-gcc -std=gnu99 -D__REDLIB__ -DCPU_LPC55S16JBD100 -DCPU_LPC55S16JBD100_cm33 -DMCUXPRESSO_SDK -DSDK_DEBUGCONSOLE=1 -DMCUX_META_BUILD -DLPC55S16_SERIES -DCR_INTEGER_PRINTF -DPRINTF_FLOAT_ENABLE=0 -D__MCUXPRESSO -D__USE_CMSIS -DDEBUG -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\source" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\freertos\freertos-kernel-upstream\include" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\freertos\freertos-kernel\include" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\drivers" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\CMSIS" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\CMSIS\m-profile" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\device" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\device\periph2" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\utilities" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\utilities\str" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\utilities\debug_console_lite" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\component\uart" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\board" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\freertos\freertos-kernel\portable\GCC\ARM_CM33_NTZ\non_secure" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\freertos\freertos-kernel\template" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\freertos\freertos-kernel\template\ARM_CM33_3_priority_bits" -O0 -fno-common -g3 -gdwarf-4 -mcpu=cortex-m33 -c -ffunction-sections -fdata-sections -fno-builtin -imacros "D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\source\mcux_config.h" -imacros "D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\source\mcuxsdk_version.h" -fmerge-constants -fmacro-prefix-map="$(<D)/"= -mcpu=cortex-m33 -mfpu=fpv5-sp-d16 -mfloat-abi=hard -mthumb -D__REDLIB__ -fstack-usage -specs=redlib.specs -MMD -MP -MF"$(@:%.o=%.d)" -MT"$(@:%.o=%.o)" -MT"$(@:%.o=%.d)" -o "$@" "$<"
	@echo 'Finished building: $<'
	@echo ' '


clean: clean-freertos-2f-freertos-2d-kernel-2f-portable-2f-GCC-2f-ARM_CM33_NTZ-2f-non_secure

clean-freertos-2f-freertos-2d-kernel-2f-portable-2f-GCC-2f-ARM_CM33_NTZ-2f-non_secure:
	-$(RM) ./freertos/freertos-kernel/portable/GCC/ARM_CM33_NTZ/non_secure/mpu_wrappers_v2_asm.d ./freertos/freertos-kernel/portable/GCC/ARM_CM33_NTZ/non_secure/mpu_wrappers_v2_asm.o ./freertos/freertos-kernel/portable/GCC/ARM_CM33_NTZ/non_secure/port.d ./freertos/freertos-kernel/portable/GCC/ARM_CM33_NTZ/non_secure/port.o ./freertos/freertos-kernel/portable/GCC/ARM_CM33_NTZ/non_secure/portasm.d ./freertos/freertos-kernel/portable/GCC/ARM_CM33_NTZ/non_secure/portasm.o

.PHONY: clean-freertos-2f-freertos-2d-kernel-2f-portable-2f-GCC-2f-ARM_CM33_NTZ-2f-non_secure

