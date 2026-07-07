namespace presentation
{
    partial class frmLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLogin));
            pFHFrmLogin = new ReaLTaiizor.Controls.ParrotFormHandle();
            pbClose = new PictureBox();
            pbMinimize = new PictureBox();
            pbLogo = new PictureBox();
            lbTitle = new Label();
            pbFooter = new PictureBox();
            btnLogin = new Button();
            lbVersionApp = new Label();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            pnlTxtUserName = new ReaLTaiizor.Controls.MaterialCard();
            txtUser = new TextBox();
            pbUser = new PictureBox();
            pnlTxtPassword = new ReaLTaiizor.Controls.MaterialCard();
            pbEye = new PictureBox();
            txtPassword = new TextBox();
            pbLock = new PictureBox();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)pbClose).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbMinimize).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbLogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbFooter).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlTxtUserName.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbUser).BeginInit();
            pnlTxtPassword.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbEye).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbLock).BeginInit();
            SuspendLayout();
            // 
            // pFHFrmLogin
            // 
            pFHFrmLogin.DockAtTop = true;
            pFHFrmLogin.HandleControl = this;
            // 
            // pbClose
            // 
            pbClose.Image = Properties.Resources.window_close;
            pbClose.Location = new Point(380, 11);
            pbClose.Margin = new Padding(3, 2, 3, 2);
            pbClose.Name = "pbClose";
            pbClose.Size = new Size(28, 28);
            pbClose.SizeMode = PictureBoxSizeMode.Zoom;
            pbClose.TabIndex = 13;
            pbClose.TabStop = false;
            pbClose.Click += pbClose_Click;
            pbClose.MouseEnter += pbClose_MouseEnter;
            pbClose.MouseLeave += pbClose_MouseLeave;
            // 
            // pbMinimize
            // 
            pbMinimize.Image = Properties.Resources.window_minimize;
            pbMinimize.Location = new Point(348, 11);
            pbMinimize.Margin = new Padding(3, 2, 3, 2);
            pbMinimize.Name = "pbMinimize";
            pbMinimize.Size = new Size(28, 28);
            pbMinimize.SizeMode = PictureBoxSizeMode.Zoom;
            pbMinimize.TabIndex = 12;
            pbMinimize.TabStop = false;
            pbMinimize.Click += pbMinimize_Click;
            pbMinimize.MouseEnter += pbMinimize_MouseEnter;
            pbMinimize.MouseLeave += pbMinimize_MouseLeave;
            // 
            // pbLogo
            // 
            pbLogo.BackColor = Color.Transparent;
            pbLogo.Image = Properties.Resources.logo_chronos;
            pbLogo.Location = new Point(-1, 53);
            pbLogo.Margin = new Padding(3, 2, 3, 2);
            pbLogo.Name = "pbLogo";
            pbLogo.Size = new Size(422, 110);
            pbLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pbLogo.TabIndex = 11;
            pbLogo.TabStop = false;
            // 
            // lbTitle
            // 
            lbTitle.AutoSize = true;
            lbTitle.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbTitle.ForeColor = Color.DarkBlue;
            lbTitle.Location = new Point(127, 172);
            lbTitle.Name = "lbTitle";
            lbTitle.Size = new Size(161, 37);
            lbTitle.TabIndex = 16;
            lbTitle.Text = "Bienvenido";
            // 
            // pbFooter
            // 
            pbFooter.Image = Properties.Resources.fondo_footer;
            pbFooter.Location = new Point(-1, 446);
            pbFooter.Name = "pbFooter";
            pbFooter.Size = new Size(422, 115);
            pbFooter.SizeMode = PictureBoxSizeMode.StretchImage;
            pbFooter.TabIndex = 24;
            pbFooter.TabStop = false;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(0, 117, 214);
            btnLogin.BackgroundImageLayout = ImageLayout.None;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.White;
            btnLogin.Image = Properties.Resources.icon_login;
            btnLogin.Location = new Point(49, 418);
            btnLogin.Margin = new Padding(3, 2, 3, 2);
            btnLogin.Name = "btnLogin";
            btnLogin.RightToLeft = RightToLeft.No;
            btnLogin.Size = new Size(320, 44);
            btnLogin.TabIndex = 25;
            btnLogin.Text = "   INICIAR SESION";
            btnLogin.TextAlign = ContentAlignment.MiddleRight;
            btnLogin.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // lbVersionApp
            // 
            lbVersionApp.AutoSize = true;
            lbVersionApp.BackColor = Color.FromArgb(234, 242, 252);
            lbVersionApp.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbVersionApp.ForeColor = SystemColors.ControlDarkDark;
            lbVersionApp.Location = new Point(302, 528);
            lbVersionApp.Name = "lbVersionApp";
            lbVersionApp.Size = new Size(82, 17);
            lbVersionApp.TabIndex = 26;
            lbVersionApp.Text = "Versión 1.0.0";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.FromArgb(234, 242, 252);
            pictureBox1.Image = Properties.Resources.icon_InfoVersion;
            pictureBox1.Location = new Point(389, 526);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(20, 20);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 27;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label1.ForeColor = Color.DarkBlue;
            label1.Location = new Point(32, 249);
            label1.Name = "label1";
            label1.Size = new Size(64, 17);
            label1.TabIndex = 28;
            label1.Text = "USUARIO";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label2.ForeColor = Color.DarkBlue;
            label2.Location = new Point(32, 331);
            label2.Name = "label2";
            label2.Size = new Size(94, 17);
            label2.TabIndex = 29;
            label2.Text = "CONTRASEÑA";
            // 
            // pnlTxtUserName
            // 
            pnlTxtUserName.BackColor = Color.FromArgb(255, 255, 255);
            pnlTxtUserName.Controls.Add(txtUser);
            pnlTxtUserName.Controls.Add(pbUser);
            pnlTxtUserName.Depth = 0;
            pnlTxtUserName.ForeColor = Color.FromArgb(222, 0, 0, 0);
            pnlTxtUserName.Location = new Point(32, 276);
            pnlTxtUserName.Margin = new Padding(3, 2, 3, 2);
            pnlTxtUserName.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            pnlTxtUserName.Name = "pnlTxtUserName";
            pnlTxtUserName.Padding = new Padding(14);
            pnlTxtUserName.Size = new Size(360, 42);
            pnlTxtUserName.TabIndex = 30;
            // 
            // txtUser
            // 
            txtUser.BorderStyle = BorderStyle.None;
            txtUser.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUser.ForeColor = Color.Gray;
            txtUser.Location = new Point(40, 10);
            txtUser.Margin = new Padding(3, 2, 3, 2);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(312, 22);
            txtUser.TabIndex = 23;
            // 
            // pbUser
            // 
            pbUser.Image = Properties.Resources.icon_user;
            pbUser.Location = new Point(9, 9);
            pbUser.Margin = new Padding(3, 2, 3, 2);
            pbUser.Name = "pbUser";
            pbUser.Size = new Size(25, 25);
            pbUser.SizeMode = PictureBoxSizeMode.Zoom;
            pbUser.TabIndex = 22;
            pbUser.TabStop = false;
            // 
            // pnlTxtPassword
            // 
            pnlTxtPassword.BackColor = Color.FromArgb(255, 255, 255);
            pnlTxtPassword.Controls.Add(pbEye);
            pnlTxtPassword.Controls.Add(txtPassword);
            pnlTxtPassword.Controls.Add(pbLock);
            pnlTxtPassword.Depth = 0;
            pnlTxtPassword.ForeColor = Color.FromArgb(222, 0, 0, 0);
            pnlTxtPassword.Location = new Point(32, 358);
            pnlTxtPassword.Margin = new Padding(3, 2, 3, 2);
            pnlTxtPassword.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            pnlTxtPassword.Name = "pnlTxtPassword";
            pnlTxtPassword.Padding = new Padding(14);
            pnlTxtPassword.Size = new Size(360, 42);
            pnlTxtPassword.TabIndex = 31;
            // 
            // pbEye
            // 
            pbEye.Image = Properties.Resources.icon_hidden;
            pbEye.Location = new Point(328, 9);
            pbEye.Margin = new Padding(3, 2, 3, 2);
            pbEye.Name = "pbEye";
            pbEye.Size = new Size(25, 25);
            pbEye.SizeMode = PictureBoxSizeMode.Zoom;
            pbEye.TabIndex = 29;
            pbEye.TabStop = false;
            pbEye.Click += pbEye_Click;
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.ForeColor = Color.Gray;
            txtPassword.Location = new Point(38, 10);
            txtPassword.Margin = new Padding(3, 2, 3, 2);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(284, 22);
            txtPassword.TabIndex = 28;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // pbLock
            // 
            pbLock.Image = Properties.Resources.icon_lock;
            pbLock.Location = new Point(7, 9);
            pbLock.Margin = new Padding(3, 2, 3, 2);
            pbLock.Name = "pbLock";
            pbLock.Size = new Size(25, 25);
            pbLock.SizeMode = PictureBoxSizeMode.Zoom;
            pbLock.TabIndex = 27;
            pbLock.TabStop = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Gray;
            label3.Location = new Point(104, 214);
            label3.Name = "label3";
            label3.Size = new Size(199, 21);
            label3.TabIndex = 32;
            label3.Text = "Inicia sesión para continuar";
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 254);
            ClientSize = new Size(420, 560);
            Controls.Add(label3);
            Controls.Add(pnlTxtPassword);
            Controls.Add(pnlTxtUserName);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Controls.Add(lbVersionApp);
            Controls.Add(btnLogin);
            Controls.Add(pbFooter);
            Controls.Add(lbTitle);
            Controls.Add(pbClose);
            Controls.Add(pbMinimize);
            Controls.Add(pbLogo);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 2, 3, 2);
            Name = "frmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmLogin";
            Load += frmLogin_Load;
            ((System.ComponentModel.ISupportInitialize)pbClose).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbMinimize).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbLogo).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbFooter).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlTxtUserName.ResumeLayout(false);
            pnlTxtUserName.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbUser).EndInit();
            pnlTxtPassword.ResumeLayout(false);
            pnlTxtPassword.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbEye).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbLock).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ReaLTaiizor.Controls.ParrotFormHandle pFHFrmLogin;
        private PictureBox pbClose;
        private PictureBox pbMinimize;
        private PictureBox pbLogo;
        private Label lbTitle;
        private PictureBox pbFooter;
        private Button btnLogin;
        private Label lbVersionApp;
        private PictureBox pictureBox1;
        private Label label2;
        private Label label1;
        private TextBox txtUser;
        private PictureBox pbUser;
        private ReaLTaiizor.Controls.MaterialCard pnlTxtPassword;
        private PictureBox pbEye;
        private TextBox txtPassword;
        private PictureBox pbLock;
        private ReaLTaiizor.Controls.MaterialCard pnlTxtUserName;
        private Label label3;
    }
}