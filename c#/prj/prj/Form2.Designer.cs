using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace prj
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.button1 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.textBox25 = new System.Windows.Forms.TextBox();
            this.label28 = new System.Windows.Forms.Label();
            this.label30 = new System.Windows.Forms.Label();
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
            this.label12 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.button8 = new System.Windows.Forms.Button();
            this.button9 = new System.Windows.Forms.Button();
            this.button10 = new System.Windows.Forms.Button();
            this.button11 = new System.Windows.Forms.Button();
            this.button13 = new System.Windows.Forms.Button();
            this.button14 = new System.Windows.Forms.Button();
            this.button15 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.button12 = new System.Windows.Forms.Button();
            this.button16 = new System.Windows.Forms.Button();
            this.button17 = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.button18 = new System.Windows.Forms.Button();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.button19 = new System.Windows.Forms.Button();
            this.button20 = new System.Windows.Forms.Button();
            this.button21 = new System.Windows.Forms.Button();
            this.button22 = new System.Windows.Forms.Button();
            this.button23 = new System.Windows.Forms.Button();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.textBox6 = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.textBox7 = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.button24 = new System.Windows.Forms.Button();
            this.textBox8 = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.button25 = new System.Windows.Forms.Button();
            this.button26 = new System.Windows.Forms.Button();
            this.button27 = new System.Windows.Forms.Button();
            this.button28 = new System.Windows.Forms.Button();
            this.button29 = new System.Windows.Forms.Button();
            this.textBox9 = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.label26 = new System.Windows.Forms.Label();
            this.textBox10 = new System.Windows.Forms.TextBox();
            this.label27 = new System.Windows.Forms.Label();
            this.textBox11 = new System.Windows.Forms.TextBox();
            this.label29 = new System.Windows.Forms.Label();
            this.textBox12 = new System.Windows.Forms.TextBox();
            this.label31 = new System.Windows.Forms.Label();
            this.textBox23 = new System.Windows.Forms.TextBox();
            this.label32 = new System.Windows.Forms.Label();
            this.label33 = new System.Windows.Forms.Label();
            this.button30 = new System.Windows.Forms.Button();
            this.textBox24 = new System.Windows.Forms.TextBox();
            this.label34 = new System.Windows.Forms.Label();
            this.button31 = new System.Windows.Forms.Button();
            this.textBox26 = new System.Windows.Forms.TextBox();
            this.label35 = new System.Windows.Forms.Label();
            this.button32 = new System.Windows.Forms.Button();
            this.button33 = new System.Windows.Forms.Button();
            this.label36 = new System.Windows.Forms.Label();
            this.button34 = new System.Windows.Forms.Button();
            this.button35 = new System.Windows.Forms.Button();
            this.label37 = new System.Windows.Forms.Label();
            this.button36 = new System.Windows.Forms.Button();
            this.button37 = new System.Windows.Forms.Button();
            this.label38 = new System.Windows.Forms.Label();
            this.button38 = new System.Windows.Forms.Button();
            this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
            this.label39 = new System.Windows.Forms.Label();
            this.textBox27 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(11, 10);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(86, 30);
            this.button1.TabIndex = 0;
            this.button1.Text = "back";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.Red;
            this.button3.Location = new System.Drawing.Point(1092, 411);
            this.button3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(101, 60);
            this.button3.TabIndex = 93;
            this.button3.Text = "OFF";
            this.button3.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Lime;
            this.button2.ForeColor = System.Drawing.Color.Red;
            this.button2.Location = new System.Drawing.Point(1092, 340);
            this.button2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(101, 58);
            this.button2.TabIndex = 92;
            this.button2.Text = "ON";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // textBox25
            // 
            this.textBox25.Location = new System.Drawing.Point(296, 411);
            this.textBox25.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox25.Name = "textBox25";
            this.textBox25.Size = new System.Drawing.Size(135, 26);
            this.textBox25.TabIndex = 119;
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Location = new System.Drawing.Point(11, 414);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(257, 20);
            this.label28.TabIndex = 118;
            this.label28.Text = "Level 2 over voltage protection time";
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.Location = new System.Drawing.Point(72, 404);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(0, 20);
            this.label30.TabIndex = 117;
            // 
            // textBox13
            // 
            this.textBox13.Location = new System.Drawing.Point(296, 455);
            this.textBox13.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox13.Name = "textBox13";
            this.textBox13.Size = new System.Drawing.Size(135, 26);
            this.textBox13.TabIndex = 116;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(5, 460);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(275, 20);
            this.label16.TabIndex = 115;
            this.label16.Text = "Level 1 under voltage protection value";
            // 
            // textBox14
            // 
            this.textBox14.Location = new System.Drawing.Point(296, 374);
            this.textBox14.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox14.Name = "textBox14";
            this.textBox14.Size = new System.Drawing.Size(135, 26);
            this.textBox14.TabIndex = 114;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(5, 377);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(264, 20);
            this.label17.TabIndex = 113;
            this.label17.Text = "Level 2 over voltage protection value";
            // 
            // textBox15
            // 
            this.textBox15.Location = new System.Drawing.Point(296, 334);
            this.textBox15.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox15.Name = "textBox15";
            this.textBox15.Size = new System.Drawing.Size(135, 26);
            this.textBox15.TabIndex = 112;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(11, 335);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(257, 20);
            this.label18.TabIndex = 111;
            this.label18.Text = "Level 1 over voltage protection time";
            // 
            // textBox16
            // 
            this.textBox16.Location = new System.Drawing.Point(296, 294);
            this.textBox16.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox16.Name = "textBox16";
            this.textBox16.Size = new System.Drawing.Size(135, 26);
            this.textBox16.TabIndex = 110;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(11, 296);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(264, 20);
            this.label19.TabIndex = 109;
            this.label19.Text = "Level 1 over voltage protection value";
            // 
            // textBox17
            // 
            this.textBox17.Location = new System.Drawing.Point(296, 254);
            this.textBox17.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox17.Name = "textBox17";
            this.textBox17.Size = new System.Drawing.Size(135, 26);
            this.textBox17.TabIndex = 108;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(40, 256);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(150, 20);
            this.label20.TabIndex = 107;
            this.label20.Text = "Power Factor adjust";
            // 
            // textBox18
            // 
            this.textBox18.Location = new System.Drawing.Point(296, 213);
            this.textBox18.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox18.Name = "textBox18";
            this.textBox18.Size = new System.Drawing.Size(135, 26);
            this.textBox18.TabIndex = 106;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(22, 215);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(216, 20);
            this.label21.TabIndex = 105;
            this.label21.Text = "DC DisCharge cut-off voltage";
            // 
            // textBox19
            // 
            this.textBox19.Location = new System.Drawing.Point(296, 173);
            this.textBox19.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox19.Name = "textBox19";
            this.textBox19.Size = new System.Drawing.Size(135, 26);
            this.textBox19.TabIndex = 104;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(22, 175);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(223, 20);
            this.label22.TabIndex = 103;
            this.label22.Text = "Power module DC side current";
            // 
            // textBox20
            // 
            this.textBox20.Location = new System.Drawing.Point(296, 136);
            this.textBox20.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox20.Name = "textBox20";
            this.textBox20.Size = new System.Drawing.Size(135, 26);
            this.textBox20.TabIndex = 102;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(22, 141);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(228, 20);
            this.label23.TabIndex = 101;
            this.label23.Text = "Power module DC side voltage ";
            // 
            // textBox21
            // 
            this.textBox21.Location = new System.Drawing.Point(296, 95);
            this.textBox21.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox21.Name = "textBox21";
            this.textBox21.Size = new System.Drawing.Size(135, 26);
            this.textBox21.TabIndex = 100;
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Location = new System.Drawing.Point(40, 98);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(182, 20);
            this.label24.TabIndex = 99;
            this.label24.Text = "System Total DC current";
            // 
            // textBox22
            // 
            this.textBox22.Location = new System.Drawing.Point(296, 55);
            this.textBox22.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox22.Name = "textBox22";
            this.textBox22.Size = new System.Drawing.Size(135, 26);
            this.textBox22.TabIndex = 98;
            this.textBox22.Click += new System.EventHandler(this.textBox22_Click);
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Location = new System.Drawing.Point(40, 58);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(144, 20);
            this.label25.TabIndex = 97;
            this.label25.Text = "System DC voltage";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(72, 367);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(0, 20);
            this.label12.TabIndex = 96;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(72, 166);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(0, 20);
            this.label8.TabIndex = 95;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(72, 48);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 20);
            this.label1.TabIndex = 94;
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(436, 53);
            this.button4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(86, 30);
            this.button4.TabIndex = 120;
            this.button4.Text = "SET";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(436, 93);
            this.button5.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(86, 30);
            this.button5.TabIndex = 121;
            this.button5.Text = "SET";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // button6
            // 
            this.button6.Location = new System.Drawing.Point(436, 173);
            this.button6.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(86, 30);
            this.button6.TabIndex = 123;
            this.button6.Text = "SET";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // button7
            // 
            this.button7.Location = new System.Drawing.Point(436, 134);
            this.button7.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(86, 30);
            this.button7.TabIndex = 122;
            this.button7.Text = "SET";
            this.button7.UseVisualStyleBackColor = true;
            this.button7.Click += new System.EventHandler(this.button7_Click);
            // 
            // button8
            // 
            this.button8.Location = new System.Drawing.Point(436, 330);
            this.button8.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(86, 30);
            this.button8.TabIndex = 127;
            this.button8.Text = "SET";
            this.button8.UseVisualStyleBackColor = true;
            this.button8.Click += new System.EventHandler(this.button8_Click);
            // 
            // button9
            // 
            this.button9.Location = new System.Drawing.Point(436, 291);
            this.button9.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(86, 30);
            this.button9.TabIndex = 126;
            this.button9.Text = "SET";
            this.button9.UseVisualStyleBackColor = true;
            this.button9.Click += new System.EventHandler(this.button9_Click);
            // 
            // button10
            // 
            this.button10.Location = new System.Drawing.Point(436, 250);
            this.button10.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button10.Name = "button10";
            this.button10.Size = new System.Drawing.Size(86, 30);
            this.button10.TabIndex = 125;
            this.button10.Text = "SET";
            this.button10.UseVisualStyleBackColor = true;
            this.button10.Click += new System.EventHandler(this.button10_Click);
            // 
            // button11
            // 
            this.button11.Location = new System.Drawing.Point(436, 210);
            this.button11.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button11.Name = "button11";
            this.button11.Size = new System.Drawing.Size(86, 30);
            this.button11.TabIndex = 124;
            this.button11.Text = "SET";
            this.button11.UseVisualStyleBackColor = true;
            this.button11.Click += new System.EventHandler(this.button11_Click);
            // 
            // button13
            // 
            this.button13.Location = new System.Drawing.Point(436, 453);
            this.button13.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button13.Name = "button13";
            this.button13.Size = new System.Drawing.Size(86, 30);
            this.button13.TabIndex = 130;
            this.button13.Text = "SET";
            this.button13.UseVisualStyleBackColor = true;
            this.button13.Click += new System.EventHandler(this.button13_Click);
            // 
            // button14
            // 
            this.button14.Location = new System.Drawing.Point(436, 412);
            this.button14.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button14.Name = "button14";
            this.button14.Size = new System.Drawing.Size(86, 30);
            this.button14.TabIndex = 129;
            this.button14.Text = "SET";
            this.button14.UseVisualStyleBackColor = true;
            this.button14.Click += new System.EventHandler(this.button14_Click);
            // 
            // button15
            // 
            this.button15.Location = new System.Drawing.Point(436, 372);
            this.button15.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button15.Name = "button15";
            this.button15.Size = new System.Drawing.Size(86, 30);
            this.button15.TabIndex = 128;
            this.button15.Text = "SET";
            this.button15.UseVisualStyleBackColor = true;
            this.button15.Click += new System.EventHandler(this.button15_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(127, 14);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(84, 20);
            this.label2.TabIndex = 131;
            this.label2.Text = "Green_led";
            // 
            // button12
            // 
            this.button12.Location = new System.Drawing.Point(212, 10);
            this.button12.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button12.Name = "button12";
            this.button12.Size = new System.Drawing.Size(66, 30);
            this.button12.TabIndex = 132;
            this.button12.Text = "blink";
            this.button12.UseVisualStyleBackColor = true;
            // 
            // button16
            // 
            this.button16.Location = new System.Drawing.Point(284, 10);
            this.button16.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button16.Name = "button16";
            this.button16.Size = new System.Drawing.Size(66, 30);
            this.button16.TabIndex = 133;
            this.button16.Text = "nomal";
            this.button16.UseVisualStyleBackColor = true;
            // 
            // button17
            // 
            this.button17.Location = new System.Drawing.Point(436, 494);
            this.button17.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button17.Name = "button17";
            this.button17.Size = new System.Drawing.Size(86, 30);
            this.button17.TabIndex = 136;
            this.button17.Text = "SET";
            this.button17.UseVisualStyleBackColor = true;
            this.button17.Click += new System.EventHandler(this.button17_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(296, 496);
            this.textBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(135, 26);
            this.textBox1.TabIndex = 135;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(5, 496);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(268, 20);
            this.label3.TabIndex = 134;
            this.label3.Text = "Level 1 under voltage protection time";
            // 
            // button18
            // 
            this.button18.Location = new System.Drawing.Point(985, 260);
            this.button18.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button18.Name = "button18";
            this.button18.Size = new System.Drawing.Size(86, 30);
            this.button18.TabIndex = 156;
            this.button18.Text = "SET";
            this.button18.UseVisualStyleBackColor = true;
            this.button18.Click += new System.EventHandler(this.button18_Click);
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(832, 260);
            this.textBox2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(135, 26);
            this.textBox2.TabIndex = 155;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(542, 260);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(278, 20);
            this.label4.TabIndex = 154;
            this.label4.Text = "Level 2 over frequence protection time";
            // 
            // button19
            // 
            this.button19.Location = new System.Drawing.Point(985, 219);
            this.button19.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button19.Name = "button19";
            this.button19.Size = new System.Drawing.Size(86, 30);
            this.button19.TabIndex = 153;
            this.button19.Text = "SET";
            this.button19.UseVisualStyleBackColor = true;
            this.button19.Click += new System.EventHandler(this.button19_Click);
            // 
            // button20
            // 
            this.button20.Location = new System.Drawing.Point(985, 178);
            this.button20.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button20.Name = "button20";
            this.button20.Size = new System.Drawing.Size(86, 30);
            this.button20.TabIndex = 152;
            this.button20.Text = "SET";
            this.button20.UseVisualStyleBackColor = true;
            this.button20.Click += new System.EventHandler(this.button20_Click);
            // 
            // button21
            // 
            this.button21.Location = new System.Drawing.Point(985, 138);
            this.button21.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button21.Name = "button21";
            this.button21.Size = new System.Drawing.Size(86, 30);
            this.button21.TabIndex = 151;
            this.button21.Text = "SET";
            this.button21.UseVisualStyleBackColor = true;
            this.button21.Click += new System.EventHandler(this.button21_Click);
            // 
            // button22
            // 
            this.button22.Location = new System.Drawing.Point(985, 97);
            this.button22.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button22.Name = "button22";
            this.button22.Size = new System.Drawing.Size(86, 30);
            this.button22.TabIndex = 150;
            this.button22.Text = "SET";
            this.button22.UseVisualStyleBackColor = true;
            this.button22.Click += new System.EventHandler(this.button22_Click);
            // 
            // button23
            // 
            this.button23.Location = new System.Drawing.Point(985, 58);
            this.button23.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button23.Name = "button23";
            this.button23.Size = new System.Drawing.Size(86, 30);
            this.button23.TabIndex = 149;
            this.button23.Text = "SET";
            this.button23.UseVisualStyleBackColor = true;
            this.button23.Click += new System.EventHandler(this.button23_Click);
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(832, 175);
            this.textBox3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(135, 26);
            this.textBox3.TabIndex = 148;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(547, 178);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(278, 20);
            this.label5.TabIndex = 147;
            this.label5.Text = "Level 1 over frequence protection time";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(608, 168);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(0, 20);
            this.label6.TabIndex = 146;
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(832, 219);
            this.textBox4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(135, 26);
            this.textBox4.TabIndex = 145;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(542, 224);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(285, 20);
            this.label7.TabIndex = 144;
            this.label7.Text = "Level 2 over frequence protection value";
            // 
            // textBox5
            // 
            this.textBox5.Location = new System.Drawing.Point(832, 138);
            this.textBox5.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new System.Drawing.Size(135, 26);
            this.textBox5.TabIndex = 143;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(542, 141);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(285, 20);
            this.label9.TabIndex = 142;
            this.label9.Text = "Level 1 over frequence protection value";
            // 
            // textBox6
            // 
            this.textBox6.Location = new System.Drawing.Point(832, 98);
            this.textBox6.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox6.Name = "textBox6";
            this.textBox6.Size = new System.Drawing.Size(135, 26);
            this.textBox6.TabIndex = 141;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(547, 99);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(268, 20);
            this.label10.TabIndex = 140;
            this.label10.Text = "Level 2 under voltage protection time";
            // 
            // textBox7
            // 
            this.textBox7.Location = new System.Drawing.Point(832, 58);
            this.textBox7.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox7.Name = "textBox7";
            this.textBox7.Size = new System.Drawing.Size(135, 26);
            this.textBox7.TabIndex = 139;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(547, 60);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(275, 20);
            this.label11.TabIndex = 138;
            this.label11.Text = "Level 2 under voltage protection value";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(608, 131);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(0, 20);
            this.label13.TabIndex = 137;
            // 
            // button24
            // 
            this.button24.Location = new System.Drawing.Point(985, 496);
            this.button24.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button24.Name = "button24";
            this.button24.Size = new System.Drawing.Size(86, 30);
            this.button24.TabIndex = 176;
            this.button24.Text = "SET";
            this.button24.UseVisualStyleBackColor = true;
            this.button24.Click += new System.EventHandler(this.button24_Click);
            // 
            // textBox8
            // 
            this.textBox8.Location = new System.Drawing.Point(832, 496);
            this.textBox8.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox8.Name = "textBox8";
            this.textBox8.Size = new System.Drawing.Size(135, 26);
            this.textBox8.TabIndex = 175;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(528, 496);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(277, 20);
            this.label14.TabIndex = 174;
            this.label14.Text = "Long time over voltage protection time";
            // 
            // button25
            // 
            this.button25.Location = new System.Drawing.Point(985, 455);
            this.button25.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button25.Name = "button25";
            this.button25.Size = new System.Drawing.Size(86, 30);
            this.button25.TabIndex = 173;
            this.button25.Text = "SET";
            this.button25.UseVisualStyleBackColor = true;
            this.button25.Click += new System.EventHandler(this.button25_Click);
            // 
            // button26
            // 
            this.button26.Location = new System.Drawing.Point(985, 414);
            this.button26.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button26.Name = "button26";
            this.button26.Size = new System.Drawing.Size(86, 30);
            this.button26.TabIndex = 172;
            this.button26.Text = "SET";
            this.button26.UseVisualStyleBackColor = true;
            this.button26.Click += new System.EventHandler(this.button26_Click);
            // 
            // button27
            // 
            this.button27.Location = new System.Drawing.Point(985, 374);
            this.button27.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button27.Name = "button27";
            this.button27.Size = new System.Drawing.Size(86, 30);
            this.button27.TabIndex = 171;
            this.button27.Text = "SET";
            this.button27.UseVisualStyleBackColor = true;
            this.button27.Click += new System.EventHandler(this.button27_Click);
            // 
            // button28
            // 
            this.button28.Location = new System.Drawing.Point(985, 333);
            this.button28.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button28.Name = "button28";
            this.button28.Size = new System.Drawing.Size(86, 30);
            this.button28.TabIndex = 170;
            this.button28.Text = "SET";
            this.button28.UseVisualStyleBackColor = true;
            this.button28.Click += new System.EventHandler(this.button28_Click);
            // 
            // button29
            // 
            this.button29.Location = new System.Drawing.Point(985, 294);
            this.button29.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button29.Name = "button29";
            this.button29.Size = new System.Drawing.Size(86, 30);
            this.button29.TabIndex = 169;
            this.button29.Text = "SET";
            this.button29.UseVisualStyleBackColor = true;
            this.button29.Click += new System.EventHandler(this.button29_Click);
            // 
            // textBox9
            // 
            this.textBox9.Location = new System.Drawing.Point(832, 411);
            this.textBox9.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox9.Name = "textBox9";
            this.textBox9.Size = new System.Drawing.Size(135, 26);
            this.textBox9.TabIndex = 168;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(528, 416);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(289, 20);
            this.label15.TabIndex = 167;
            this.label15.Text = "Level 2 under frequence protection time";
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Location = new System.Drawing.Point(595, 404);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(0, 20);
            this.label26.TabIndex = 166;
            // 
            // textBox10
            // 
            this.textBox10.Location = new System.Drawing.Point(832, 455);
            this.textBox10.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox10.Name = "textBox10";
            this.textBox10.Size = new System.Drawing.Size(135, 26);
            this.textBox10.TabIndex = 165;
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Location = new System.Drawing.Point(528, 460);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(284, 20);
            this.label27.TabIndex = 164;
            this.label27.Text = "Long time over voltage protection value";
            // 
            // textBox11
            // 
            this.textBox11.Location = new System.Drawing.Point(832, 374);
            this.textBox11.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox11.Name = "textBox11";
            this.textBox11.Size = new System.Drawing.Size(135, 26);
            this.textBox11.TabIndex = 163;
            // 
            // label29
            // 
            this.label29.AutoSize = true;
            this.label29.Location = new System.Drawing.Point(528, 377);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(296, 20);
            this.label29.TabIndex = 162;
            this.label29.Text = "Level 2 under frequence protection value";
            // 
            // textBox12
            // 
            this.textBox12.Location = new System.Drawing.Point(832, 334);
            this.textBox12.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox12.Name = "textBox12";
            this.textBox12.Size = new System.Drawing.Size(135, 26);
            this.textBox12.TabIndex = 161;
            // 
            // label31
            // 
            this.label31.AutoSize = true;
            this.label31.Location = new System.Drawing.Point(534, 335);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(289, 20);
            this.label31.TabIndex = 160;
            this.label31.Text = "Level 1 under frequence protection time";
            // 
            // textBox23
            // 
            this.textBox23.Location = new System.Drawing.Point(832, 294);
            this.textBox23.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox23.Name = "textBox23";
            this.textBox23.Size = new System.Drawing.Size(135, 26);
            this.textBox23.TabIndex = 159;
            // 
            // label32
            // 
            this.label32.AutoSize = true;
            this.label32.Location = new System.Drawing.Point(532, 296);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(296, 20);
            this.label32.TabIndex = 158;
            this.label32.Text = "Level 1 under frequence protection value";
            // 
            // label33
            // 
            this.label33.AutoSize = true;
            this.label33.Location = new System.Drawing.Point(595, 367);
            this.label33.Name = "label33";
            this.label33.Size = new System.Drawing.Size(0, 20);
            this.label33.TabIndex = 157;
            // 
            // button30
            // 
            this.button30.Location = new System.Drawing.Point(475, 540);
            this.button30.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button30.Name = "button30";
            this.button30.Size = new System.Drawing.Size(86, 30);
            this.button30.TabIndex = 179;
            this.button30.Text = "SET";
            this.button30.UseVisualStyleBackColor = true;
            // 
            // textBox24
            // 
            this.textBox24.Location = new System.Drawing.Point(335, 542);
            this.textBox24.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox24.Name = "textBox24";
            this.textBox24.Size = new System.Drawing.Size(135, 26);
            this.textBox24.TabIndex = 178;
            // 
            // label34
            // 
            this.label34.AutoSize = true;
            this.label34.Location = new System.Drawing.Point(5, 542);
            this.label34.Name = "label34";
            this.label34.Size = new System.Drawing.Size(313, 20);
            this.label34.TabIndex = 177;
            this.label34.Text = "Power module DC high voltage side voltage";
            // 
            // button31
            // 
            this.button31.Location = new System.Drawing.Point(1045, 542);
            this.button31.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button31.Name = "button31";
            this.button31.Size = new System.Drawing.Size(86, 30);
            this.button31.TabIndex = 182;
            this.button31.Text = "SET";
            this.button31.UseVisualStyleBackColor = true;
            // 
            // textBox26
            // 
            this.textBox26.Location = new System.Drawing.Point(904, 545);
            this.textBox26.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox26.Name = "textBox26";
            this.textBox26.Size = new System.Drawing.Size(135, 26);
            this.textBox26.TabIndex = 181;
            // 
            // label35
            // 
            this.label35.AutoSize = true;
            this.label35.Location = new System.Drawing.Point(579, 547);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(312, 20);
            this.label35.TabIndex = 180;
            this.label35.Text = "Power module DC high voltage side current";
            // 
            // button32
            // 
            this.button32.Location = new System.Drawing.Point(475, 10);
            this.button32.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button32.Name = "button32";
            this.button32.Size = new System.Drawing.Size(66, 30);
            this.button32.TabIndex = 185;
            this.button32.Text = "not sleep";
            this.button32.UseVisualStyleBackColor = true;
            // 
            // button33
            // 
            this.button33.Location = new System.Drawing.Point(404, 10);
            this.button33.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button33.Name = "button33";
            this.button33.Size = new System.Drawing.Size(66, 30);
            this.button33.TabIndex = 184;
            this.button33.Text = "sleep";
            this.button33.UseVisualStyleBackColor = true;
            // 
            // label36
            // 
            this.label36.AutoSize = true;
            this.label36.Location = new System.Drawing.Point(357, 14);
            this.label36.Name = "label36";
            this.label36.Size = new System.Drawing.Size(47, 20);
            this.label36.TabIndex = 183;
            this.label36.Text = "sleep";
            // 
            // button34
            // 
            this.button34.Location = new System.Drawing.Point(729, 10);
            this.button34.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button34.Name = "button34";
            this.button34.Size = new System.Drawing.Size(66, 30);
            this.button34.TabIndex = 188;
            this.button34.Text = "forbit";
            this.button34.UseVisualStyleBackColor = true;
            // 
            // button35
            // 
            this.button35.Location = new System.Drawing.Point(658, 10);
            this.button35.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button35.Name = "button35";
            this.button35.Size = new System.Drawing.Size(66, 30);
            this.button35.TabIndex = 187;
            this.button35.Text = "enable";
            this.button35.UseVisualStyleBackColor = true;
            // 
            // label37
            // 
            this.label37.AutoSize = true;
            this.label37.Location = new System.Drawing.Point(547, 14);
            this.label37.Name = "label37";
            this.label37.Size = new System.Drawing.Size(113, 20);
            this.label37.TabIndex = 186;
            this.label37.Text = "Walk-in enable";
            // 
            // button36
            // 
            this.button36.Location = new System.Drawing.Point(984, 10);
            this.button36.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button36.Name = "button36";
            this.button36.Size = new System.Drawing.Size(66, 30);
            this.button36.TabIndex = 191;
            this.button36.Text = "GCI";
            this.button36.UseVisualStyleBackColor = true;
            // 
            // button37
            // 
            this.button37.Location = new System.Drawing.Point(913, 10);
            this.button37.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button37.Name = "button37";
            this.button37.Size = new System.Drawing.Size(66, 30);
            this.button37.TabIndex = 190;
            this.button37.Text = "rectification";
            this.button37.UseVisualStyleBackColor = true;
            // 
            // label38
            // 
            this.label38.AutoSize = true;
            this.label38.Location = new System.Drawing.Point(802, 14);
            this.label38.Name = "label38";
            this.label38.Size = new System.Drawing.Size(111, 20);
            this.label38.TabIndex = 189;
            this.label38.Text = "Working mode";
            // 
            // button38
            // 
            this.button38.Location = new System.Drawing.Point(1055, 10);
            this.button38.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button38.Name = "button38";
            this.button38.Size = new System.Drawing.Size(66, 30);
            this.button38.TabIndex = 192;
            this.button38.Text = "OGI";
            this.button38.UseVisualStyleBackColor = true;
            // 
            // serialPort1
            // 
            this.serialPort1.BaudRate = 115200;
            this.serialPort1.PortName = "COM5";
            this.serialPort1.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.serialPort1_DataReceived);
            // 
            // label39
            // 
            this.label39.AutoSize = true;
            this.label39.Location = new System.Drawing.Point(1099, 131);
            this.label39.Name = "label39";
            this.label39.Size = new System.Drawing.Size(92, 20);
            this.label39.TabIndex = 193;
            this.label39.Text = "status send";
            this.label39.Click += new System.EventHandler(this.label39_Click);
            // 
            // textBox27
            // 
            this.textBox27.Location = new System.Drawing.Point(1103, 153);
            this.textBox27.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox27.Name = "textBox27";
            this.textBox27.Size = new System.Drawing.Size(87, 26);
            this.textBox27.TabIndex = 195;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1203, 574);
            this.Controls.Add(this.textBox27);
            this.Controls.Add(this.label39);
            this.Controls.Add(this.button38);
            this.Controls.Add(this.button36);
            this.Controls.Add(this.button37);
            this.Controls.Add(this.label38);
            this.Controls.Add(this.button34);
            this.Controls.Add(this.button35);
            this.Controls.Add(this.label37);
            this.Controls.Add(this.button32);
            this.Controls.Add(this.button33);
            this.Controls.Add(this.label36);
            this.Controls.Add(this.button31);
            this.Controls.Add(this.textBox26);
            this.Controls.Add(this.label35);
            this.Controls.Add(this.button30);
            this.Controls.Add(this.textBox24);
            this.Controls.Add(this.label34);
            this.Controls.Add(this.button24);
            this.Controls.Add(this.textBox8);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.button25);
            this.Controls.Add(this.button26);
            this.Controls.Add(this.button27);
            this.Controls.Add(this.button28);
            this.Controls.Add(this.button29);
            this.Controls.Add(this.textBox9);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.label26);
            this.Controls.Add(this.textBox10);
            this.Controls.Add(this.label27);
            this.Controls.Add(this.textBox11);
            this.Controls.Add(this.label29);
            this.Controls.Add(this.textBox12);
            this.Controls.Add(this.label31);
            this.Controls.Add(this.textBox23);
            this.Controls.Add(this.label32);
            this.Controls.Add(this.label33);
            this.Controls.Add(this.button18);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.button19);
            this.Controls.Add(this.button20);
            this.Controls.Add(this.button21);
            this.Controls.Add(this.button22);
            this.Controls.Add(this.button23);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.textBox4);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.textBox5);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.textBox6);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.textBox7);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.button17);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.button16);
            this.Controls.Add(this.button12);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.button13);
            this.Controls.Add(this.button14);
            this.Controls.Add(this.button15);
            this.Controls.Add(this.button8);
            this.Controls.Add(this.button9);
            this.Controls.Add(this.button10);
            this.Controls.Add(this.button11);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.button7);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.textBox25);
            this.Controls.Add(this.label28);
            this.Controls.Add(this.label30);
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
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Form2";
            this.Text = " ";
            this.Load += new System.EventHandler(this.Form2_Load_1);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Button button1;
        private Button button3;
        private Button button2;
        private TextBox textBox25;
        private Label label28;
        private Label label30;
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
        private Label label12;
        private Label label8;
        private Label label1;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button button9;
        private Button button10;
        private Button button11;
        private Button button13;
        private Button button14;
        private Button button15;
        private Label label2;
        private Button button12;
        private Button button16;
        private Button button17;
        private TextBox textBox1;
        private Label label3;
        private Button button18;
        private TextBox textBox2;
        private Label label4;
        private Button button19;
        private Button button20;
        private Button button21;
        private Button button22;
        private Button button23;
        private TextBox textBox3;
        private Label label5;
        private Label label6;
        private TextBox textBox4;
        private Label label7;
        private TextBox textBox5;
        private Label label9;
        private TextBox textBox6;
        private Label label10;
        private TextBox textBox7;
        private Label label11;
        private Label label13;
        private Button button24;
        private TextBox textBox8;
        private Label label14;
        private Button button25;
        private Button button26;
        private Button button27;
        private Button button28;
        private Button button29;
        private TextBox textBox9;
        private Label label15;
        private Label label26;
        private TextBox textBox10;
        private Label label27;
        private TextBox textBox11;
        private Label label29;
        private TextBox textBox12;
        private Label label31;
        private TextBox textBox23;
        private Label label32;
        private Label label33;
        private Button button30;
        private TextBox textBox24;
        private Label label34;
        private Button button31;
        private TextBox textBox26;
        private Label label35;
        private Button button32;
        private Button button33;
        private Label label36;
        private Button button34;
        private Button button35;
        private Label label37;
        private Button button36;
        private Button button37;
        private Label label38;
        private Button button38;
        private System.IO.Ports.SerialPort serialPort1;
        private Label label39;
        private TextBox textBox27;
    }
}