using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace prj
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.textBox6 = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.textBox7 = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.textBox8 = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.textBox9 = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.textBox10 = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.textBox11 = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.textBox12 = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.textBox13 = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.textBox14 = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.textBox15 = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.textBox16 = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.textBox17 = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.textBox18 = new System.Windows.Forms.TextBox();
            this.label21 = new System.Windows.Forms.Label();
            this.textBox19 = new System.Windows.Forms.TextBox();
            this.label22 = new System.Windows.Forms.Label();
            this.textBox20 = new System.Windows.Forms.TextBox();
            this.label23 = new System.Windows.Forms.Label();
            this.textBox21 = new System.Windows.Forms.TextBox();
            this.label24 = new System.Windows.Forms.Label();
            this.textBox22 = new System.Windows.Forms.TextBox();
            this.label25 = new System.Windows.Forms.Label();
            this.textBox23 = new System.Windows.Forms.TextBox();
            this.label26 = new System.Windows.Forms.Label();
            this.textBox24 = new System.Windows.Forms.TextBox();
            this.label27 = new System.Windows.Forms.Label();
            this.textBox25 = new System.Windows.Forms.TextBox();
            this.label28 = new System.Windows.Forms.Label();
            this.textBox26 = new System.Windows.Forms.TextBox();
            this.label30 = new System.Windows.Forms.Label();
            this.label29 = new System.Windows.Forms.Label();
            this.textBox27 = new System.Windows.Forms.TextBox();
            this.label31 = new System.Windows.Forms.Label();
            this.label32 = new System.Windows.Forms.Label();
            this.textBox28 = new System.Windows.Forms.TextBox();
            this.label33 = new System.Windows.Forms.Label();
            this.textBox29 = new System.Windows.Forms.TextBox();
            this.label34 = new System.Windows.Forms.Label();
            this.textBox30 = new System.Windows.Forms.TextBox();
            this.label35 = new System.Windows.Forms.Label();
            this.textBox31 = new System.Windows.Forms.TextBox();
            this.label36 = new System.Windows.Forms.Label();
            this.textBox32 = new System.Windows.Forms.TextBox();
            this.label37 = new System.Windows.Forms.Label();
            this.textBox33 = new System.Windows.Forms.TextBox();
            this.label38 = new System.Windows.Forms.Label();
            this.textBox34 = new System.Windows.Forms.TextBox();
            this.label39 = new System.Windows.Forms.Label();
            this.textBox35 = new System.Windows.Forms.TextBox();
            this.label40 = new System.Windows.Forms.Label();
            this.textBox36 = new System.Windows.Forms.TextBox();
            this.label41 = new System.Windows.Forms.Label();
            this.textBox37 = new System.Windows.Forms.TextBox();
            this.label42 = new System.Windows.Forms.Label();
            this.textBox38 = new System.Windows.Forms.TextBox();
            this.label43 = new System.Windows.Forms.Label();
            this.textBox39 = new System.Windows.Forms.TextBox();
            this.label44 = new System.Windows.Forms.Label();
            this.label45 = new System.Windows.Forms.Label();
            this.label46 = new System.Windows.Forms.Label();
            this.label47 = new System.Windows.Forms.Label();
            this.textBox40 = new System.Windows.Forms.TextBox();
            this.label48 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(434, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 20);
            this.label1.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(11, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(216, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "System DC side Voltag（mV）:";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(254, 22);
            this.textBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(135, 26);
            this.textBox1.TabIndex = 2;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(254, 62);
            this.textBox2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(135, 26);
            this.textBox2.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(11, 65);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(218, 20);
            this.label3.TabIndex = 3;
            this.label3.Text = "System DC side Total Current";
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(254, 103);
            this.textBox3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(135, 26);
            this.textBox3.TabIndex = 6;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(11, 106);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(166, 20);
            this.label4.TabIndex = 5;
            this.label4.Text = "System Power module";
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(254, 221);
            this.textBox4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(135, 26);
            this.textBox4.TabIndex = 13;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(11, 223);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(144, 20);
            this.label5.TabIndex = 12;
            this.label5.Text = "AC AB line Voltage";
            // 
            // textBox5
            // 
            this.textBox5.Location = new System.Drawing.Point(254, 180);
            this.textBox5.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new System.Drawing.Size(135, 26);
            this.textBox5.TabIndex = 11;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(11, 182);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(223, 20);
            this.label6.TabIndex = 10;
            this.label6.Text = "Power module DC side current";
            // 
            // textBox6
            // 
            this.textBox6.Location = new System.Drawing.Point(254, 140);
            this.textBox6.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox6.Name = "textBox6";
            this.textBox6.Size = new System.Drawing.Size(135, 26);
            this.textBox6.TabIndex = 9;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(11, 142);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(228, 20);
            this.label7.TabIndex = 8;
            this.label7.Text = "Power module DC side Voltage";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(434, 133);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(0, 20);
            this.label8.TabIndex = 7;
            // 
            // textBox7
            // 
            this.textBox7.Location = new System.Drawing.Point(254, 458);
            this.textBox7.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox7.Name = "textBox7";
            this.textBox7.Size = new System.Drawing.Size(135, 26);
            this.textBox7.TabIndex = 24;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(11, 461);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(170, 20);
            this.label9.TabIndex = 23;
            this.label9.Text = "Power module status 1";
            // 
            // textBox8
            // 
            this.textBox8.Location = new System.Drawing.Point(254, 418);
            this.textBox8.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox8.Name = "textBox8";
            this.textBox8.Size = new System.Drawing.Size(135, 26);
            this.textBox8.TabIndex = 22;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(11, 420);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(170, 20);
            this.label10.TabIndex = 21;
            this.label10.Text = "Power module status 2";
            // 
            // textBox9
            // 
            this.textBox9.Location = new System.Drawing.Point(254, 342);
            this.textBox9.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox9.Name = "textBox9";
            this.textBox9.Size = new System.Drawing.Size(135, 26);
            this.textBox9.TabIndex = 20;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(11, 344);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(212, 20);
            this.label11.TabIndex = 19;
            this.label11.Text = "Power module Ambient temp";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(434, 334);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(0, 20);
            this.label12.TabIndex = 18;
            // 
            // textBox10
            // 
            this.textBox10.Location = new System.Drawing.Point(254, 302);
            this.textBox10.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox10.Name = "textBox10";
            this.textBox10.Size = new System.Drawing.Size(135, 26);
            this.textBox10.TabIndex = 17;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(11, 304);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(144, 20);
            this.label13.TabIndex = 16;
            this.label13.Text = "AC CA line Voltage";
            // 
            // textBox11
            // 
            this.textBox11.Location = new System.Drawing.Point(254, 261);
            this.textBox11.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox11.Name = "textBox11";
            this.textBox11.Size = new System.Drawing.Size(135, 26);
            this.textBox11.TabIndex = 15;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(11, 263);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(144, 20);
            this.label14.TabIndex = 14;
            this.label14.Text = "AC BC line Voltage";
            // 
            // textBox12
            // 
            this.textBox12.Location = new System.Drawing.Point(619, 458);
            this.textBox12.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox12.Name = "textBox12";
            this.textBox12.Size = new System.Drawing.Size(135, 26);
            this.textBox12.TabIndex = 46;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(401, 461);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(127, 20);
            this.label15.TabIndex = 45;
            this.label15.Text = "Inverter Status 1";
            // 
            // textBox13
            // 
            this.textBox13.Location = new System.Drawing.Point(619, 418);
            this.textBox13.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox13.Name = "textBox13";
            this.textBox13.Size = new System.Drawing.Size(135, 26);
            this.textBox13.TabIndex = 44;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(401, 420);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(127, 20);
            this.label16.TabIndex = 43;
            this.label16.Text = "Inverter Status 2";
            // 
            // textBox14
            // 
            this.textBox14.Location = new System.Drawing.Point(619, 342);
            this.textBox14.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox14.Name = "textBox14";
            this.textBox14.Size = new System.Drawing.Size(135, 26);
            this.textBox14.TabIndex = 42;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(401, 344);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(148, 20);
            this.label17.TabIndex = 41;
            this.label17.Text = "AC B phase current";
            // 
            // textBox15
            // 
            this.textBox15.Location = new System.Drawing.Point(619, 302);
            this.textBox15.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox15.Name = "textBox15";
            this.textBox15.Size = new System.Drawing.Size(135, 26);
            this.textBox15.TabIndex = 40;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(401, 304);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(148, 20);
            this.label18.TabIndex = 39;
            this.label18.Text = "AC A phase current";
            // 
            // textBox16
            // 
            this.textBox16.Location = new System.Drawing.Point(619, 261);
            this.textBox16.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox16.Name = "textBox16";
            this.textBox16.Size = new System.Drawing.Size(135, 26);
            this.textBox16.TabIndex = 38;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(401, 263);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(153, 20);
            this.label19.TabIndex = 37;
            this.label19.Text = "AC C phase Voltage";
            // 
            // textBox17
            // 
            this.textBox17.Location = new System.Drawing.Point(619, 221);
            this.textBox17.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox17.Name = "textBox17";
            this.textBox17.Size = new System.Drawing.Size(135, 26);
            this.textBox17.TabIndex = 36;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(401, 223);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(153, 20);
            this.label20.TabIndex = 35;
            this.label20.Text = "AC B phase Voltage";
            // 
            // textBox18
            // 
            this.textBox18.Location = new System.Drawing.Point(619, 180);
            this.textBox18.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox18.Name = "textBox18";
            this.textBox18.Size = new System.Drawing.Size(135, 26);
            this.textBox18.TabIndex = 34;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(401, 182);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(153, 20);
            this.label21.TabIndex = 33;
            this.label21.Text = "AC A phase Voltage";
            // 
            // textBox19
            // 
            this.textBox19.Location = new System.Drawing.Point(619, 140);
            this.textBox19.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox19.Name = "textBox19";
            this.textBox19.Size = new System.Drawing.Size(135, 26);
            this.textBox19.TabIndex = 32;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(401, 142);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(170, 20);
            this.label22.TabIndex = 31;
            this.label22.Text = "DC rated output power";
            // 
            // textBox20
            // 
            this.textBox20.Location = new System.Drawing.Point(619, 103);
            this.textBox20.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox20.Name = "textBox20";
            this.textBox20.Size = new System.Drawing.Size(135, 26);
            this.textBox20.TabIndex = 30;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(401, 106);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(169, 20);
            this.label23.TabIndex = 29;
            this.label23.Text = "DC max output current";
            // 
            // textBox21
            // 
            this.textBox21.Location = new System.Drawing.Point(619, 62);
            this.textBox21.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox21.Name = "textBox21";
            this.textBox21.Size = new System.Drawing.Size(135, 26);
            this.textBox21.TabIndex = 28;
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Location = new System.Drawing.Point(401, 65);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(166, 20);
            this.label24.TabIndex = 27;
            this.label24.Text = "DC min output voltage";
            // 
            // textBox22
            // 
            this.textBox22.Location = new System.Drawing.Point(619, 22);
            this.textBox22.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox22.Name = "textBox22";
            this.textBox22.Size = new System.Drawing.Size(135, 26);
            this.textBox22.TabIndex = 26;
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Location = new System.Drawing.Point(401, 25);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(170, 20);
            this.label25.TabIndex = 25;
            this.label25.Text = "DC max output voltage";
            // 
            // textBox23
            // 
            this.textBox23.Location = new System.Drawing.Point(619, 502);
            this.textBox23.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox23.Name = "textBox23";
            this.textBox23.Size = new System.Drawing.Size(135, 26);
            this.textBox23.TabIndex = 48;
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Location = new System.Drawing.Point(401, 505);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(127, 20);
            this.label26.TabIndex = 47;
            this.label26.Text = "Inverter Status 0";
            // 
            // textBox24
            // 
            this.textBox24.Location = new System.Drawing.Point(254, 500);
            this.textBox24.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox24.Name = "textBox24";
            this.textBox24.Size = new System.Drawing.Size(135, 26);
            this.textBox24.TabIndex = 50;
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Location = new System.Drawing.Point(11, 502);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(170, 20);
            this.label27.TabIndex = 49;
            this.label27.Text = "Power module status 0";
            // 
            // textBox25
            // 
            this.textBox25.Location = new System.Drawing.Point(619, 378);
            this.textBox25.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox25.Name = "textBox25";
            this.textBox25.Size = new System.Drawing.Size(135, 26);
            this.textBox25.TabIndex = 55;
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Location = new System.Drawing.Point(401, 381);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(148, 20);
            this.label28.TabIndex = 54;
            this.label28.Text = "AC C phase current";
            // 
            // textBox26
            // 
            this.textBox26.Location = new System.Drawing.Point(254, 378);
            this.textBox26.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox26.Name = "textBox26";
            this.textBox26.Size = new System.Drawing.Size(135, 26);
            this.textBox26.TabIndex = 53;
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.Location = new System.Drawing.Point(434, 371);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(0, 20);
            this.label30.TabIndex = 51;
            // 
            // label29
            // 
            this.label29.AutoSize = true;
            this.label29.Location = new System.Drawing.Point(16, 381);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(154, 20);
            this.label29.TabIndex = 56;
            this.label29.Text = "AC frequency（mHz）";
            // 
            // textBox27
            // 
            this.textBox27.Location = new System.Drawing.Point(1000, 376);
            this.textBox27.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox27.Name = "textBox27";
            this.textBox27.Size = new System.Drawing.Size(135, 26);
            this.textBox27.TabIndex = 86;
            // 
            // label31
            // 
            this.label31.AutoSize = true;
            this.label31.Location = new System.Drawing.Point(782, 378);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(209, 20);
            this.label31.TabIndex = 85;
            this.label31.Text = "AC A phase apparent power";
            // 
            // label32
            // 
            this.label32.AutoSize = true;
            this.label32.Location = new System.Drawing.Point(814, 369);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(0, 20);
            this.label32.TabIndex = 84;
            // 
            // textBox28
            // 
            this.textBox28.Location = new System.Drawing.Point(356, 538);
            this.textBox28.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox28.Name = "textBox28";
            this.textBox28.Size = new System.Drawing.Size(135, 26);
            this.textBox28.TabIndex = 83;
            // 
            // label33
            // 
            this.label33.AutoSize = true;
            this.label33.Location = new System.Drawing.Point(106, 541);
            this.label33.Name = "label33";
            this.label33.Size = new System.Drawing.Size(236, 20);
            this.label33.TabIndex = 82;
            this.label33.Text = "PM DC high voltage side voltage";
            // 
            // textBox29
            // 
            this.textBox29.Location = new System.Drawing.Point(1000, 456);
            this.textBox29.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox29.Name = "textBox29";
            this.textBox29.Size = new System.Drawing.Size(135, 26);
            this.textBox29.TabIndex = 81;
            // 
            // label34
            // 
            this.label34.AutoSize = true;
            this.label34.Location = new System.Drawing.Point(782, 458);
            this.label34.Name = "label34";
            this.label34.Size = new System.Drawing.Size(209, 20);
            this.label34.TabIndex = 80;
            this.label34.Text = "AC C phase apparent power";
            // 
            // textBox30
            // 
            this.textBox30.Location = new System.Drawing.Point(1000, 415);
            this.textBox30.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox30.Name = "textBox30";
            this.textBox30.Size = new System.Drawing.Size(135, 26);
            this.textBox30.TabIndex = 79;
            // 
            // label35
            // 
            this.label35.AutoSize = true;
            this.label35.Location = new System.Drawing.Point(782, 418);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(209, 20);
            this.label35.TabIndex = 78;
            this.label35.Text = "AC B phase apparent power";
            // 
            // textBox31
            // 
            this.textBox31.Location = new System.Drawing.Point(1000, 339);
            this.textBox31.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox31.Name = "textBox31";
            this.textBox31.Size = new System.Drawing.Size(135, 26);
            this.textBox31.TabIndex = 77;
            // 
            // label36
            // 
            this.label36.AutoSize = true;
            this.label36.Location = new System.Drawing.Point(782, 342);
            this.label36.Name = "label36";
            this.label36.Size = new System.Drawing.Size(159, 20);
            this.label36.TabIndex = 76;
            this.label36.Text = "Total apparent power";
            // 
            // textBox32
            // 
            this.textBox32.Location = new System.Drawing.Point(1000, 299);
            this.textBox32.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox32.Name = "textBox32";
            this.textBox32.Size = new System.Drawing.Size(135, 26);
            this.textBox32.TabIndex = 75;
            // 
            // label37
            // 
            this.label37.AutoSize = true;
            this.label37.Location = new System.Drawing.Point(782, 302);
            this.label37.Name = "label37";
            this.label37.Size = new System.Drawing.Size(200, 20);
            this.label37.TabIndex = 74;
            this.label37.Text = "AC C phase reactive power";
            // 
            // textBox33
            // 
            this.textBox33.Location = new System.Drawing.Point(1000, 258);
            this.textBox33.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox33.Name = "textBox33";
            this.textBox33.Size = new System.Drawing.Size(135, 26);
            this.textBox33.TabIndex = 73;
            // 
            // label38
            // 
            this.label38.AutoSize = true;
            this.label38.Location = new System.Drawing.Point(782, 261);
            this.label38.Name = "label38";
            this.label38.Size = new System.Drawing.Size(200, 20);
            this.label38.TabIndex = 72;
            this.label38.Text = "AC B phase reactive power";
            // 
            // textBox34
            // 
            this.textBox34.Location = new System.Drawing.Point(1000, 218);
            this.textBox34.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox34.Name = "textBox34";
            this.textBox34.Size = new System.Drawing.Size(135, 26);
            this.textBox34.TabIndex = 71;
            // 
            // label39
            // 
            this.label39.AutoSize = true;
            this.label39.Location = new System.Drawing.Point(782, 221);
            this.label39.Name = "label39";
            this.label39.Size = new System.Drawing.Size(200, 20);
            this.label39.TabIndex = 70;
            this.label39.Text = "AC A phase reactive power";
            // 
            // textBox35
            // 
            this.textBox35.Location = new System.Drawing.Point(1000, 178);
            this.textBox35.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox35.Name = "textBox35";
            this.textBox35.Size = new System.Drawing.Size(135, 26);
            this.textBox35.TabIndex = 69;
            // 
            // label40
            // 
            this.label40.AutoSize = true;
            this.label40.Location = new System.Drawing.Point(782, 180);
            this.label40.Name = "label40";
            this.label40.Size = new System.Drawing.Size(150, 20);
            this.label40.TabIndex = 68;
            this.label40.Text = "Total reactive power";
            // 
            // textBox36
            // 
            this.textBox36.Location = new System.Drawing.Point(1000, 138);
            this.textBox36.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox36.Name = "textBox36";
            this.textBox36.Size = new System.Drawing.Size(135, 26);
            this.textBox36.TabIndex = 67;
            // 
            // label41
            // 
            this.label41.AutoSize = true;
            this.label41.Location = new System.Drawing.Point(782, 140);
            this.label41.Name = "label41";
            this.label41.Size = new System.Drawing.Size(186, 20);
            this.label41.TabIndex = 66;
            this.label41.Text = "AC C phase active power";
            // 
            // textBox37
            // 
            this.textBox37.Location = new System.Drawing.Point(1000, 101);
            this.textBox37.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox37.Name = "textBox37";
            this.textBox37.Size = new System.Drawing.Size(135, 26);
            this.textBox37.TabIndex = 65;
            // 
            // label42
            // 
            this.label42.AutoSize = true;
            this.label42.Location = new System.Drawing.Point(782, 103);
            this.label42.Name = "label42";
            this.label42.Size = new System.Drawing.Size(186, 20);
            this.label42.TabIndex = 64;
            this.label42.Text = "AC B phase active power";
            // 
            // textBox38
            // 
            this.textBox38.Location = new System.Drawing.Point(1000, 60);
            this.textBox38.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox38.Name = "textBox38";
            this.textBox38.Size = new System.Drawing.Size(135, 26);
            this.textBox38.TabIndex = 63;
            // 
            // label43
            // 
            this.label43.AutoSize = true;
            this.label43.Location = new System.Drawing.Point(782, 62);
            this.label43.Name = "label43";
            this.label43.Size = new System.Drawing.Size(186, 20);
            this.label43.TabIndex = 62;
            this.label43.Text = "AC A phase active power";
            // 
            // textBox39
            // 
            this.textBox39.Location = new System.Drawing.Point(1000, 20);
            this.textBox39.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox39.Name = "textBox39";
            this.textBox39.Size = new System.Drawing.Size(135, 26);
            this.textBox39.TabIndex = 61;
            // 
            // label44
            // 
            this.label44.AutoSize = true;
            this.label44.Location = new System.Drawing.Point(782, 22);
            this.label44.Name = "label44";
            this.label44.Size = new System.Drawing.Size(136, 20);
            this.label44.TabIndex = 60;
            this.label44.Text = "Total active power";
            // 
            // label45
            // 
            this.label45.AutoSize = true;
            this.label45.Location = new System.Drawing.Point(814, 332);
            this.label45.Name = "label45";
            this.label45.Size = new System.Drawing.Size(0, 20);
            this.label45.TabIndex = 59;
            // 
            // label46
            // 
            this.label46.AutoSize = true;
            this.label46.Location = new System.Drawing.Point(814, 130);
            this.label46.Name = "label46";
            this.label46.Size = new System.Drawing.Size(0, 20);
            this.label46.TabIndex = 58;
            // 
            // label47
            // 
            this.label47.AutoSize = true;
            this.label47.Location = new System.Drawing.Point(814, 13);
            this.label47.Name = "label47";
            this.label47.Size = new System.Drawing.Size(0, 20);
            this.label47.TabIndex = 57;
            // 
            // textBox40
            // 
            this.textBox40.Location = new System.Drawing.Point(809, 538);
            this.textBox40.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox40.Name = "textBox40";
            this.textBox40.Size = new System.Drawing.Size(135, 26);
            this.textBox40.TabIndex = 88;
            // 
            // label48
            // 
            this.label48.AutoSize = true;
            this.label48.Location = new System.Drawing.Point(568, 543);
            this.label48.Name = "label48";
            this.label48.Size = new System.Drawing.Size(235, 20);
            this.label48.TabIndex = 87;
            this.label48.Text = "PM DC high voltage side current";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(1156, 65);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(132, 105);
            this.button1.TabIndex = 89;
            this.button1.Text = "setting";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Lime;
            this.button2.ForeColor = System.Drawing.Color.Red;
            this.button2.Location = new System.Drawing.Point(1173, 223);
            this.button2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(101, 58);
            this.button2.TabIndex = 90;
            this.button2.Text = "ON";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.Red;
            this.button3.Location = new System.Drawing.Point(1173, 294);
            this.button3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(101, 60);
            this.button3.TabIndex = 91;
            this.button3.Text = "OFF";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // serialPort1
            // 
            this.serialPort1.BaudRate = 115200;
            this.serialPort1.PortName = "COM5";
            this.serialPort1.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.serialPort1_DataReceived);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1326, 573);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.textBox40);
            this.Controls.Add(this.label48);
            this.Controls.Add(this.textBox27);
            this.Controls.Add(this.label31);
            this.Controls.Add(this.label32);
            this.Controls.Add(this.textBox28);
            this.Controls.Add(this.label33);
            this.Controls.Add(this.textBox29);
            this.Controls.Add(this.label34);
            this.Controls.Add(this.textBox30);
            this.Controls.Add(this.label35);
            this.Controls.Add(this.textBox31);
            this.Controls.Add(this.label36);
            this.Controls.Add(this.textBox32);
            this.Controls.Add(this.label37);
            this.Controls.Add(this.textBox33);
            this.Controls.Add(this.label38);
            this.Controls.Add(this.textBox34);
            this.Controls.Add(this.label39);
            this.Controls.Add(this.textBox35);
            this.Controls.Add(this.label40);
            this.Controls.Add(this.textBox36);
            this.Controls.Add(this.label41);
            this.Controls.Add(this.textBox37);
            this.Controls.Add(this.label42);
            this.Controls.Add(this.textBox38);
            this.Controls.Add(this.label43);
            this.Controls.Add(this.textBox39);
            this.Controls.Add(this.label44);
            this.Controls.Add(this.label45);
            this.Controls.Add(this.label46);
            this.Controls.Add(this.label47);
            this.Controls.Add(this.label29);
            this.Controls.Add(this.textBox25);
            this.Controls.Add(this.label28);
            this.Controls.Add(this.textBox26);
            this.Controls.Add(this.label30);
            this.Controls.Add(this.textBox24);
            this.Controls.Add(this.label27);
            this.Controls.Add(this.textBox23);
            this.Controls.Add(this.label26);
            this.Controls.Add(this.textBox12);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.textBox13);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.textBox14);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.textBox15);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.textBox16);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.textBox17);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.textBox18);
            this.Controls.Add(this.label21);
            this.Controls.Add(this.textBox19);
            this.Controls.Add(this.label22);
            this.Controls.Add(this.textBox20);
            this.Controls.Add(this.label23);
            this.Controls.Add(this.textBox21);
            this.Controls.Add(this.label24);
            this.Controls.Add(this.textBox22);
            this.Controls.Add(this.label25);
            this.Controls.Add(this.textBox7);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.textBox8);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.textBox9);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.textBox10);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.textBox11);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.textBox4);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.textBox5);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.textBox6);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox textBox1;
        private TextBox textBox2;
        private Label label3;
        private TextBox textBox3;
        private Label label4;
        private TextBox textBox4;
        private Label label5;
        private TextBox textBox5;
        private Label label6;
        private TextBox textBox6;
        private Label label7;
        private Label label8;
        private TextBox textBox7;
        private Label label9;
        private TextBox textBox8;
        private Label label10;
        private TextBox textBox9;
        private Label label11;
        private Label label12;
        private TextBox textBox10;
        private Label label13;
        private TextBox textBox11;
        private Label label14;
        private TextBox textBox12;
        private Label label15;
        private TextBox textBox13;
        private Label label16;
        private TextBox textBox14;
        private Label label17;
        private TextBox textBox15;
        private Label label18;
        private TextBox textBox16;
        private Label label19;
        private TextBox textBox17;
        private Label label20;
        private TextBox textBox18;
        private Label label21;
        private TextBox textBox19;
        private Label label22;
        private TextBox textBox20;
        private Label label23;
        private TextBox textBox21;
        private Label label24;
        private TextBox textBox22;
        private Label label25;
        private TextBox textBox23;
        private Label label26;
        private TextBox textBox24;
        private Label label27;
        private TextBox textBox25;
        private Label label28;
        private TextBox textBox26;
        private Label label30;
        private Label label29;
        private TextBox textBox27;
        private Label label31;
        private Label label32;
        private TextBox textBox28;
        private Label label33;
        private TextBox textBox29;
        private Label label34;
        private TextBox textBox30;
        private Label label35;
        private TextBox textBox31;
        private Label label36;
        private TextBox textBox32;
        private Label label37;
        private TextBox textBox33;
        private Label label38;
        private TextBox textBox34;
        private Label label39;
        private TextBox textBox35;
        private Label label40;
        private TextBox textBox36;
        private Label label41;
        private TextBox textBox37;
        private Label label42;
        private TextBox textBox38;
        private Label label43;
        private TextBox textBox39;
        private Label label44;
        private Label label45;
        private Label label46;
        private Label label47;
        private TextBox textBox40;
        private Label label48;
        private Button button1;
        private Button button2;
        private Button button3;
        private System.IO.Ports.SerialPort serialPort1;
    }
}
