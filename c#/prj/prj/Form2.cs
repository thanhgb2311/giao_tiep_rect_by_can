using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace prj
{

    public partial class Form2 : Form
    {
        private Form1 form1;
        public Form2(Form1 frm)
        {
            InitializeComponent();
            form1 = frm;
        }
       
        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            data[0] = 0;
            data[1] = 0xFF;
            serialPort1.Write(data, 0, data.Length);
            serialPort1.Close();
            form1.Show();
            this.Close();
        }

        private void textBox22_Click(object sender, EventArgs e)
        {

        }

        private void serialPort1_DataReceived(object sender, System.IO.Ports.SerialDataReceivedEventArgs e)
        {
            status = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            serialPort1.Open();

        }
        async void statusok()
        {
            textBox27.Text = "ok";
            await Task.Delay(1000);
            textBox27.Clear();
        }
        async void loi()
        {
            textBox27.Text = "loi";
            await Task.Delay(1000);
            textBox27.Clear();
        }
        bool status = false;
        int data_textbox;
        byte[] data = new byte[8];
        private void button4_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox22.Text, out data_textbox))
            {
                data_textbox *= 1000;
                byte[] bytes = BitConverter.GetBytes(data_textbox);
                Array.Reverse(bytes);
                Array.Copy(bytes, 0, data, 4, 4);
                data[0] = 0x10;
                data[1] = 0x01;
                serialPort1.Write(data, 0, data.Length);
                Stopwatch sw = Stopwatch.StartNew();
                while (!status)
                {
                    Application.DoEvents();

                    if (sw.ElapsedMilliseconds >= 1000)
                        break;
                }
                if (status == true)
                {
                    status = false;
                    statusok();
                }
                else
                {
                    loi();
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox21.Text, out data_textbox))
            {
                data_textbox *= 1000;
                byte[] bytes = BitConverter.GetBytes(data_textbox);
                Array.Reverse(bytes);
                Array.Copy(bytes, 0, data, 4, 4);
                data[0] = 0x10;
                data[1] = 0x02;
                serialPort1.Write(data, 0, data.Length);
                Stopwatch sw = Stopwatch.StartNew();
                while (!status)
                {
                    Application.DoEvents();

                    if (sw.ElapsedMilliseconds >= 1000)
                        break;
                }
                if (status == true)
                {
                    status = false;
                    statusok();
                }
                else
                {
                    loi();
                }
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox20.Text, out data_textbox))
            {
                data_textbox *= 1000;
                byte[] bytes = BitConverter.GetBytes(data_textbox);
                Array.Reverse(bytes);
                Array.Copy(bytes, 0, data, 4, 4);
                data[0] = 0x11;
                data[1] = 0x01;
                serialPort1.Write(data, 0, data.Length);
                Stopwatch sw = Stopwatch.StartNew();
                while (!status)
                {
                    Application.DoEvents();

                    if (sw.ElapsedMilliseconds >= 1000)
                        break;
                }
                if (status == true)
                {
                    status = false;
                    statusok();
                }
                else
                {
                    loi();
                }
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox19.Text, out data_textbox))
            {
                data_textbox *= 1000;
                byte[] bytes = BitConverter.GetBytes(data_textbox);
                Array.Reverse(bytes);
                Array.Copy(bytes, 0, data, 4, 4);
                data[0] = 0x11;
                data[1] = 0x02;
                serialPort1.Write(data, 0, data.Length);
                Stopwatch sw = Stopwatch.StartNew();
                while (!status)
                {
                    Application.DoEvents();

                    if (sw.ElapsedMilliseconds >= 1000)
                        break;
                }
                if (status == true)
                {
                    status = false;
                    statusok();
                }
                else
                {
                    loi();
                }
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox18.Text, out data_textbox))
            {
                data_textbox *= 1000;
                byte[] bytes = BitConverter.GetBytes(data_textbox);
                Array.Reverse(bytes);
                Array.Copy(bytes, 0, data, 4, 4);
                data[0] = 0x11;
                data[1] = 0x32;
                serialPort1.Write(data, 0, data.Length);
                Stopwatch sw = Stopwatch.StartNew();
                while (!status)
                {
                    Application.DoEvents();

                    if (sw.ElapsedMilliseconds >= 1000)
                        break;
                }
                if (status == true)
                {
                    status = false;
                    statusok();
                }
                else
                {
                    loi();
                }
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox17.Text, out data_textbox))
            {
                byte[] bytes = BitConverter.GetBytes(data_textbox);
                Array.Reverse(bytes);
                Array.Copy(bytes, 0, data, 4, 4);
                data[0] = 0x21;
                data[1] = 0x05;
                serialPort1.Write(data, 0, data.Length);
            }
            Stopwatch sw = Stopwatch.StartNew();
            while (!status)
            {
                Application.DoEvents();

                if (sw.ElapsedMilliseconds >= 1000)
                    break;
            }
            if (status == true)
            {
                status = false;
                statusok();
            }
            else
            {
                loi();
            }
        }

        private void label39_Click(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox16.Text, out data_textbox))
            {
                data_textbox *= 1000;
                byte[] bytes = BitConverter.GetBytes(data_textbox);
                Array.Reverse(bytes);
                Array.Copy(bytes, 0, data, 4, 4);
                data[0] = 0x21;
                data[1] = 0x20;
                serialPort1.Write(data, 0, data.Length);
                Stopwatch sw = Stopwatch.StartNew();
                while (!status)
                {
                    Application.DoEvents();

                    if (sw.ElapsedMilliseconds >= 1000)
                        break;
                }
                if (status == true)
                {
                    status = false;
                    statusok();
                }
                else
                {
                    loi();
                }
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox15.Text, out data_textbox))
            {
                data_textbox *= 1000;
                byte[] bytes = BitConverter.GetBytes(data_textbox);
                Array.Reverse(bytes);
                Array.Copy(bytes, 0, data, 4, 4);
                data[0] = 0x21;
                data[1] = 0x21;
                serialPort1.Write(data, 0, data.Length);
                Stopwatch sw = Stopwatch.StartNew();
                while (!status)
                {
                    Application.DoEvents();

                    if (sw.ElapsedMilliseconds >= 1000)
                        break;
                }
                if (status == true)
                {
                    status = false;
                    statusok();
                }
                else
                {
                    loi();
                }
            }
        }

        private void button15_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox14.Text, out data_textbox))
            {
                data_textbox *= 1000;
                byte[] bytes = BitConverter.GetBytes(data_textbox);
                Array.Reverse(bytes);
                Array.Copy(bytes, 0, data, 4, 4);
                data[0] = 0x21;
                data[1] = 0x22;
                serialPort1.Write(data, 0, data.Length);
                Stopwatch sw = Stopwatch.StartNew();
                while (!status)
                {
                    Application.DoEvents();

                    if (sw.ElapsedMilliseconds >= 1000)
                        break;
                }
                if (status == true)
                {
                    status = false;
                    statusok();
                }
                else
                {
                    loi();
                }
            }
        }

        private void button14_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox25.Text, out data_textbox))
            {
                data_textbox *= 1000;
                byte[] bytes = BitConverter.GetBytes(data_textbox);
                Array.Reverse(bytes);
                Array.Copy(bytes, 0, data, 4, 4);
                data[0] = 0x21;
                data[1] = 0x23;
                serialPort1.Write(data, 0, data.Length);
                Stopwatch sw = Stopwatch.StartNew();
                while (!status)
                {
                    Application.DoEvents();

                    if (sw.ElapsedMilliseconds >= 1000)
                        break;
                }
                if (status == true)
                {
                    status = false;
                    statusok();
                }
                else
                {
                    loi();
                }
            }
        }

        private void button13_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox13.Text, out data_textbox))
            {
                data_textbox *= 1000;
                byte[] bytes = BitConverter.GetBytes(data_textbox);
                Array.Reverse(bytes);
                Array.Copy(bytes, 0, data, 4, 4);
                data[0] = 0x21;
                data[1] = 0x24;
                serialPort1.Write(data, 0, data.Length);
                Stopwatch sw = Stopwatch.StartNew();
                while (!status)
                {
                    Application.DoEvents();

                    if (sw.ElapsedMilliseconds >= 1000)
                        break;
                }
                if (status == true)
                {
                    status = false;
                    statusok();
                }
                else
                {
                    loi();
                }
            }
        }

        private void button17_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox1.Text, out data_textbox))
            {
                data_textbox *= 1000;
                byte[] bytes = BitConverter.GetBytes(data_textbox);
                Array.Reverse(bytes);
                Array.Copy(bytes, 0, data, 4, 4);
                data[0] = 0x21;
                data[1] = 0x25;
                serialPort1.Write(data, 0, data.Length);
                Stopwatch sw = Stopwatch.StartNew();
                while (!status)
                {
                    Application.DoEvents();

                    if (sw.ElapsedMilliseconds >= 1000)
                        break;
                }
                if (status == true)
                {
                    status = false;
                    statusok();
                }
                else
                {
                    loi();
                }
            }
        }

        private void button23_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox7.Text, out data_textbox))
            {
                data_textbox *= 1000;
                byte[] bytes = BitConverter.GetBytes(data_textbox);
                Array.Reverse(bytes);
                Array.Copy(bytes, 0, data, 4, 4);
                data[0] = 0x21;
                data[1] = 0x26;
                serialPort1.Write(data, 0, data.Length);
                Stopwatch sw = Stopwatch.StartNew();
                while (!status)
                {
                    Application.DoEvents();

                    if (sw.ElapsedMilliseconds >= 1000)
                        break;
                }
                if (status == true)
                {
                    status = false;
                    statusok();
                }
                else
                {
                    loi();
                }
            }
        }

        private void button22_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox6.Text, out data_textbox))
            {
                data_textbox *= 1000;
                byte[] bytes = BitConverter.GetBytes(data_textbox);
                Array.Reverse(bytes);
                Array.Copy(bytes, 0, data, 4, 4);
                data[0] = 0x21;
                data[1] = 0x27;
                serialPort1.Write(data, 0, data.Length);
                Stopwatch sw = Stopwatch.StartNew();
                while (!status)
                {
                    Application.DoEvents();

                    if (sw.ElapsedMilliseconds >= 1000)
                        break;
                }
                if (status == true)
                {
                    status = false;
                    statusok();
                }
                else
                {
                    loi();
                }
            }
        }

        private void button21_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox5.Text, out data_textbox))
            {
                data_textbox *= 1000;
                byte[] bytes = BitConverter.GetBytes(data_textbox);
                Array.Reverse(bytes);
                Array.Copy(bytes, 0, data, 4, 4);
                data[0] = 0x21;
                data[1] = 0x28;
                serialPort1.Write(data, 0, data.Length);
                Stopwatch sw = Stopwatch.StartNew();
                while (!status)
                {
                    Application.DoEvents();

                    if (sw.ElapsedMilliseconds >= 1000)
                        break;
                }
                if (status == true)
                {
                    status = false;
                    statusok();
                }
                else
                {
                    loi();
                }
            }
        }

        private void button20_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox3.Text, out data_textbox))
            {
                data_textbox *= 1000;
                byte[] bytes = BitConverter.GetBytes(data_textbox);
                Array.Reverse(bytes);
                Array.Copy(bytes, 0, data, 4, 4);
                data[0] = 0x21;
                data[1] = 0x29;
                serialPort1.Write(data, 0, data.Length);
                Stopwatch sw = Stopwatch.StartNew();
                while (!status)
                {
                    Application.DoEvents();

                    if (sw.ElapsedMilliseconds >= 1000)
                        break;
                }
                if (status == true)
                {
                    status = false;
                    statusok();
                }
                else
                {
                    loi();
                }
            }
        }

        private void button19_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox4.Text, out data_textbox))
            {
                data_textbox *= 1000;
                byte[] bytes = BitConverter.GetBytes(data_textbox);
                Array.Reverse(bytes);
                Array.Copy(bytes, 0, data, 4, 4);
                data[0] = 0x21;
                data[1] = 0x2A;
                serialPort1.Write(data, 0, data.Length);
                Stopwatch sw = Stopwatch.StartNew();
                while (!status)
                {
                    Application.DoEvents();

                    if (sw.ElapsedMilliseconds >= 1000)
                        break;
                }
                if (status == true)
                {
                    status = false;
                    statusok();
                }
                else
                {
                    loi();
                }
            }
        }

        private void button18_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox2.Text, out data_textbox))
            {
                data_textbox *= 1000;
                byte[] bytes = BitConverter.GetBytes(data_textbox);
                Array.Reverse(bytes);
                Array.Copy(bytes, 0, data, 4, 4);
                data[0] = 0x21;
                data[1] = 0x2B;
                serialPort1.Write(data, 0, data.Length);
                Stopwatch sw = Stopwatch.StartNew();
                while (!status)
                {
                    Application.DoEvents();

                    if (sw.ElapsedMilliseconds >= 1000)
                        break;
                }
                if (status == true)
                {
                    status = false;
                    statusok();
                }
                else
                {
                    loi();
                }
            }
        }

        private void button29_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox23.Text, out data_textbox))
            {
                data_textbox *= 1000;
                byte[] bytes = BitConverter.GetBytes(data_textbox);
                Array.Reverse(bytes);
                Array.Copy(bytes, 0, data, 4, 4);
                data[0] = 0x21;
                data[1] = 0x2C;
                serialPort1.Write(data, 0, data.Length);
                Stopwatch sw = Stopwatch.StartNew();
                while (!status)
                {
                    Application.DoEvents();

                    if (sw.ElapsedMilliseconds >= 1000)
                        break;
                }
                if (status == true)
                {
                    status = false;
                    statusok();
                }
                else
                {
                    loi();
                }
            }
        }

        private void button28_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox12.Text, out data_textbox))
            {
                data_textbox *= 1000;
                byte[] bytes = BitConverter.GetBytes(data_textbox);
                Array.Reverse(bytes);
                Array.Copy(bytes, 0, data, 4, 4);
                data[0] = 0x21;
                data[1] = 0x2D;
                serialPort1.Write(data, 0, data.Length);
                Stopwatch sw = Stopwatch.StartNew();
                while (!status)
                {
                    Application.DoEvents();

                    if (sw.ElapsedMilliseconds >= 1000)
                        break;
                }
                if (status == true)
                {
                    status = false;
                    statusok();
                }
                else
                {
                    loi();
                }
            }
        }

        private void button27_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox11.Text, out data_textbox))
            {
                data_textbox *= 1000;
                byte[] bytes = BitConverter.GetBytes(data_textbox);
                Array.Reverse(bytes);
                Array.Copy(bytes, 0, data, 4, 4);
                data[0] = 0x21;
                data[1] = 0x2E;
                serialPort1.Write(data, 0, data.Length);
                Stopwatch sw = Stopwatch.StartNew();
                while (!status)
                {
                    Application.DoEvents();

                    if (sw.ElapsedMilliseconds >= 1000)
                        break;
                }
                if (status == true)
                {
                    status = false;
                    statusok();
                }
                else
                {
                    loi();
                }
            }
        }

        private void button26_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox9.Text, out data_textbox))
            {
                data_textbox *= 1000;
                byte[] bytes = BitConverter.GetBytes(data_textbox);
                Array.Reverse(bytes);
                Array.Copy(bytes, 0, data, 4, 4);
                data[0] = 0x21;
                data[1] = 0x2F;
                serialPort1.Write(data, 0, data.Length);
                Stopwatch sw = Stopwatch.StartNew();
                while (!status)
                {
                    Application.DoEvents();

                    if (sw.ElapsedMilliseconds >= 1000)
                        break;
                }
                if (status == true)
                {
                    status = false;
                    statusok();
                }
                else
                {
                    loi();
                }
            }
        }

        private void button25_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox10.Text, out data_textbox))
            {
                data_textbox *= 1000;
                byte[] bytes = BitConverter.GetBytes(data_textbox);
                Array.Reverse(bytes);
                Array.Copy(bytes, 0, data, 4, 4);
                data[0] = 0x21;
                data[1] = 0x30;
                serialPort1.Write(data, 0, data.Length);
                Stopwatch sw = Stopwatch.StartNew();
                while (!status)
                {
                    Application.DoEvents();

                    if (sw.ElapsedMilliseconds >= 1000)
                        break;
                }
                if (status == true)
                {
                    status = false;
                    statusok();
                }
                else
                {
                    loi();
                }
            }
        }

        private void button24_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox8.Text, out data_textbox))
            {
                data_textbox *= 1000;
                byte[] bytes = BitConverter.GetBytes(data_textbox);
                Array.Reverse(bytes);
                Array.Copy(bytes, 0, data, 4, 4);
                data[0] = 0x21;
                data[1] = 0x31;
                serialPort1.Write(data, 0, data.Length);
                Stopwatch sw = Stopwatch.StartNew();
                while (!status)
                {
                    Application.DoEvents();

                    if (sw.ElapsedMilliseconds >= 1000)
                        break;
                }
                if (status == true)
                {
                    status = false;
                    statusok();
                }
                else
                {
                    loi();
                }
            }
        }

        private void Form2_Load_1(object sender, EventArgs e)
        {
            serialPort1.Open();
            data[0] = 0xFF;
            data[1] = 0;
            serialPort1.Write(data, 0, data.Length);

        }
    }
}
