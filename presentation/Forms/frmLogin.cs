using presentation.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace presentation
{
    public partial class frmLogin : Form
    {
        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(int left, int top, int right, int bottom, int widthEllipse, int heightEllipse);
        bool hiddenPassword = true;

        public frmLogin()
        {
            InitializeComponent();
            Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 20, 20));
        }

        private void pbMinimize_MouseEnter(object sender, EventArgs e)
        {
            pbMinimize.Image = Resources.window_minimize_hover;
        }

        private void pbMinimize_MouseLeave(object sender, EventArgs e)
        {
            pbMinimize.Image = Resources.window_minimize;
        }

        private void pbClose_MouseEnter(object sender, EventArgs e)
        {
            pbClose.Image = Resources.window_close_hover;
        }

        private void pbClose_MouseLeave(object sender, EventArgs e)
        {
            pbClose.Image = Resources.window_close;
        }

        private void pbEye_Click(object sender, EventArgs e)
        {
            hiddenPassword = !hiddenPassword;
            if (hiddenPassword)
            {
                pbEye.Image = Resources.icon_hidden;
                txtPassword.UseSystemPasswordChar = true;
            }
            else
            {
                pbEye.Image = Resources.icon_eye;
                txtPassword.UseSystemPasswordChar = false;
            }
        }

        private void pbClose_Click(object sender, EventArgs e)
        {
            System.Windows.Forms.Application.Exit();
        }

        private void pbMinimize_Click(object sender, EventArgs e)
        {
            while (WindowState != FormWindowState.Minimized)
            {
                WindowState = FormWindowState.Minimized;
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            this.Hide();

            frmDahboard dashboard = new frmDahboard();
            dashboard.ShowDialog();

            this.Close();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            this.Region = Region.FromHrgn(
       CreateRoundRectRgn(0, 0, this.Width, this.Height, 20, 20));

            pnlTxtUserName.Region = Region.FromHrgn(
                CreateRoundRectRgn(0, 0, pnlTxtUserName.Width +1, pnlTxtUserName.Height +1, 20, 20));

            pnlTxtPassword.Region = Region.FromHrgn(
                CreateRoundRectRgn(0, 0, pnlTxtPassword.Width + 1, pnlTxtPassword.Height + 1, 20, 20));
        }
    }
}
