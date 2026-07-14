################################################################################
# Automatically-generated file. Do not edit!
################################################################################

# Add inputs and outputs from these tool invocations to the build variables 
C_SRCS += \
../drivers/fsl_clock.c \
../drivers/fsl_common.c \
../drivers/fsl_common_arm.c \
../drivers/fsl_flexcomm.c \
../drivers/fsl_gpio.c \
../drivers/fsl_i2c.c \
../drivers/fsl_inputmux.c \
../drivers/fsl_mcan.c \
../drivers/fsl_power.c \
../drivers/fsl_reset.c \
../drivers/fsl_spi.c \
../drivers/fsl_usart.c 

C_DEPS += \
./drivers/fsl_clock.d \
./drivers/fsl_common.d \
./drivers/fsl_common_arm.d \
./drivers/fsl_flexcomm.d \
./drivers/fsl_gpio.d \
./drivers/fsl_i2c.d \
./drivers/fsl_inputmux.d \
./drivers/fsl_mcan.d \
./drivers/fsl_power.d \
./drivers/fsl_reset.d \
./drivers/fsl_spi.d \
./drivers/fsl_usart.d 

OBJS += \
./drivers/fsl_clock.o \
./drivers/fsl_common.o \
./drivers/fsl_common_arm.o \
./drivers/fsl_flexcomm.o \
./drivers/fsl_gpio.o \
./drivers/fsl_i2c.o \
./drivers/fsl_inputmux.o \
./drivers/fsl_mcan.o \
./drivers/fsl_power.o \
./drivers/fsl_reset.o \
./drivers/fsl_spi.o \
./drivers/fsl_usart.o 


# Each subdirectory must supply rules for building sources it contributes
drivers/%.o: ../drivers/%.c drivers/subdir.mk
	@echo 'Building file: $<'
	@echo 'Invoking: MCU C Compiler'
	arm-none-eabi-gcc -std=gnu99 -D__REDLIB__ -DCPU_LPC55S16JBD100 -DCPU_LPC55S16JBD100_cm33 -DMCUXPRESSO_SDK -DSDK_DEBUGCONSOLE=1 -DMCUX_META_BUILD -DLPC55S16_SERIES -DCR_INTEGER_PRINTF -DPRINTF_FLOAT_ENABLE=0 -D__MCUXPRESSO -D__USE_CMSIS -DDEBUG -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\source" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\freertos\freertos-kernel-upstream\include" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\freertos\freertos-kernel\include" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\drivers" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\CMSIS" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\CMSIS\m-profile" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\device" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\device\periph2" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\utilities" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\utilities\str" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\utilities\debug_console_lite" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\component\uart" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\board" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\freertos\freertos-kernel\portable\GCC\ARM_CM33_NTZ\non_secure" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\freertos\freertos-kernel\template" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\freertos\freertos-kernel\template\ARM_CM33_3_priority_bits" -O0 -fno-common -g3 -gdwarf-4 -mcpu=cortex-m33 -c -ffunction-sections -fdata-sections -fno-builtin -imacros "D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\source\mcux_config.h" -imacros "D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_mcan_interrupt_transfer\source\mcuxsdk_version.h" -fmerge-constants -fmacro-prefix-map="$(<D)/"= -mcpu=cortex-m33 -mfpu=fpv5-sp-d16 -mfloat-abi=hard -mthumb -D__REDLIB__ -fstack-usage -specs=redlib.specs -MMD -MP -MF"$(@:%.o=%.d)" -MT"$(@:%.o=%.o)" -MT"$(@:%.o=%.d)" -o "$@" "$<"
	@echo 'Finished building: $<'
	@echo ' '


clean: clean-drivers

clean-drivers:
	-$(RM) ./drivers/fsl_clock.d ./drivers/fsl_clock.o ./drivers/fsl_common.d ./drivers/fsl_common.o ./drivers/fsl_common_arm.d ./drivers/fsl_common_arm.o ./drivers/fsl_flexcomm.d ./drivers/fsl_flexcomm.o ./drivers/fsl_gpio.d ./drivers/fsl_gpio.o ./drivers/fsl_i2c.d ./drivers/fsl_i2c.o ./drivers/fsl_inputmux.d ./drivers/fsl_inputmux.o ./drivers/fsl_mcan.d ./drivers/fsl_mcan.o ./drivers/fsl_power.d ./drivers/fsl_power.o ./drivers/fsl_reset.d ./drivers/fsl_reset.o ./drivers/fsl_spi.d ./drivers/fsl_spi.o ./drivers/fsl_usart.d ./drivers/fsl_usart.o

.PHONY: clean-drivers

