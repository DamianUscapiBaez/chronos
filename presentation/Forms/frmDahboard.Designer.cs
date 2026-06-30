namespace presentation
{
    partial class frmDahboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDahboard));
            pnlDashaborad = new Panel();
            pnlSiderBard = new Panel();
            pnlTopbar = new Panel();
            SuspendLayout();
            // 
            // pnlDashaborad
            // 
            pnlDashaborad.Location = new Point(235, 409);
            pnlDashaborad.Name = "pnlDashaborad";
            pnlDashaborad.Size = new Size(200, 100);
            pnlDashaborad.TabIndex = 0;
            // 
            // pnlSiderBard
            // 
            pnlSiderBard.Location = new Point(94, 347);
            pnlSiderBard.Name = "pnlSiderBard";
            pnlSiderBard.Size = new Size(200, 100);
            pnlSiderBard.TabIndex = 1;
            // 
            // pnlTopbar
            // 
            pnlTopbar.Location = new Point(657, 168);
            pnlTopbar.Name = "pnlTopbar";
            pnlTopbar.Size = new Size(200, 100);
            pnlTopbar.TabIndex = 2;
            // 
            // frmDahboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1136, 620);
            Controls.Add(pnlTopbar);
            Controls.Add(pnlSiderBard);
            Controls.Add(pnlDashaborad);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmDahboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmDahboard";
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlDashaborad;
        private Panel pnlSiderBard;
        private Panel pnlTopbar;
    }
}