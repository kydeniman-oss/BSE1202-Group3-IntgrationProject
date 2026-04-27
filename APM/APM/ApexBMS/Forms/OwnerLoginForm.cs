using System;
using System.Drawing;
using System.Windows.Forms;
using ApexBMS.Helpers;
using ApexBMS.Data;

namespace ApexBMS.Forms
{
    public partial class OwnerLoginForm : Form
    {
        public OwnerLoginForm()
        {
            InitializeComponent();
            this.Text = "Apex — Owner Login";
            this.Size = new Size(520, 400);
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
                Text = "OWNER ACCESS",
                Font = AppFonts.Small,
                ForeColor = AppColors.Gold,
                Location = new Point(24, 12),
                AutoSize = true
            });
            header.Controls.Add(new Label
            {
                Text = "Owner Login",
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
                Size = new Size(462, 44),
                BackColor = Color.FromArgb(30, 26, 14)
            };
            infoBox.Controls.Add(new Label
            {
                Text = "Default credentials for demo:  Password: owner123",
                Font = AppFonts.Small,
                ForeColor = AppColors.Gold,
                Location = new Point(12, 12),
                AutoSize = true
            });
            this.Controls.Add(infoBox);

            // Password
            this.Controls.Add(new Label
            {
                Text = "Owner Password",
                Font = AppFonts.Small,
                ForeColor = AppColors.Gold,
                Location = new Point(24, 148),
                AutoSize = true
            });
            TextBox txtPass = new TextBox
            {
                Location = new Point(24, 170),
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
                Location = new Point(24, 218),
                AutoSize = true
            };
            this.Controls.Add(lErr);

            // Login button
            Button btnLogin = new Button
            {
                Text = "Login to Owner Dashboard",
                Location = new Point(24, 244),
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
                if (txtPass.Text == DataStore.OwnerPassword)
                {
                    lErr.Text = "";
                    this.Hide();
                    OwnerDashboardForm dash = new OwnerDashboardForm(this);
                    dash.Show();
                }
                else
                {
                    lErr.Text = "Incorrect password. Try: owner123";
                    txtPass.Clear();
                    txtPass.Focus();
                }
            };
            this.Controls.Add(btnLogin);
            this.AcceptButton = btnLogin;
        }
    }
}