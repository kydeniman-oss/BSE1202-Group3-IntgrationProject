using System;
using System.Drawing;
using System.Windows.Forms;
using ApexBMS.Helpers;
using ApexBMS.Data;
using ApexBMS.Models;

namespace ApexBMS.Forms
{
    public partial class LoginSignupForm : Form
    {
        private Form _parent;
        private Panel _panelLogin, _panelSignup;
        private Button _tabLogin, _tabSignup;

        public LoginSignupForm(Form parent)
        {
            InitializeComponent();
            _parent = parent;
            this.Text = "Apex — Login / Sign Up";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = AppColors.Background;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormClosed += (s, e) => _parent.Show();
            BuildUI();
        }

        private void BuildUI()
        {
            this.Controls.Clear();

            // NAV
            Panel nav = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = AppColors.NavBackground
            };
            nav.Controls.Add(new Label
            {
                Text = "APEX  Hair Salon · Bombo",
                Font = AppFonts.Heading,
                ForeColor = AppColors.Gold,
                Location = new Point(24, 16),
                AutoSize = true
            });
            Button btnBack = new Button
            {
                Text = "← Back to Home",
                Location = new Point(1050, 14),
                Size = new Size(140, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = AppColors.NavBackground,
                ForeColor = AppColors.TextMuted,
                Font = AppFonts.Button,
                Cursor = Cursors.Hand
            };
            btnBack.FlatAppearance.BorderColor = Color.FromArgb(80, 70, 50);
            btnBack.FlatAppearance.BorderSize = 1;
            btnBack.Click += (s, e) => this.Close();
            nav.Controls.Add(btnBack);

            // CENTER CARD
            Panel card = new Panel
            {
                Size = new Size(480, 560),
                BackColor = AppColors.CardBackground
            };
            card.Location = new Point(
                (this.ClientSize.Width - card.Width) / 2,
                (this.ClientSize.Height - card.Height) / 2
            );
            this.Resize += (s, e) => card.Location = new Point(
                (this.ClientSize.Width - card.Width) / 2,
                (this.ClientSize.Height - card.Height) / 2 + 30
            );

            // TABS
            _tabLogin = new Button
            {
                Text = "Login",
                Location = new Point(0, 0),
                Size = new Size(240, 46),
                FlatStyle = FlatStyle.Flat,
                BackColor = AppColors.Gold,
                ForeColor = Color.FromArgb(26, 26, 26),
                Font = AppFonts.Button,
                Cursor = Cursors.Hand
            };
            _tabLogin.FlatAppearance.BorderSize = 0;

            _tabSignup = new Button
            {
                Text = "Sign Up",
                Location = new Point(240, 0),
                Size = new Size(240, 46),
                FlatStyle = FlatStyle.Flat,
                BackColor = AppColors.CardBackground,
                ForeColor = AppColors.TextMuted,
                Font = AppFonts.Button,
                Cursor = Cursors.Hand
            };
            _tabSignup.FlatAppearance.BorderSize = 0;

            _tabLogin.Click += (s, e) => ShowTab(true);
            _tabSignup.Click += (s, e) => ShowTab(false);

            // LOGIN PANEL
            _panelLogin = new Panel
            {
                Location = new Point(0, 46),
                Size = new Size(480, 514),
                BackColor = AppColors.CardBackground
            };
            _panelLogin.Controls.Add(FormTitle("Welcome Back", 30, 24));
            _panelLogin.Controls.Add(FormSub("Login to book your appointment", 30, 60));

            TextBox txtEmail = FormInput(30, 104, "Email address", false);
            TextBox txtPass = FormInput(30, 164, "Password", true);
            _panelLogin.Controls.AddRange(new Control[] { txtEmail, txtPass });

            Button btnLogin = GoldBtn("Login & Continue", 30, 230, 420, 44);
            btnLogin.Click += (s, e) => {
                foreach (var u in DataStore.Users)
                {
                    if (u.Email == txtEmail.Text && u.Password == txtPass.Text)
                    {
                        DataStore.LoggedInUser = u;
                        this.Hide();
                        new ConsentForm(this).Show();
                        return;
                    }
                }
                MessageBox.Show("Invalid email or password.", "Login Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            };
            _panelLogin.Controls.Add(btnLogin);
            _panelLogin.Controls.Add(new Label
            {
                Text = "No account? Click Sign Up above.",
                Font = AppFonts.Small,
                ForeColor = AppColors.TextMuted,
                Location = new Point(130, 290),
                AutoSize = true
            });

            // SIGNUP PANEL
            _panelSignup = new Panel
            {
                Location = new Point(0, 46),
                Size = new Size(480, 514),
                BackColor = AppColors.CardBackground,
                Visible = false
            };
            _panelSignup.Controls.Add(FormTitle("Create Account", 30, 24));
            _panelSignup.Controls.Add(FormSub("Sign up to book at Apex", 30, 60));

            TextBox txtName = FormInput(30, 104, "Full name", false);
            TextBox txtEmailSU = FormInput(30, 164, "Email address", false);
            TextBox txtPassSU = FormInput(30, 224, "Password", true);
            TextBox txtConf = FormInput(30, 284, "Confirm password", true);

            CheckBox chkConsent = new CheckBox
            {
                Text = "I agree my data is stored for booking use only (DPPA 2019)",
                Location = new Point(30, 344),
                Size = new Size(420, 40),
                Font = AppFonts.Small,
                ForeColor = AppColors.TextMuted,
                BackColor = Color.Transparent
            };
            chkConsent.FlatStyle = FlatStyle.Flat;

            _panelSignup.Controls.AddRange(new Control[] {
                txtName, txtEmailSU, txtPassSU, txtConf, chkConsent
            });

            Button btnSignup = GoldBtn("Create Account", 30, 394, 420, 44);
            btnSignup.Click += (s, e) => {
                if (string.IsNullOrWhiteSpace(txtName.Text) ||
                    string.IsNullOrWhiteSpace(txtEmailSU.Text) ||
                    string.IsNullOrWhiteSpace(txtPassSU.Text))
                {
                    MessageBox.Show("Please fill in all fields.", "Missing Fields",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (txtPassSU.Text != txtConf.Text)
                {
                    MessageBox.Show("Passwords do not match.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!chkConsent.Checked)
                {
                    MessageBox.Show("Please accept the data consent to continue.", "Consent Required",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var user = new User
                {
                    Id = DataStore.Users.Count + 1,
                    FullName = txtName.Text,
                    Email = txtEmailSU.Text,
                    Password = txtPassSU.Text
                };
                DataStore.Users.Add(user);
                DataStore.LoggedInUser = user;
                this.Hide();
                new ConsentForm(this).Show();
            };
            _panelSignup.Controls.Add(btnSignup);

            card.Controls.AddRange(new Control[] {
                _tabLogin, _tabSignup, _panelLogin, _panelSignup
            });

            this.Controls.AddRange(new Control[] { card, nav });
        }

        private void ShowTab(bool isLogin)
        {
            _panelLogin.Visible = isLogin;
            _panelSignup.Visible = !isLogin;
            _tabLogin.BackColor = isLogin ? AppColors.Gold : AppColors.CardBackground;
            _tabLogin.ForeColor = isLogin ? Color.FromArgb(26, 26, 26) : AppColors.TextMuted;
            _tabSignup.BackColor = isLogin ? AppColors.CardBackground : AppColors.Gold;
            _tabSignup.ForeColor = isLogin ? AppColors.TextMuted : Color.FromArgb(26, 26, 26);
        }

        private Label FormTitle(string t, int x, int y) =>
            new Label
            {
                Text = t,
                Font = AppFonts.Heading,
                ForeColor = AppColors.TextPrimary,
                Location = new Point(x, y),
                AutoSize = true
            };

        private Label FormSub(string t, int x, int y) =>
            new Label
            {
                Text = t,
                Font = AppFonts.Small,
                ForeColor = AppColors.TextMuted,
                Location = new Point(x, y),
                AutoSize = true
            };

        private TextBox FormInput(int x, int y, string hint, bool isPass)
        {
            var tb = new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(420, 36),
                BackColor = AppColors.Background,
                ForeColor = AppColors.TextMuted,
                Font = AppFonts.Body,
                BorderStyle = BorderStyle.FixedSingle,
                Text = hint,
                UseSystemPasswordChar = false
            };
            tb.GotFocus += (s, e) => {
                if (tb.Text == hint)
                {
                    tb.Text = "";
                    tb.ForeColor = AppColors.TextPrimary;
                    if (isPass) tb.UseSystemPasswordChar = true;
                }
            };
            tb.LostFocus += (s, e) => {
                if (tb.Text == "")
                {
                    tb.Text = hint;
                    tb.ForeColor = AppColors.TextMuted;
                    if (isPass) tb.UseSystemPasswordChar = false;
                }
            };
            return tb;
        }

        private Button GoldBtn(string text, int x, int y, int w, int h)
        {
            var b = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(w, h),
                FlatStyle = FlatStyle.Flat,
                BackColor = AppColors.Gold,
                ForeColor = Color.FromArgb(26, 26, 26),
                Font = AppFonts.Button,
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }
    }
}