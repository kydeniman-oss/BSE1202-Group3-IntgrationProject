using System;
using System.Drawing;
using System.Windows.Forms;
using ApexBMS.Helpers;
using ApexBMS.Data;

namespace ApexBMS.Forms
{
    public partial class ServicesForm : Form
    {
        private Form _parent;

        public ServicesForm(Form parent)
        {
            InitializeComponent();
            _parent = parent;
            this.Text = "Apex Hair Salon — Services";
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
                Text = "WHAT WE OFFER",
                Font = AppFonts.Small,
                ForeColor = AppColors.Gold,
                Location = new Point(40, 20),
                AutoSize = true
            });
            content.Controls.Add(new Label
            {
                Text = "Our Services",
                Font = new Font("Georgia", 24f, FontStyle.Bold),
                ForeColor = AppColors.TextPrimary,
                Location = new Point(40, 42),
                AutoSize = true
            });
            content.Controls.Add(new Label
            {
                Text = "All prices are fixed and paid at the salon. Available for walk-in and pre-booked clients.",
                Font = AppFonts.Body,
                ForeColor = AppColors.TextMuted,
                Location = new Point(40, 82),
                AutoSize = true
            });

            string[] descs = {
                "A clean, precise cut tailored to your style. Includes wash and finish.",
                "Shape and clean up your beard for a sharp, well-groomed look.",
                "Traditional hot towel straight razor shave for a smooth finish.",
                "The full package — haircut and beard trim combined at a great price."
            };

            int x = 40; int di = 0;
            foreach (var svc in DataStore.Services)
            {
                bool popular = svc.Id == 1;
                Panel card = new Panel
                {
                    Location = new Point(x, 130),
                    Size = new Size(310, 360),
                    BackColor = AppColors.CardBackground
                };
                int startY = 14;
                if (popular)
                {
                    Panel tag = new Panel
                    {
                        Location = new Point(0, 0),
                        Size = new Size(310, 28),
                        BackColor = AppColors.Gold
                    };
                    tag.Controls.Add(new Label
                    {
                        Text = "MOST POPULAR",
                        Font = AppFonts.Small,
                        ForeColor = Color.FromArgb(26, 26, 26),
                        Location = new Point(90, 4),
                        AutoSize = true
                    });
                    card.Controls.Add(tag);
                    startY = 40;
                }
                card.Controls.Add(new Label
                {
                    Text = svc.Name,
                    Font = new Font("Georgia", 17f, FontStyle.Bold),
                    ForeColor = AppColors.TextPrimary,
                    Location = new Point(16, startY),
                    AutoSize = true
                });
                card.Controls.Add(new Label
                {
                    Text = "UGX " + svc.Price.ToString("N0"),
                    Font = new Font("Georgia", 18f, FontStyle.Bold),
                    ForeColor = AppColors.Gold,
                    Location = new Point(16, startY + 36),
                    AutoSize = true
                });
                card.Controls.Add(new Label
                {
                    Text = svc.Duration + " minutes",
                    Font = AppFonts.Small,
                    ForeColor = AppColors.TextMuted,
                    Location = new Point(16, startY + 74),
                    AutoSize = true
                });
                Panel div = new Panel
                {
                    Location = new Point(16, startY + 98),
                    Size = new Size(278, 1),
                    BackColor = AppColors.BorderColor
                };
                card.Controls.Add(div);
                card.Controls.Add(new Label
                {
                    Text = descs[di],
                    Font = AppFonts.Small,
                    ForeColor = AppColors.TextMuted,
                    Location = new Point(16, startY + 108),
                    Size = new Size(278, 60)
                });
                card.Controls.Add(new Label
                {
                    Text = "Denis · Sam · Paul",
                    Font = AppFonts.Small,
                    ForeColor = Color.FromArgb(110, 100, 80),
                    Location = new Point(16, startY + 176),
                    AutoSize = true
                });

                Button btn = new Button
                {
                    Text = "Book This Service",
                    Location = new Point(16, 300),
                    Size = new Size(278, 44),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = AppColors.Gold,
                    ForeColor = Color.FromArgb(26, 26, 26),
                    Font = AppFonts.Button,
                    Cursor = Cursors.Hand
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.Click += (s, e) => { this.Hide(); new LoginSignupForm(this).Show(); };
                card.Controls.Add(btn);

                content.Controls.Add(card);
                x += 350; di++;
            }

            this.Controls.AddRange(new Control[] { content, nav });
        }

        private Panel BuildNav() => NavHelper.Build(
            this,
            onHome: () => this.Close(),
            onBarbers: () => { this.Hide(); new BarbersForm(this).Show(); },
            onServices: null,
            onSlots: () => { this.Hide(); new SlotsForm(this).Show(); },
            onLogin: () => { this.Hide(); new LoginSignupForm(this).Show(); }
        );
    }
}