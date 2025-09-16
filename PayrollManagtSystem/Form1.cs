using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace PayrollManagtSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

            // Make password masked
            txtPassword.UseSystemPasswordChar = true;

            // Attach events
            btnLogin.Click += BtnLogin_Click;
            txtUsername.Enter += TxtUsername_Enter;
            txtUsername.Leave += TxtUsername_Leave;
            txtPassword.Enter += TxtPassword_Enter;
            txtPassword.Leave += TxtPassword_Leave;

            // Enable double buffering for smoother rendering
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                         ControlStyles.UserPaint |
                         ControlStyles.DoubleBuffer, true);

            // Add hover effects for buttons
            ConfigureButtonHoverEffects();
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            if (ValidateCredentials(username, password))
            {
                var dashboard = new DashboardForm { Owner = this };
                dashboard.Show();
                Hide();
            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureButtonHoverEffects()
        {
            // Login button hover (darken)
            btnLogin.MouseEnter += (s, e) => {
                btnLogin.BackColor = System.Drawing.Color.FromArgb(171, 127, 0);
            };
            btnLogin.MouseLeave += (s, e) => {
                btnLogin.BackColor = System.Drawing.Color.FromArgb(191, 147, 15);
            };

            // Create account button hover
            btnCreateAccount.MouseEnter += (s, e) => {
                btnCreateAccount.ForeColor = System.Drawing.Color.FromArgb(0, 140, 255);
            };
            btnCreateAccount.MouseLeave += (s, e) => {
                btnCreateAccount.ForeColor = System.Drawing.Color.FromArgb(0, 120, 215);
            };

            // Reset password button hover
            btnResetPassword.MouseEnter += (s, e) => {
                btnResetPassword.ForeColor = System.Drawing.Color.White;
            };
            btnResetPassword.MouseLeave += (s, e) => {
                btnResetPassword.ForeColor = System.Drawing.Color.Gray;
            };

            // Close button hover
            btnClose.MouseEnter += (s, e) => {
                btnClose.ForeColor = System.Drawing.Color.FromArgb(255, 128, 128);
            };
            btnClose.MouseLeave += (s, e) => {
                btnClose.ForeColor = System.Drawing.Color.White;
            };
        }

        // Placeholder focus handlers to simulate placeholder behavior
        private void TxtUsername_Enter(object? sender, EventArgs e)
        {
            if (txtUsername.Text == "bangs")
            {
                txtUsername.Text = "";
                txtUsername.ForeColor = Color.White;
            }
        }

        private void TxtUsername_Leave(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                txtUsername.Text = "bangs";
                txtUsername.ForeColor = Color.LightGray;
            }
        }

        private void TxtPassword_Enter(object? sender, EventArgs e)
        {
            if (txtPassword.Text == "bangs")
            {
                txtPassword.Text = "";
                txtPassword.UseSystemPasswordChar = true;
                txtPassword.ForeColor = Color.White;
            }
        }

        private void TxtPassword_Leave(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                txtPassword.UseSystemPasswordChar = false;
                txtPassword.Text = "bangs";
                txtPassword.ForeColor = Color.LightGray;
            }
        }

        private static bool ValidateCredentials(string username, string password)
        {
            string connectionString = DatabaseInitializer.GetConnectionString();
            string passwordHash = DatabaseInitializer.HashPassword(password);

            try
            {
                using var conn = new SqliteConnection(connectionString);
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT COUNT(1) FROM users WHERE username = $u AND password_hash = $p";
                cmd.Parameters.AddWithValue("$u", username);
                cmd.Parameters.AddWithValue("$p", passwordHash);
                var result = cmd.ExecuteScalar();
                return Convert.ToInt32(result) == 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Login error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            // Add subtle gold border line under the header
            using (var pen = new Pen(Color.FromArgb(191, 147, 15)))
            {
                e.Graphics.DrawLine(pen, 0, 60, this.Width, 60);
            }
        }
    }
}
