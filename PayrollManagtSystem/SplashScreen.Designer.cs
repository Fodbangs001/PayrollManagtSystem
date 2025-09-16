namespace PayrollManagtSystem
{
    partial class SplashScreen
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.PictureBox pictureBoxLogo;
        private System.Windows.Forms.Label lblAppName;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label lblLoading;
        private System.Windows.Forms.Label lblCopyright;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pictureBoxLogo = new PictureBox();
            lblAppName = new Label();
            progressBar = new ProgressBar();
            lblLoading = new Label();
            lblCopyright = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxLogo
            // 
            pictureBoxLogo.Location = new Point(50, 20);
            pictureBoxLogo.Name = "pictureBoxLogo";
            pictureBoxLogo.Size = new Size(500, 140);
            pictureBoxLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxLogo.TabIndex = 0;
            pictureBoxLogo.TabStop = false;
            // 
            // lblAppName
            // 
            lblAppName.AutoSize = true;
            lblAppName.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblAppName.ForeColor = Color.Black;
            lblAppName.Location = new Point(50, 170);
            lblAppName.Name = "lblAppName";
            lblAppName.Size = new Size(474, 46);
            lblAppName.TabIndex = 1;
            lblAppName.Text = "Payroll Management System";
            lblAppName.TextAlign = ContentAlignment.MiddleCenter;
            lblAppName.Click += lblAppName_Click;
            // 
            // progressBar
            // 
            progressBar.ForeColor = Color.Teal;
            progressBar.Location = new Point(150, 260);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(300, 8);
            progressBar.TabIndex = 2;
            // 
            // lblLoading
            // 
            lblLoading.AutoSize = true;
            lblLoading.Font = new Font("Segoe UI", 12F);
            lblLoading.ForeColor = Color.Black;
            lblLoading.Location = new Point(250, 220);
            lblLoading.Name = "lblLoading";
            lblLoading.Size = new Size(127, 28);
            lblLoading.TabIndex = 2;
            lblLoading.Text = "Loading... 0%";
            lblLoading.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCopyright
            // 
            lblCopyright.AutoSize = true;
            lblCopyright.Font = new Font("Segoe UI", 10F);
            lblCopyright.ForeColor = Color.Black;
            lblCopyright.Location = new Point(18, 320);
            lblCopyright.Name = "lblCopyright";
            lblCopyright.Size = new Size(371, 23);
            lblCopyright.TabIndex = 4;
            lblCopyright.Text = "Copyright © 2025, Payroll Management System";
            // 
            // SplashScreen
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(600, 350);
            Controls.Add(lblCopyright);
            Controls.Add(lblLoading);
            Controls.Add(progressBar);
            Controls.Add(lblAppName);
            Controls.Add(pictureBoxLogo);
            FormBorderStyle = FormBorderStyle.None;
            Name = "SplashScreen";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SplashScreen";
            Load += SplashScreen_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
