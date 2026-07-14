using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;

public struct MonitorData
{
    public UInt32 header;
    public UInt32 R_System_DC_side_Voltag;
    public UInt32 R_System_DC_side_Total_Current;
    public UInt16 R_System_Power_module_number;

    public UInt32 R_Power_module_DC_side_Voltage;
    public UInt32 R_Power_module_DC_side_current;
    public UInt32 R_AC_AB_line_Voltage;
    public UInt32 R_AC_BC_line_Voltage;
    public UInt32 R_AC_CA_line_Voltage;
    public UInt32 R_Power_module_Ambient_temperature;
    public byte R_Power_module_status2;
    public byte R_Power_module_status1;
    public byte R_Power_module_status0;
    public byte R_Inverter_Status2;
    public byte R_Inverter_Status1;
    public byte R_Inverter_Status0;
    public UInt16 R_module_group_number;
    public UInt32 R_DC_max_output_voltage;
    public UInt32 R_DC_min_output_voltage;
    public UInt32 R_DC_max_output_current;
    public UInt32 R_DC_rated_output_power;
    public UInt32 R_AC_A_phase_Voltage;
    public UInt32 R_AC_B_phase_Voltage;
    public UInt32 R_AC_C_phase_Voltage;
    public UInt32 R_AC_A_phase_current;
    public UInt32 R_AC_B_phase_current;
    public UInt32 R_AC_C_phase_current;
    public UInt32 R_AC_frequency;
    public UInt32 R_Total_active_power;
    public UInt32 R_AC_A_phase_active_power;
    public UInt32 R_AC_B_phase_active_power;
    public UInt32 R_AC_C_phase_active_power;
    public UInt32 R_Total_reactive_power;
    public UInt32 R_AC_A_phase_reactive_power;
    public UInt32 R_AC_B_phase_reactive_power;
    public UInt32 R_AC_C_phase_reactive_power;
    public UInt32 R_Total_apparent_power;
    public UInt32 R_AC_A_phase_apparent_power;
    public UInt32 R_AC_B_phase_apparent_power;
    public UInt32 R_AC_C_phase_apparent_power;
    public UInt32 R_PM_DC_high_voltage_side_voltage;
    public UInt32 R_PM_DC_high_voltage_side_current;
    public UInt32 end;
}
namespace prj
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
                private Form1 form1;

        private void button1_Click(object sender, EventArgs e)
        {
            serialPort1.Close();
            Form2 form2 = new Form2(this);
            this.Hide();
            form2.Show();
        }
        public static T ByteArrayToStructure<T>(byte[] bytes) where T : struct
        {
            GCHandle handle = GCHandle.Alloc(bytes, GCHandleType.Pinned);

            try
            {
                return Marshal.PtrToStructure<T>(handle.AddrOfPinnedObject());
            }
            finally
            {
                handle.Free();
            }
        }
        private void serialPort1_DataReceived(object sender, System.IO.Ports.SerialDataReceivedEventArgs e)
        {
            int size = Marshal.SizeOf<MonitorData>();

            byte[] buffer = new byte[size];

            serialPort1.Read(buffer, 0, size);

            MonitorData data = ByteArrayToStructure<MonitorData>(buffer);
            if (data.header == 23112003&&data.end==74802003)
            {
                //BeginInvoke(new Action(() =>
                //{
                    textBox1.Text = (data.R_System_DC_side_Voltag / 1000f).ToString();
                    textBox2.Text = (data.R_System_DC_side_Total_Current / 1000f).ToString();
                    textBox3.Text = data.R_System_Power_module_number.ToString();
                    textBox6.Text = (data.R_Power_module_DC_side_Voltage / 1000f).ToString();
                    textBox5.Text = (data.R_Power_module_DC_side_current / 1000f).ToString();
                    textBox4.Text = (data.R_AC_AB_line_Voltage / 1000f).ToString();
                    textBox11.Text = (data.R_AC_BC_line_Voltage / 1000f).ToString();
                    textBox10.Text = (data.R_AC_CA_line_Voltage / 1000f).ToString();
                    textBox9.Text = (data.R_Power_module_Ambient_temperature / 1000f).ToString();
                    textBox26.Text = (data.R_AC_frequency / 1000f).ToString();
                    textBox8.Text = data.R_Power_module_status2.ToString();
                    textBox7.Text = data.R_Power_module_status1.ToString();
                    textBox24.Text = data.R_Power_module_status0.ToString();
                    textBox22.Text = (data.R_DC_max_output_voltage / 1000f).ToString();
                    textBox21.Text = (data.R_DC_min_output_voltage / 1000f).ToString();
                    textBox20.Text = (data.R_DC_max_output_current / 1000f).ToString();
                    textBox19.Text = (data.R_DC_rated_output_power / 1000f).ToString();
                    textBox18.Text = (data.R_AC_A_phase_Voltage / 1000f).ToString();
                    textBox17.Text = (data.R_AC_B_phase_Voltage / 1000f).ToString();
                    textBox16.Text = (data.R_AC_C_phase_Voltage / 1000f).ToString();
                    textBox15.Text = (data.R_AC_A_phase_current / 1000f).ToString();
                    textBox14.Text = (data.R_AC_B_phase_current / 1000f).ToString();
                    textBox25.Text = (data.R_AC_C_phase_current / 1000f).ToString();
                    textBox13.Text = data.R_Inverter_Status2.ToString();
                    textBox12.Text = data.R_Inverter_Status1.ToString();
                    textBox23.Text = data.R_Inverter_Status0.ToString();
                    textBox39.Text = (data.R_Total_active_power / 1000f).ToString();
                    textBox38.Text = (data.R_AC_A_phase_active_power / 1000f).ToString();
                    textBox37.Text = (data.R_AC_B_phase_active_power / 1000f).ToString();
                    textBox36.Text = (data.R_AC_C_phase_active_power / 1000f).ToString();
                    textBox35.Text = (data.R_Total_reactive_power / 1000f).ToString();
                    textBox34.Text = (data.R_AC_A_phase_reactive_power / 1000f).ToString();
                    textBox33.Text = (data.R_AC_B_phase_reactive_power / 1000f).ToString();
                    textBox32.Text = (data.R_AC_C_phase_reactive_power / 1000f).ToString();
                    textBox31.Text = (data.R_Total_apparent_power / 1000f).ToString();
                    textBox27.Text = (data.R_AC_A_phase_apparent_power / 1000f).ToString();
                    textBox30.Text = (data.R_AC_B_phase_apparent_power / 1000f).ToString();
                    textBox29.Text = (data.R_AC_C_phase_apparent_power / 1000f).ToString();
                    textBox28.Text = (data.R_PM_DC_high_voltage_side_voltage / 1000f).ToString();
                    textBox40.Text = (data.R_PM_DC_high_voltage_side_current / 1000f).ToString();
                //}));
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

            serialPort1.Open();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            serialPort1.Close();
        }
    }
}
