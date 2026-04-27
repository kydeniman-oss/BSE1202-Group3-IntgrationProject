using System;
using System.Drawing;
using System.Windows.Forms;
using ApexBMS.Helpers;
using ApexBMS.Data;

namespace ApexBMS.Forms
{
    public partial class ManagerLoginForm : Form
    {
        public ManagerLoginForm()
        {
            InitializeComponent();
            this.Text = "Apex — Manager Login";
            this.Size = new Size(520, 440);
            this.BackColor = AppColors.CardBackground;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            BuildUI();
        }

        private void BuildUI()
        {
            this.Controls.Clear();

            // Header strip
            Panel header = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(520, 70),
                BackColor = Color.FromArgb(28, 24, 12)
            };
            header.Controls.Add(new Label
            {
                Text = "STAFF ACCESS — MANAGER",
                Font = AppFonts.Small,
                ForeColor = AppColors.Gold,
                Location = new Point(24, 12),
                AutoSize = true
            });
            header.Controls.Add(new Label
            {
                Text = "Manager Login",
                Font = new Font("Georgia", 18f, FontStyle.Bold),
                ForeColor = AppColors.TextPrimary,
                Location = new Point(24, 36),
                AutoSize = true
            });
            this.Controls.Add(header);

            // Info box
            Panel infoBox = new Panel
            {
                Location = new Point(24, 88),
                Size = new Size(462, 54),
                BackColor = Color.FromArgb(30, 26, 14)
            };
            infoBox.Controls.Add(new Label
            {
                Text = "Default credentials for demo:\n" +
                       "Username: manager     Password: manager123",
                Font = AppFonts.Small,
                ForeColor = AppColors.Gold,
                Location = new Point(12, 8),
                AutoSize = true
            });
            this.Controls.Add(infoBox);

            // Username
            this.Controls.Add(new Label
            {
                Text = "Username",
                Font = AppFonts.Small,
                ForeColor = AppColors.Gold,
                Location = new Point(24, 158),
                AutoSize = true
            });
            TextBox txtUser = new TextBox
            {
                Location = new Point(24, 180),
                Size = new Size(462, 36),
                BackColor = AppColors.Background,
                ForeColor = AppColors.TextPrimary,
                Font = AppFonts.Body,
                Text = "manager",
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(txtUser);

            // Password
            this.Controls.Add(new Label
            {
                Text = "Password",
                Font = AppFonts.Small,
                ForeColor = AppColors.Gold,
                Location = new Point(24, 228),
                AutoSize = true
            });
            TextBox txtPass = new TextBox
            {
                Location = new Point(24, 250),
                Size = new Size(462, 36),
                BackColor = AppColors.Background,
                ForeColor = AppColors.TextPrimary,
                Font = AppFonts.Body,
                UseSystemPasswordChar = true,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(txtPass);

            // Error label
            Label lErr = new Label
            {
                Text = "",
                Font = AppFonts.Small,
                ForeColor = AppColors.Danger,
                Location = new Point(24, 298),
                AutoSize = true
            };
            this.Controls.Add(lErr);

            // Login button
            Button btnLogin = new Button
            {
                Text = "Login to Manager Dashboard",
                Location = new Point(24, 322),
                Size = new Size(462, 50),
                FlatStyle = FlatStyle.Flat,
                BackColor = AppColors.Gold,
                ForeColor = Color.FromArgb(26, 26, 26),
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += (s, e) => {
                if (string.IsNullOrWhiteSpace(txtPass.Text))
                {
                    lErr.Text = "Please enter your password.";
                    return;
                }
                if (txtPass.Text == DataStore.ManagerPassword)
                {
                    lErr.Text = "";
                    this.Hide();
                    ManagerDashboardForm dash = new ManagerDashboardForm(this);
                    dash.Show();
                }
                else
                {
                    lErr.Text = "Incorrect password. Try: manager123";
                    txtPass.Clear();
                    txtPass.Focus();
                }
            };
            this.Controls.Add(btnLogin);

            // Allow Enter key to trigger login
            this.AcceptButton = btnLogin;
        }
    }
}