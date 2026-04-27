using System;
using System.Drawing;
using System.Windows.Forms;
using ApexBMS.Helpers;

namespace ApexBMS.Forms
{
    public partial class ConsentForm : Form
    {
        private Form _parent;
        private CheckBox[] _checks;
        private Button _btnAccept;

        public ConsentForm(Form parent)
        {
            InitializeComponent();
            _parent = parent;
            this.Text = "Apex — Data Consent";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = AppColors.Background;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormClosed += (s, e) => _parent.Show();
            BuildUI();
        }

        private void BuildUI()
        {
            this.Controls.Clear();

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

            Panel card = new Panel
            {
                Size = new Size(560, 500),
                BackColor = AppColors.CardBackground
            };
            card.Location = new Point(
                (this.ClientSize.Width - card.Width) / 2,
                (this.ClientSize.Height - card.Height) / 2 + 30
            );
            this.Resize += (s, e) => card.Location = new Point(
                (this.ClientSize.Width - card.Width) / 2,
                (this.ClientSize.Height - card.Height) / 2 + 30
            );

            Panel cardHead = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(560, 70),
                BackColor = Color.FromArgb(30, 26, 14)
            };
            cardHead.Controls.Add(new Label
            {
                Text = "BEFORE YOU CONTINUE",
                Font = AppFonts.Small,
                ForeColor = AppColors.Gold,
                Location = new Point(24, 12),
                AutoSize = true
            });
            cardHead.Controls.Add(new Label
            {
                Text = "Data Consent Notice",
                Font = new Font("Georgia", 16f, FontStyle.Bold),
                ForeColor = AppColors.TextPrimary,
                Location = new Point(24, 34),
                AutoSize = true
            });

            Label intro = new Label
            {
                Text = "Apex Hair Salon collects personal data as required by\n" +
                       "Uganda's Data Protection & Privacy Act 2019.\n" +
                       "Please tick ALL boxes below to acknowledge and continue.",
                Font = AppFonts.Body,
                ForeColor = AppColors.TextMuted,
                Location = new Point(24, 88),
                Size = new Size(512, 70)
            };

            string[] items = {
                "My full name will be stored to identify my booking.",
                "My email will be used only for confirmation and reminder.",
                "My service and appointment details are not shared with\nthird parties.",
                "I may request deletion of my record at any time (DPPA 2019)."
            };
            _checks = new CheckBox[items.Length];
            int cy = 170;
            for (int i = 0; i < items.Length; i++)
            {
                int idx = i;
                _checks[i] = new CheckBox
                {
                    Text = items[i],
                    Location = new Point(24, cy),
                    Size = new Size(512, 44),
                    Font = AppFonts.Body,
                    ForeColor = AppColors.TextMuted,
                    BackColor = Color.Transparent
                };
                _checks[i].CheckedChanged += (s, e) => UpdateAccept();
                cy += 52;
            }

            _btnAccept = new Button
            {
                Text = "I Accept — Continue to Booking",
                Location = new Point(24, 390),
                Size = new Size(512, 46),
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
                new BookingForm(this).Show();
            };

            Button btnDecline = new Button
            {
                Text = "Decline & Return to Home",
                Location = new Point(24, 446),
                Size = new Size(512, 38),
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
                    "You have declined. You will be returned to the home page.\n" +
                    "You are still welcome to visit us as a walk-in client.",
                    "Consent Declined", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
                foreach (Form f in Application.OpenForms)
                    if (f is HomeForm) { f.Show(); break; }
            };

            card.Controls.Add(cardHead);
            card.Controls.Add(intro);
            foreach (var c in _checks) card.Controls.Add(c);
            card.Controls.Add(_btnAccept);
            card.Controls.Add(btnDecline);

            this.Controls.AddRange(new Control[] { card, nav });
        }

        private void UpdateAccept()
        {
            bool all = true;
            foreach (var c in _checks) if (!c.Checked) { all = false; break; }
            _btnAccept.Enabled = all;
            _btnAccept.BackColor = all ? AppColors.Gold : Color.FromArgb(80, 65, 20);
        }
    }
}