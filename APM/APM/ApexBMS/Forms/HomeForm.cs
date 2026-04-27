using System;
using System.Drawing;
using System.Windows.Forms;
using ApexBMS.Helpers;
using ApexBMS.Data;

namespace ApexBMS.Forms
{
    public partial class HomeForm : Form
    {
        public HomeForm()
        {
            InitializeComponent();
            this.Text = "Apex Hair Salon — Home";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = AppColors.Background;
            this.StartPosition = FormStartPosition.CenterScreen;
            BuildUI();
        }

        private void BuildUI()
        {
            this.Controls.Clear();

            // NAV BAR
            Panel nav = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = AppColors.NavBackground
            };
            Label logo = new Label
            {
                Text = "APEX  Hair Salon · Bombo",
                Font = AppFonts.Heading,
                ForeColor = AppColors.Gold,
                Location = new Point(24, 16),
                AutoSize = true
            };
            Button btnBarbers = NavBtn("Barbers", 700);
            Button btnServices = NavBtn("Services", 780);
            Button btnSlots = NavBtn("Slots", 860);

            Button btnLogin = new Button
            {
                Text = "Login / Sign Up",
                Location = new Point(940, 14),
                Size = new Size(130, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = AppColors.NavBackground,
                ForeColor = AppColors.Gold,
                Font = AppFonts.Button,
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderColor = AppColors.Gold;
            btnLogin.FlatAppearance.BorderSize = 1;

            Button btnBook = new Button
            {
                Text = "Book Now",
                Location = new Point(1080, 14),
                Size = new Size(100, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = AppColors.Gold,
                ForeColor = Color.FromArgb(26, 26, 26),
                Font = AppFonts.Button,
                Cursor = Cursors.Hand
            };
            btnBook.FlatAppearance.BorderSize = 0;

            btnBarbers.Click += (s, e) => OpenForm(new BarbersForm(this));
            btnServices.Click += (s, e) => OpenForm(new ServicesForm(this));
            btnSlots.Click += (s, e) => OpenForm(new SlotsForm(this));
            btnLogin.Click += (s, e) => OpenForm(new LoginSignupForm(this));
            btnBook.Click += (s, e) => OpenForm(new LoginSignupForm(this));

            nav.Controls.AddRange(new Control[] {
                logo, btnBarbers, btnServices, btnSlots, btnLogin, btnBook
            });

            // HERO
            Panel hero = new Panel
            {
                Dock = DockStyle.Top,
                Height = 220,
                BackColor = AppColors.Background
            };
            hero.Controls.Add(new Label
            {
                Text = "APEX HAIR SALON — EST. 2020",
                Font = AppFonts.Small,
                ForeColor = AppColors.Gold,
                Location = new Point(40, 24),
                AutoSize = true
            });
            hero.Controls.Add(new Label
            {
                Text = "Look Sharp. Feel Confident.",
                Font = new Font("Georgia", 28f, FontStyle.Bold),
                ForeColor = AppColors.TextPrimary,
                Location = new Point(40, 48),
                AutoSize = true
            });
            hero.Controls.Add(new Label
            {
                Text = "Bombo's premier grooming destination.\nBook your slot in seconds.",
                Font = AppFonts.Body,
                ForeColor = AppColors.TextMuted,
                Location = new Point(40, 108),
                AutoSize = true
            });
            Button heroBook = GoldBtn("Book Appointment", 40, 158, 200, 40);
            heroBook.Click += (s, e) => OpenForm(new LoginSignupForm(this));
            hero.Controls.Add(heroBook);

            // Hours card
            Panel hCard = new Panel
            {
                Location = new Point(900, 20),
                Size = new Size(240, 150),
                BackColor = AppColors.CardBackground
            };
            hCard.Controls.Add(new Label
            {
                Text = "OPENING HOURS",
                Font = AppFonts.Small,
                ForeColor = AppColors.Gold,
                Location = new Point(14, 12),
                AutoSize = true
            });
            string[] hrs = { "Mon – Fri   8am – 7pm", "Saturday    8am – 8pm", "Sunday      Closed" };
            int hy = 36;
            foreach (var h in hrs)
            {
                hCard.Controls.Add(new Label
                {
                    Text = h,
                    Font = AppFonts.Small,
                    ForeColor = AppColors.TextPrimary,
                    Location = new Point(14, hy),
                    AutoSize = true
                });
                hy += 24;
            }
            hero.Controls.Add(hCard);

            // SCROLLABLE CONTENT
            Panel content = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppColors.Background,
                AutoScroll = true
            };

            // Barbers section
            content.Controls.Add(SectionLabel("Meet the Barbers", 40, 20));
            int bx = 40;
            foreach (var barber in DataStore.Barbers)
            {
                content.Controls.Add(BarberCard(barber, bx, 60));
                bx += 230;
            }

            // Services section
            content.Controls.Add(SectionLabel("Our Services", 40, 220));
            int sx = 40;
            foreach (var svc in DataStore.Services)
            {
                content.Controls.Add(ServiceCard(svc, sx, 260));
                sx += 270;
            }

            // Staff hidden access - triple click bottom left dot
            Button dot = new Button
            {
                Text = "·",
                Location = new Point(4, 4),
                Size = new Size(16, 16),
                FlatStyle = FlatStyle.Flat,
                BackColor = AppColors.Background,
                ForeColor = AppColors.Background
            };
            dot.FlatAppearance.BorderSize = 0;
            int clicks = 0;
            dot.Click += (s, e) => {
                clicks++;
                if (clicks >= 3)
                {
                    clicks = 0;
                    ShowStaffMenu();
                }
            };
            content.Controls.Add(dot);

            // Add in right order — content first (Fill), then hero (Top), then nav (Top)
            // FOOTER — visible staff access
            Panel footer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 44,
                BackColor = AppColors.NavBackground
            };
            Label footerText = new Label
            {
                Text = "© 2026 Apex Hair Salon · Bombo",
                Font = AppFonts.Small,
                ForeColor = Color.FromArgb(80, 70, 50),
                Location = new Point(40, 14),
                AutoSize = true
            };
            Button btnStaffPortal = new Button
            {
                Text = "Staff Portal",
                Location = new Point(1080, 8),
                Size = new Size(110, 28),
                FlatStyle = FlatStyle.Flat,
                BackColor = AppColors.NavBackground,
                ForeColor = Color.FromArgb(80, 70, 50),
                Font = AppFonts.Small,
                Cursor = Cursors.Hand
            };
            btnStaffPortal.FlatAppearance.BorderColor = Color.FromArgb(60, 50, 30);
            btnStaffPortal.FlatAppearance.BorderSize = 1;
            btnStaffPortal.Click += (s, e) => ShowStaffMenu();
            footer.Controls.AddRange(new Control[] { footerText, btnStaffPortal });
            this.Controls.Add(footer);
            this.Controls.AddRange(new Control[] { content, hero, nav });
        }

