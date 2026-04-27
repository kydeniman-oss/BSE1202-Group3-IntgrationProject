using System;
using System.Drawing;
using System.Windows.Forms;
using ApexBMS.Helpers;
using ApexBMS.Data;

namespace ApexBMS.Forms
{
    public partial class SlotsForm : Form
    {
        private Form _parent;
        private Button _bookNowBtn;
        private Label _selLabel;
        private Button _activeBtn;

        public SlotsForm(Form parent)
        {
            InitializeComponent();
            _parent = parent;
            this.Text = "Apex Hair Salon — Slots";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = AppColors.Background;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormClosed += (s, e) => _parent.Show();
            BuildUI();
        }

        private void BuildUI()
        {
            this.Controls.Clear();
            Panel nav = BuildNav();

            Panel content = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppColors.Background,
                AutoScroll = true
            };

            content.Controls.Add(new Label
            {
                Text = "AVAILABILITY",
                Font = AppFonts.Small,
                ForeColor = AppColors.Gold,
                Location = new Point(40, 20),
                AutoSize = true
            });
            content.Controls.Add(new Label
            {
                Text = "Available Slots — Today",
                Font = new Font("Georgia", 24f, FontStyle.Bold),
                ForeColor = AppColors.TextPrimary,
                Location = new Point(40, 42),
                AutoSize = true
            });

            // Legend
            content.Controls.Add(new Label
            {
                Text = "●  Open",
                Font = AppFonts.Small,
                ForeColor = AppColors.Success,
                Location = new Point(40, 86),
                AutoSize = true
            });
            content.Controls.Add(new Label
            {
                Text = "●  Booked",
                Font = AppFonts.Small,
                ForeColor = AppColors.Danger,
                Location = new Point(120, 86),
                AutoSize = true
            });

            string[] times = {
                "9:00 AM","9:30 AM","10:00 AM","10:30 AM","11:00 AM",
                "11:30 AM","2:00 PM","2:30 PM","3:00 PM","3:30 PM"
            };
            string[] bookedDenis = { "9:30 AM", "11:00 AM", "2:30 PM" };
            string[] bookedSam = { "9:00 AM", "9:30 AM", "10:30 AM", "3:30 PM" };
            string[] bookedPaul = { "10:00 AM", "11:00 AM", "3:00 PM" };

            int bx = 40;
            foreach (var barber in DataStore.Barbers)
            {
                string[] booked = barber.Name == "Denis" ? bookedDenis :
                                  barber.Name == "Sam" ? bookedSam : bookedPaul;

                Panel sec = new Panel
                {
                    Location = new Point(bx, 118),
                    Size = new Size(360, 480),
                    BackColor = AppColors.CardBackground
                };

                Panel bHead = new Panel
                {
                    Location = new Point(0, 0),
                    Size = new Size(360, 56),
                    BackColor = Color.FromArgb(28, 24, 12)
                };
                bHead.Controls.Add(new Label
                {
                    Text = barber.Name.Substring(0, 1),
                    Font = new Font("Georgia", 18f, FontStyle.Bold),
                    ForeColor = AppColors.Gold,
                    Location = new Point(14, 10),
                    AutoSize = true
                });
                bHead.Controls.Add(new Label
                {
                    Text = barber.Name,
                    Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                    ForeColor = AppColors.TextPrimary,
                    Location = new Point(46, 8),
                    AutoSize = true
                });
                bHead.Controls.Add(new Label
                {
                    Text = barber.Speciality,
                    Font = AppFonts.Small,
                    ForeColor = AppColors.TextMuted,
                    Location = new Point(46, 32),
                    AutoSize = true
                });
                sec.Controls.Add(bHead);

                int sy = 66; int col = 0;
                foreach (var t in times)
                {
                    bool taken = Array.Exists(booked, b => b == t);
                    Button sb = new Button
                    {
                        Text = t,
                        Location = new Point(10 + col * 175, sy),
                        Size = new Size(165, 42),
                        FlatStyle = FlatStyle.Flat,
                        BackColor = taken ? Color.FromArgb(30, 25, 20) : AppColors.CardBackground,
                        ForeColor = taken ? Color.FromArgb(90, 80, 60) : AppColors.Gold,
                        Font = AppFonts.Body,
                        Cursor = taken ? Cursors.No : Cursors.Hand,
                        Enabled = !taken,
                        Tag = barber.Name + "|" + t
                    };
                    sb.FlatAppearance.BorderColor = taken ?
                        Color.FromArgb(44, 38, 24) : AppColors.BorderColor;
                    sb.FlatAppearance.BorderSize = 1;

                    if (!taken)
                    {
                        sb.Click += (s, e) => {
                            if (_activeBtn != null)
                            {
                                _activeBtn.BackColor = AppColors.CardBackground;
                                _activeBtn.ForeColor = AppColors.Gold;
                            }
                            sb.BackColor = Color.FromArgb(60, 50, 14);
                            sb.ForeColor = AppColors.GoldLight;
                            _activeBtn = sb;
                            string[] p = sb.Tag.ToString().Split('|');
                            _selLabel.Text = "Selected: " + p[0] + " at " + p[1] +
                                             "  —  click Book Now to continue.";
                            _bookNowBtn.Enabled = true;
                            _bookNowBtn.BackColor = AppColors.Gold;
                            _bookNowBtn.ForeColor = Color.FromArgb(26, 26, 26);
                        };
                    }
                    col++;
                    if (col == 2) { col = 0; sy += 50; }
                    sec.Controls.Add(sb);
                }

                sec.Controls.Add(new Label
                {
                    Text = barber.IsAvailable ? "● Available" : "● Busy",
                    Font = AppFonts.Small,
                    ForeColor = barber.IsAvailable ? AppColors.Success : AppColors.Danger,
                    Location = new Point(12, 440),
                    AutoSize = true
                });

                content.Controls.Add(sec);
                bx += 400;
            }

            _selLabel = new Label
            {
                Text = "Select an available slot above to proceed.",
                Font = AppFonts.Body,
                ForeColor = AppColors.TextMuted,
                Location = new Point(40, 620),
                AutoSize = true
            };
            content.Controls.Add(_selLabel);

            this.Controls.AddRange(new Control[] { content, nav });
        }

        private Panel BuildNav()
        {
            var nav = NavHelper.Build(
                this,
                onHome: () => this.Close(),
                onBarbers: () => { this.Hide(); new BarbersForm(this).Show(); },
                onServices: () => { this.Hide(); new ServicesForm(this).Show(); },
                onSlots: null,
                onLogin: () => { this.Hide(); new LoginSignupForm(this).Show(); }
            );
            // Add Book Now button to nav
            _bookNowBtn = new Button
            {
                Text = "Book Now",
                Location = new Point(1080, 14),
                Size = new Size(100, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(80, 65, 20),
                ForeColor = Color.FromArgb(70, 60, 30),
                Font = AppFonts.Button,
                Cursor = Cursors.Hand,
                Enabled = false
            };
            _bookNowBtn.FlatAppearance.BorderSize = 0;
            _bookNowBtn.Click += (s, e) => { this.Hide(); new LoginSignupForm(this).Show(); };
            nav.Controls.Add(_bookNowBtn);
            return nav;
        }
    }
}