using System;
using System.Drawing;
using System.Windows.Forms;
using ApexBMS.Helpers;

namespace ApexBMS.Forms
{
    public partial class WalkInConsentForm : Form
    {
        private CheckBox[] _checks;
        private Button _btnAccept;

        public WalkInConsentForm()
        {
            InitializeComponent();
            this.Text = "Apex — Walk-in Consent";
            this.Size = new Size(620, 520);
            this.BackColor = AppColors.CardBackground;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            BuildUI();
        }

        private void BuildUI()
        {
            this.Controls.Clear();
            this.Controls.Add(new Label
            {
                Text = "WALK-IN REGISTRATION — STEP 1 OF 2",
                Font = AppFonts.Small,
                ForeColor = AppColors.Gold,
                Location = new Point(30, 22),
                AutoSize = true
            });
            this.Controls.Add(new Label
            {
                Text = "Client Consent Notice",
                Font = new Font("Georgia", 18f, FontStyle.Bold),
                ForeColor = AppColors.TextPrimary,
                Location = new Point(30, 48),
                AutoSize = true
            });

            Panel noteBox = new Panel
            {
                Location = new Point(30, 86),
                Size = new Size(550, 70),
                BackColor = Color.FromArgb(30, 26, 14)
            };
            noteBox.Controls.Add(new Label
            {
                Text = "Manager: Read this aloud to the client —\n" +
                       "\"We will record your name and service for today's visit only.\n" +
                       " This data is not shared and may be deleted on request.\"",
                Font = AppFonts.Small,
                ForeColor = AppColors.Gold,
                Location = new Point(12, 8),
                AutoSize = true
            });
            this.Controls.Add(noteBox);

            string[] items = {
                "Client's name will be recorded for today's visit only.",
                "Service selected will be stored alongside their name.",
                "Data is not shared with any third party and may be deleted on request."
            };
            _checks = new CheckBox[items.Length];
            int cy = 174;
            for (int i = 0; i < items.Length; i++)
            {
                _checks[i] = new CheckBox
                {
                    Text = items[i],
                    Location = new Point(30, cy),
                    Size = new Size(550, 34),
                    Font = AppFonts.Body,
                    ForeColor = AppColors.TextMuted,
                    BackColor = Color.Transparent
                };
                _checks[i].CheckedChanged += (s, e) => UpdateBtn();
                cy += 42;
                this.Controls.Add(_checks[i]);
            }

            _btnAccept = new Button
            {
                Text = "Client Accepts — Proceed to Registration",
                Location = new Point(30, 312),
                Size = new Size(550, 48),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(80, 65, 20),
                ForeColor = Color.FromArgb(26, 26, 26),
                Font = AppFonts.Button,
                Cursor = Cursors.Hand,
                Enabled = false
            };
            _btnAccept.FlatAppearance.BorderSize = 0;
            _btnAccept.Click += (s, e) => {
                this.Hide();
                var reg = new WalkInRegistrationForm(this);
                reg.FormClosed += (a, b) => this.Close();
                reg.Show();
            };

            Button btnDecline = new Button
            {
                Text = "Client Declines — Cancel",
                Location = new Point(30, 372),
                Size = new Size(550, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = AppColors.CardBackground,
                ForeColor = AppColors.Danger,
                Font = AppFonts.Button,
                Cursor = Cursors.Hand
            };
            btnDecline.FlatAppearance.BorderColor = AppColors.Danger;
            btnDecline.FlatAppearance.BorderSize = 1;
            btnDecline.Click += (s, e) => {
                MessageBox.Show(
                    "Client has declined. No data will be recorded.\n" +
                    "The client may still be served — note manually if needed.",
                    "Consent Declined", MessageBoxButtons.OK, MessageBoxIcon.Information);
                foreach (var c in _checks) c.Checked = false;
            };

            this.Controls.AddRange(new Control[] { _btnAccept, btnDecline });
        }

        private void UpdateBtn()
        {
            bool all = true;
            foreach (var c in _checks) if (!c.Checked) { all = false; break; }
            _btnAccept.Enabled = all;
            _btnAccept.BackColor = all ? AppColors.Gold : Color.FromArgb(80, 65, 20);
        }
    }
}