        private Panel BarberCard(Models.Barber b, int x, int y)
        {
            Panel p = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(210, 140),
                BackColor = AppColors.CardBackground
            };
            p.Controls.Add(new Label
            {
                Text = b.Name,
                Font = AppFonts.SubHead,
                ForeColor = AppColors.TextPrimary,
                Location = new Point(12, 12),
                AutoSize = true
            });
            p.Controls.Add(new Label
            {
                Text = b.Speciality,
                Font = AppFonts.Small,
                ForeColor = AppColors.TextMuted,
                Location = new Point(12, 38),
                AutoSize = true
            });
            p.Controls.Add(new Label
            {
                Text = b.IsAvailable ? "● Available" : "● Busy",
                Font = AppFonts.Small,
                ForeColor = b.IsAvailable ? AppColors.Success : AppColors.Danger,
                Location = new Point(12, 62),
                AutoSize = true
            });
            Button btn = GoldBtn("Book " + b.Name, 12, 92, 186, 34);
            btn.Click += (s, e) => OpenForm(new LoginSignupForm(this));
            p.Controls.Add(btn);
            return p;
        }

        private Panel ServiceCard(Models.Service svc, int x, int y)
        {
            Panel p = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(250, 110),
                BackColor = AppColors.CardBackground
            };
            p.Controls.Add(new Label
            {
                Text = svc.Name,
                Font = AppFonts.SubHead,
                ForeColor = AppColors.TextPrimary,
                Location = new Point(12, 12),
                AutoSize = true
            });
            p.Controls.Add(new Label
            {
                Text = svc.Duration + " min",
                Font = AppFonts.Small,
                ForeColor = AppColors.TextMuted,
                Location = new Point(12, 38),
                AutoSize = true
            });
            p.Controls.Add(new Label
            {
                Text = "UGX " + svc.Price.ToString("N0"),
                Font = new Font("Georgia", 14f, FontStyle.Bold),
                ForeColor = AppColors.Gold,
                Location = new Point(140, 10),
                AutoSize = true
            });
            Button btn = GoldBtn("Book", 12, 68, 226, 30);
            btn.Click += (s, e) => OpenForm(new LoginSignupForm(this));
            p.Controls.Add(btn);
            return p;
        }

        private Label SectionLabel(string text, int x, int y) =>
            new Label
            {
                Text = text,
                Font = new Font("Georgia", 16f, FontStyle.Bold),
                ForeColor = AppColors.TextPrimary,
                Location = new Point(x, y),
                AutoSize = true
            };

        private Button NavBtn(string text, int x)
        {
            var b = new Button
            {
                Text = text,
                Location = new Point(x, 18),
                Size = new Size(70, 24),
                FlatStyle = FlatStyle.Flat,
                BackColor = AppColors.NavBackground,
                ForeColor = AppColors.TextMuted,
                Font = AppFonts.NavLink,
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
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

        private void OpenForm(Form f)
        {
            this.Hide();
            f.Show();
        }

        private void ShowStaffMenu()
        {
            Form menu = new Form
            {
                Text = "Apex — Staff Portal",
                Size = new Size(400, 340),
                BackColor = AppColors.CardBackground,
                StartPosition = FormStartPosition.CenterScreen,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            menu.Controls.Add(new Label
            {
                Text = "STAFF PORTAL",
                Font = AppFonts.Small,
                ForeColor = AppColors.Gold,
                Location = new Point(30, 20),
                AutoSize = true
            });
            menu.Controls.Add(new Label
            {
                Text = "Select your role to continue:",
                Font = AppFonts.Body,
                ForeColor = AppColors.TextMuted,
                Location = new Point(30, 44),
                AutoSize = true
            });

            Button btnManager = new Button
            {
                Text = "Manager Login",
                Location = new Point(30, 90),
                Size = new Size(330, 52),
                FlatStyle = FlatStyle.Flat,
                BackColor = AppColors.Gold,
                ForeColor = Color.FromArgb(26, 26, 26),
                Font = AppFonts.Button,
                Cursor = Cursors.Hand
            };
            btnManager.FlatAppearance.BorderSize = 0;
            btnManager.Click += (s, e) => {
                menu.Close();
                ManagerLoginForm mf = new ManagerLoginForm();
                mf.Show();
            };

            Button btnOwner = new Button
            {
                Text = "Owner Login",
                Location = new Point(30, 158),
                Size = new Size(330, 52),
                FlatStyle = FlatStyle.Flat,
                BackColor = AppColors.CardBackground,
                ForeColor = AppColors.TextPrimary,
                Font = AppFonts.Button,
                Cursor = Cursors.Hand
            };
            btnOwner.FlatAppearance.BorderColor = AppColors.Gold;
            btnOwner.FlatAppearance.BorderSize = 1;
            btnOwner.Click += (s, e) => {
                menu.Close();
                OwnerLoginForm of = new OwnerLoginForm();
                of.Show();
            };

            Button btnWalkIn = new Button
            {
                Text = "Walk-in Terminal",
                Location = new Point(30, 226),
                Size = new Size(330, 52),
                FlatStyle = FlatStyle.Flat,
                BackColor = AppColors.CardBackground,
                ForeColor = AppColors.TextMuted,
                Font = AppFonts.Button,
                Cursor = Cursors.Hand
            };
            btnWalkIn.FlatAppearance.BorderColor = Color.FromArgb(80, 70, 50);
            btnWalkIn.FlatAppearance.BorderSize = 1;
            btnWalkIn.Click += (s, e) => {
                menu.Close();
                WalkInConsentForm wf = new WalkInConsentForm();
                wf.Show();
            };

            menu.Controls.AddRange(new Control[] { btnManager, btnOwner, btnWalkIn });
            menu.Show(); // <-- CHANGED from ShowDialog() to Show()
        }
    }
}