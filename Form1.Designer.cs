namespace clinica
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
            button1 = new Button();
            panel1 = new Panel();
            label1 = new Label();
            pictureBox2 = new PictureBox();
            button2 = new Button();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            label2 = new Label();
            pictureBox3 = new PictureBox();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            label8 = new Label();
            label7 = new Label();
            richTextBox5 = new RichTextBox();
            label6 = new Label();
            richTextBox4 = new RichTextBox();
            label5 = new Label();
            richTextBox3 = new RichTextBox();
            label4 = new Label();
            richTextBox2 = new RichTextBox();
            button3 = new Button();
            label3 = new Label();
            richTextBox1 = new RichTextBox();
            tabPage2 = new TabPage();
            button5 = new Button();
            listBox1 = new ListBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(24, 30, 54);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Nirmala UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.FromArgb(0, 126, 249);
            button1.Location = new Point(3, 28);
            button1.Name = "button1";
            button1.Size = new Size(194, 43);
            button1.TabIndex = 0;
            button1.Text = "Inserir cliente";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(24, 30, 54);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(button1);
            panel1.Location = new Point(0, 147);
            panel1.Name = "panel1";
            panel1.Size = new Size(193, 304);
            panel1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(11, 51);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 5;
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImage = Properties.Resources.helpline;
            pictureBox2.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox2.Location = new Point(5, 86);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(30, 28);
            pictureBox2.TabIndex = 4;
            pictureBox2.TabStop = false;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(24, 30, 54);
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Nirmala UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.FromArgb(0, 126, 249);
            button2.Location = new Point(5, 77);
            button2.Name = "button2";
            button2.Size = new Size(197, 43);
            button2.TabIndex = 3;
            button2.Text = "Sala de espera";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.add_removebg_preview;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(6, 36);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(30, 28);
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(24, 30, 54);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(pictureBox3);
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(193, 148);
            panel2.TabIndex = 3;
            panel2.Paint += panel2_Paint;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Nirmala UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(0, 126, 249);
            label2.Location = new Point(30, 101);
            label2.Name = "label2";
            label2.Size = new Size(121, 25);
            label2.TabIndex = 4;
            label2.Text = "Atendimento";
            // 
            // pictureBox3
            // 
            pictureBox3.BackgroundImage = Properties.Resources.file;
            pictureBox3.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox3.Location = new Point(59, 17);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(64, 68);
            pictureBox3.TabIndex = 5;
            pictureBox3.TabStop = false;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(188, -21);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(612, 472);
            tabControl1.TabIndex = 4;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.FromArgb(46, 51, 73);
            tabPage1.Controls.Add(label8);
            tabPage1.Controls.Add(label7);
            tabPage1.Controls.Add(richTextBox5);
            tabPage1.Controls.Add(label6);
            tabPage1.Controls.Add(richTextBox4);
            tabPage1.Controls.Add(label5);
            tabPage1.Controls.Add(richTextBox3);
            tabPage1.Controls.Add(label4);
            tabPage1.Controls.Add(richTextBox2);
            tabPage1.Controls.Add(button3);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(richTextBox1);
            tabPage1.ForeColor = Color.FromArgb(46, 51, 73);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(604, 444);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "tabPage1";
            tabPage1.Click += tabPage1_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.FromArgb(46, 51, 73);
            label8.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.FromArgb(0, 126, 249);
            label8.Location = new Point(18, 374);
            label8.Name = "label8";
            label8.Size = new Size(0, 32);
            label8.TabIndex = 11;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.FromArgb(46, 51, 73);
            label7.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.FromArgb(0, 126, 249);
            label7.Location = new Point(29, 118);
            label7.Name = "label7";
            label7.Size = new Size(201, 32);
            label7.TabIndex = 10;
            label7.Text = "Nome do médico";
            // 
            // richTextBox5
            // 
            richTextBox5.BackColor = Color.FromArgb(24, 30, 54);
            richTextBox5.BorderStyle = BorderStyle.None;
            richTextBox5.ForeColor = Color.White;
            richTextBox5.Location = new Point(245, 123);
            richTextBox5.Name = "richTextBox5";
            richTextBox5.Size = new Size(234, 29);
            richTextBox5.TabIndex = 9;
            richTextBox5.Text = "";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.FromArgb(46, 51, 73);
            label6.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(0, 126, 249);
            label6.Location = new Point(124, 203);
            label6.Name = "label6";
            label6.Size = new Size(106, 32);
            label6.TabIndex = 8;
            label6.Text = "Telefone";
            // 
            // richTextBox4
            // 
            richTextBox4.BackColor = Color.FromArgb(24, 30, 54);
            richTextBox4.BorderStyle = BorderStyle.None;
            richTextBox4.ForeColor = Color.White;
            richTextBox4.Location = new Point(245, 208);
            richTextBox4.Name = "richTextBox4";
            richTextBox4.Size = new Size(234, 29);
            richTextBox4.TabIndex = 7;
            richTextBox4.Text = "";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.FromArgb(46, 51, 73);
            label5.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(0, 126, 249);
            label5.Location = new Point(169, 160);
            label5.Name = "label5";
            label5.Size = new Size(61, 32);
            label5.TabIndex = 6;
            label5.Text = "NUS";
            // 
            // richTextBox3
            // 
            richTextBox3.BackColor = Color.FromArgb(24, 30, 54);
            richTextBox3.BorderStyle = BorderStyle.None;
            richTextBox3.ForeColor = Color.White;
            richTextBox3.Location = new Point(245, 165);
            richTextBox3.Name = "richTextBox3";
            richTextBox3.Size = new Size(234, 29);
            richTextBox3.TabIndex = 5;
            richTextBox3.Text = "";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.FromArgb(46, 51, 73);
            label4.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(0, 126, 249);
            label4.Location = new Point(134, 247);
            label4.Name = "label4";
            label4.Size = new Size(96, 32);
            label4.TabIndex = 4;
            label4.Text = "Morada";
            // 
            // richTextBox2
            // 
            richTextBox2.BackColor = Color.FromArgb(24, 30, 54);
            richTextBox2.BorderStyle = BorderStyle.None;
            richTextBox2.ForeColor = Color.White;
            richTextBox2.Location = new Point(245, 250);
            richTextBox2.Name = "richTextBox2";
            richTextBox2.Size = new Size(234, 29);
            richTextBox2.TabIndex = 3;
            richTextBox2.Text = "";
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(24, 30, 54);
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button3.ForeColor = Color.White;
            button3.Location = new Point(282, 311);
            button3.Name = "button3";
            button3.Size = new Size(158, 44);
            button3.TabIndex = 2;
            button3.Text = "Inserir";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.FromArgb(46, 51, 73);
            label3.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(0, 126, 249);
            label3.Location = new Point(37, 73);
            label3.Name = "label3";
            label3.Size = new Size(193, 32);
            label3.TabIndex = 1;
            label3.Text = "Nome do cliente";
            // 
            // richTextBox1
            // 
            richTextBox1.BackColor = Color.FromArgb(24, 30, 54);
            richTextBox1.BorderStyle = BorderStyle.None;
            richTextBox1.ForeColor = Color.White;
            richTextBox1.Location = new Point(245, 77);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.RightMargin = 2000;
            richTextBox1.Size = new Size(234, 29);
            richTextBox1.TabIndex = 0;
            richTextBox1.Text = "";
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.FromArgb(46, 51, 73);
            tabPage2.Controls.Add(button5);
            tabPage2.Controls.Add(listBox1);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(601, 423);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "tabPage2";
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(24, 30, 54);
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Nirmala UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button5.ForeColor = Color.FromArgb(0, 126, 249);
            button5.Location = new Point(348, 174);
            button5.Name = "button5";
            button5.Size = new Size(197, 43);
            button5.TabIndex = 6;
            button5.Text = "Atender cliente";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // listBox1
            // 
            listBox1.BackColor = Color.FromArgb(46, 51, 73);
            listBox1.BorderStyle = BorderStyle.None;
            listBox1.ForeColor = Color.White;
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(76, 77);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(233, 225);
            listBox1.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(46, 51, 73);
            ClientSize = new Size(800, 450);
            Controls.Add(tabControl1);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private Panel panel1;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Button button2;
        private Panel panel2;
        private Label label1;
        private Label label2;
        private PictureBox pictureBox3;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private Button button3;
        private Label label3;
        private RichTextBox richTextBox1;
        private Label label4;
        private RichTextBox richTextBox2;
        private Label label7;
        private RichTextBox richTextBox5;
        private Label label6;
        private RichTextBox richTextBox4;
        private Label label5;
        private RichTextBox richTextBox3;
        private Button button5;
        private ListBox listBox1;
        private Label label8;
    }
}
