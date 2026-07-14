################################################################################
# Automatically-generated file. Do not edit!
################################################################################

# Add inputs and outputs from these tool invocations to the build variables 
C_SRCS += \
../utilities/debug_console_lite/fsl_debug_console.c 

C_DEPS += \
./utilities/debug_console_lite/fsl_debug_console.d 

OBJS += \
./utilities/debug_console_lite/fsl_debug_console.o 


# Each subdirectory must supply rules for building sources it contributes
utilities/debug_console_lite/%.o: ../utilities/debug_console_lite/%.c utilities/debug_console_lite/subdir.mk
	@echo 'Building file: $<'
	@echo 'Invoking: MCU C Compiler'
	arm-none-eabi-gcc -std=gnu99 -D__REDLIB__ -DCPU_LPC55S16JBD100 -DCPU_LPC55S16JBD100_cm33 -DMCUXPRESSO_SDK -DSDK_DEBUGCONSOLE=1 -DMCUX_META_BUILD -DLPC55S16_SERIES -DCR_INTEGER_PRINTF -DPRINTF_FLOAT_ENABLE=0 -D__MCUXPRESSO -D__USE_CMSIS -DDEBUG -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_usart_interrupt\source" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_usart_interrupt\drivers" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_usart_interrupt\CMSIS" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_usart_interrupt\CMSIS\m-profile" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_usart_interrupt\device" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_usart_interrupt\device\periph2" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_usart_interrupt\utilities" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_usart_interrupt\utilities\str" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_usart_interrupt\utilities\debug_console_lite" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_usart_interrupt\component\uart" -I"D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_usart_interrupt\board" -O0 -fno-common -g3 -gdwarf-4 -mcpu=cortex-m33 -c -ffunction-sections -fdata-sections -fno-builtin -imacros "D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_usart_interrupt\source\mcux_config.h" -imacros "D:\code\codeluutam\giao_tiep_can\lpcxpresso55s16_usart_interrupt\source\mcuxsdk_version.h" -fmerge-constants -fmacro-prefix-map="$(<D)/"= -mcpu=cortex-m33 -mfpu=fpv5-sp-d16 -mfloat-abi=hard -mthumb -D__REDLIB__ -fstack-usage -specs=redlib.specs -MMD -MP -MF"$(@:%.o=%.d)" -MT"$(@:%.o=%.o)" -MT"$(@:%.o=%.d)" -o "$@" "$<"
	@echo 'Finished building: $<'
	@echo ' '


clean: clean-utilities-2f-debug_console_lite

clean-utilities-2f-debug_console_lite:
	-$(RM) ./utilities/debug_console_lite/fsl_debug_console.d ./utilities/debug_console_lite/fsl_debug_console.o

.PHONY: clean-utilities-2f-debug_console_lite

