namespace PayrollManagtSystem
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label lblNoAccount;
        private System.Windows.Forms.Button btnCreateAccount;
        private System.Windows.Forms.Button btnResetPassword;
        private System.Windows.Forms.Label lblHelpHeader;
        private System.Windows.Forms.Label lblHelpText;
        private System.Windows.Forms.Panel mainContainer;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.BackColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            // Top header with title
            lblHeader = new System.Windows.Forms.Label
            {
                Text = "LawFirm Manager",
                Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular),
                ForeColor = System.Drawing.Color.White,
                AutoSize = true,
                Location = new System.Drawing.Point(20, 15)
            };

            btnClose = new System.Windows.Forms.Button
            {
                Text = "×",
                Font = new System.Drawing.Font("Segoe UI", 16F),
                ForeColor = System.Drawing.Color.White,
                FlatStyle = System.Windows.Forms.FlatStyle.Flat,
                Size = new System.Drawing.Size(40, 40),
                Location = new System.Drawing.Point(this.Width - 45, 5),
                Cursor = System.Windows.Forms.Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => this.Close();

            // Main container
            mainContainer = new System.Windows.Forms.Panel
            {
                AutoSize = true,
                AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink,
                MaximumSize = new System.Drawing.Size(500, 0),
                Padding = new System.Windows.Forms.Padding(30),
                Location = new System.Drawing.Point((this.Width - 500) / 2, 100)
            };

            // Page header
            var headerText = new System.Windows.Forms.Label
            {
                Text = "Please log in to access this page.",
                ForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Segoe UI", 11F),
                AutoSize = true,
                Margin = new System.Windows.Forms.Padding(0, 0, 0, 30)
            };

            // Login section
            lblTitle = new System.Windows.Forms.Label
            {
                Text = "Login",
                ForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Segoe UI", 24F),
                AutoSize = true,
                Margin = new System.Windows.Forms.Padding(0, 0, 0, 25)
            };

            // Username field
            lblUsername = new System.Windows.Forms.Label
            {
                Text = "Username",
                ForeColor = System.Drawing.Color.White,
                AutoSize = true,
                Margin = new System.Windows.Forms.Padding(0, 0, 0, 8)
            };

            txtUsername = new System.Windows.Forms.TextBox
            {
                Width = 440,
                Height = 40,
                BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle,
                BackColor = System.Drawing.Color.FromArgb(12, 12, 12),
                ForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Segoe UI", 11F),
                Margin = new System.Windows.Forms.Padding(0, 0, 0, 20)
            };

            // Password field
            lblPassword = new System.Windows.Forms.Label
            {
                Text = "Password",
                ForeColor = System.Drawing.Color.White,
                AutoSize = true,
                Margin = new System.Windows.Forms.Padding(0, 0, 0, 8)
            };

            txtPassword = new System.Windows.Forms.TextBox
            {
                Width = 440,
                Height = 40,
                BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle,
                BackColor = System.Drawing.Color.FromArgb(12, 12, 12),
                ForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Segoe UI", 11F),
                UseSystemPasswordChar = true,
                Margin = new System.Windows.Forms.Padding(0, 0, 0, 25)
            };

            // Login button
            btnLogin = new System.Windows.Forms.Button
            {
                Text = "Login",
                Width = 440,
                Height = 45,
                Font = new System.Drawing.Font("Segoe UI", 11F),
                BackColor = System.Drawing.Color.FromArgb(191, 147, 15),
                ForeColor = System.Drawing.Color.Black,
                FlatStyle = System.Windows.Forms.FlatStyle.Flat,
                Cursor = System.Windows.Forms.Cursors.Hand,
                Margin = new System.Windows.Forms.Padding(0, 0, 0, 25)
            };
            btnLogin.FlatAppearance.BorderSize = 0;

            // No account section
            lblNoAccount = new System.Windows.Forms.Label
            {
                Text = "Don't have an account?",
                ForeColor = System.Drawing.Color.White,
                AutoSize = true,
                Margin = new System.Windows.Forms.Padding(0, 0, 0, 10)
            };

            btnCreateAccount = new System.Windows.Forms.Button
            {
                Text = "Create Account",
                Width = 440,
                Height = 45,
                FlatStyle = System.Windows.Forms.FlatStyle.Flat,
                BackColor = System.Drawing.Color.Transparent,
                ForeColor = System.Drawing.Color.FromArgb(0, 120, 215),
                Cursor = System.Windows.Forms.Cursors.Hand,
                Margin = new System.Windows.Forms.Padding(0, 0, 0, 10)
            };

            btnResetPassword = new System.Windows.Forms.Button
            {
                Text = "Reset Password",
                Width = 440,
                Height = 45,
                FlatStyle = System.Windows.Forms.FlatStyle.Flat,
                BackColor = System.Drawing.Color.Transparent,
                ForeColor = System.Drawing.Color.Gray,
                Cursor = System.Windows.Forms.Cursors.Hand,
                Margin = new System.Windows.Forms.Padding(0, 0, 0, 25)
            };

            // Help section
            lblHelpHeader = new System.Windows.Forms.Label
            {
                Text = "Getting Started",
                ForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold),
                AutoSize = true,
                Margin = new System.Windows.Forms.Padding(0, 0, 0, 8)
            };

            lblHelpText = new System.Windows.Forms.Label
            {
                Text = "New to the system? Create your account using the button above.",
                ForeColor = System.Drawing.Color.White,
                AutoSize = true
            };

            // Layout using FlowLayoutPanel for vertical stacking
            var flow = new System.Windows.Forms.FlowLayoutPanel
            {
                FlowDirection = System.Windows.Forms.FlowDirection.TopDown,
                AutoSize = true,
                WrapContents = false,
                Dock = System.Windows.Forms.DockStyle.Fill
            };

            flow.Controls.AddRange(new System.Windows.Forms.Control[] {
                headerText,
                lblTitle,
                lblUsername,
                txtUsername,
                lblPassword,
                txtPassword,
                btnLogin,
                lblNoAccount,
                btnCreateAccount,
                btnResetPassword,
                lblHelpHeader,
                lblHelpText
            });

            mainContainer.Controls.Add(flow);

            // Add all to form
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblHeader,
                btnClose,
                mainContainer
            });

            // Make form draggable
            this.MouseDown += (s, e) => {
                if (e.Button == System.Windows.Forms.MouseButtons.Left)
                {
                    NativeMethods.ReleaseCapture();
                    NativeMethods.SendMessage(this.Handle, 0xA1, 0x2, 0);
                }
            };

            this.AcceptButton = btnLogin;
        }
    }

    // Helper for form dragging
    internal static class NativeMethods
    {
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern int SendMessage(System.IntPtr hWnd, int Msg, int wParam, int lParam);
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern bool ReleaseCapture();
    }
}
