namespace presentation.Forms
{
    partial class frmAttendance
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
            pbClose = new PictureBox();
            pbMinimize = new PictureBox();
            parrotFormHandle1 = new ReaLTaiizor.Controls.ParrotFormHandle();
            materialCard1 = new ReaLTaiizor.Controls.MaterialCard();
            pictureBox1 = new PictureBox();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            bigTextBox1 = new ReaLTaiizor.Controls.BigTextBox();
            label5 = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pbClose).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbMinimize).BeginInit();
            materialCard1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // pbClose
            // 
            pbClose.Image = Properties.Resources.window_close;
            pbClose.Location = new Point(665, 11);
            pbClose.Margin = new Padding(3, 2, 3, 2);
            pbClose.Name = "pbClose";
            pbClose.Size = new Size(28, 28);
            pbClose.SizeMode = PictureBoxSizeMode.Zoom;
            pbClose.TabIndex = 15;
            pbClose.TabStop = false;
            // 
            // pbMinimize
            // 
            pbMinimize.Image = Properties.Resources.window_minimize;
            pbMinimize.Location = new Point(633, 11);
            pbMinimize.Margin = new Padding(3, 2, 3, 2);
            pbMinimize.Name = "pbMinimize";
            pbMinimize.Size = new Size(28, 28);
            pbMinimize.SizeMode = PictureBoxSizeMode.Zoom;
            pbMinimize.TabIndex = 14;
            pbMinimize.TabStop = false;
            // 
            // parrotFormHandle1
            // 
            parrotFormHandle1.DockAtTop = true;
            parrotFormHandle1.HandleControl = this;
            // 
            // materialCard1
            // 
            materialCard1.BackColor = Color.FromArgb(255, 255, 255);
            materialCard1.Controls.Add(pictureBox3);
            materialCard1.Controls.Add(pictureBox2);
            materialCard1.Controls.Add(pictureBox1);
            materialCard1.Controls.Add(label9);
            materialCard1.Controls.Add(label8);
            materialCard1.Controls.Add(label7);
            materialCard1.Controls.Add(label6);
            materialCard1.Controls.Add(bigTextBox1);
            materialCard1.Controls.Add(label5);
            materialCard1.Depth = 0;
            materialCard1.ForeColor = Color.FromArgb(222, 0, 0, 0);
            materialCard1.Location = new Point(64, 181);
            materialCard1.Margin = new Padding(14);
            materialCard1.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            materialCard1.Name = "materialCard1";
            materialCard1.Padding = new Padding(14);
            materialCard1.Size = new Size(590, 272);
            materialCard1.TabIndex = 16;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.icon_keyboard;
            pictureBox1.Location = new Point(141, 219);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(20, 20);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 25;
            pictureBox1.TabStop = false;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = SystemColors.Highlight;
            label9.Location = new Point(244, 222);
            label9.Name = "label9";
            label9.Size = new Size(48, 17);
            label9.TabIndex = 21;
            label9.Text = "ENTER";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.75F);
            label8.ForeColor = SystemColors.ControlDarkDark;
            label8.Location = new Point(298, 222);
            label8.Name = "label8";
            label8.Size = new Size(161, 17);
            label8.TabIndex = 24;
            label8.Text = "para registar su asistencia";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F);
            label7.ForeColor = SystemColors.ControlDarkDark;
            label7.Location = new Point(167, 222);
            label7.Name = "label7";
            label7.Size = new Size(71, 17);
            label7.TabIndex = 22;
            label7.Text = "o presione";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ControlDarkDark;
            label6.Location = new Point(114, 116);
            label6.Name = "label6";
            label6.Size = new Size(358, 21);
            label6.TabIndex = 21;
            label6.Text = "Escriba su número de documento y presiona enter";
            // 
            // bigTextBox1
            // 
            bigTextBox1.BackColor = Color.Transparent;
            bigTextBox1.Font = new Font("Tahoma", 11F);
            bigTextBox1.ForeColor = Color.DimGray;
            bigTextBox1.Image = null;
            bigTextBox1.Location = new Point(36, 153);
            bigTextBox1.MaxLength = 32767;
            bigTextBox1.Multiline = false;
            bigTextBox1.Name = "bigTextBox1";
            bigTextBox1.ReadOnly = false;
            bigTextBox1.Size = new Size(520, 41);
            bigTextBox1.TabIndex = 23;
            bigTextBox1.Text = "bigTextBox1";
            bigTextBox1.TextAlignment = HorizontalAlignment.Left;
            bigTextBox1.UseSystemPasswordChar = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.InactiveCaptionText;
            label5.Location = new Point(189, 74);
            label5.Name = "label5";
            label5.Size = new Size(184, 32);
            label5.TabIndex = 22;
            label5.Text = "Ingrese su DNI";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Highlight;
            label1.Location = new Point(292, 49);
            label1.Name = "label1";
            label1.Size = new Size(109, 21);
            label1.TabIndex = 17;
            label1.Text = "BIENVENIDO";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.InactiveCaptionText;
            label2.Location = new Point(224, 70);
            label2.Name = "label2";
            label2.Size = new Size(222, 65);
            label2.TabIndex = 18;
            label2.Text = "08:24:36";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.Highlight;
            label3.Location = new Point(452, 98);
            label3.Name = "label3";
            label3.Size = new Size(48, 30);
            label3.TabIndex = 19;
            label3.Text = "AM";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ControlDarkDark;
            label4.Location = new Point(238, 146);
            label4.Name = "label4";
            label4.Size = new Size(208, 21);
            label4.TabIndex = 20;
            label4.Text = "Viernes, 27 de junio de 2026";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.icon_avatar;
            pictureBox2.Location = new Point(263, 17);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(50, 50);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 26;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.icon_identification;
            pictureBox3.Location = new Point(277, 28);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(25, 25);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 27;
            pictureBox3.TabStop = false;
            // 
            // frmAttendance
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 254);
            ClientSize = new Size(705, 501);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(materialCard1);
            Controls.Add(pbClose);
            Controls.Add(pbMinimize);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmAttendance";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmAttendance";
            ((System.ComponentModel.ISupportInitialize)pbClose).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbMinimize).EndInit();
            materialCard1.ResumeLayout(false);
            materialCard1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbClose;
        private PictureBox pbMinimize;
        private ReaLTaiizor.Controls.ParrotFormHandle parrotFormHandle1;
        private ReaLTaiizor.Controls.MaterialCard materialCard1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private ReaLTaiizor.Controls.BigTextBox bigTextBox1;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
    }
}