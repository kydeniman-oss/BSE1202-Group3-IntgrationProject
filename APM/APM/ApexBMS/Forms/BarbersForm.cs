using System;
using System.Drawing;
using System.Windows.Forms;
using ApexBMS.Helpers;
using ApexBMS.Data;

namespace ApexBMS.Forms
{
    public partial class BarbersForm : Form
    {
        private Form _parent;

        public BarbersForm(Form parent)
        {
            InitializeComponent();
            _parent = parent;
            this.Text = "Apex Hair Salon — Barbers";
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
                Text = "OUR TEAM",
                Font = AppFonts.Small,
                ForeColor = AppColors.Gold,
                Location = new Point(40, 20),
                AutoSize = true
            });
            content.Controls.Add(new Label
            {
                Text = "Meet the Barbers",
                Font = new Font("Georgia", 24f, FontStyle.Bold),
                ForeColor = AppColors.TextPrimary,
                Location = new Point(40, 42),
                AutoSize = true
            });
            content.Controls.Add(new Label
            {
                Text = "All our barbers are experienced professionals. Book directly with your preferred barber.",
                Font = AppFonts.Body,
                ForeColor = AppColors.TextMuted,
                Location = new Point(40, 82),
                AutoSize = true
            });

            int x = 40;
            foreach (var barber in DataStore.Barbers)
            {
                Panel card = new Panel
                {
                    Location = new Point(x, 130),
                    Size = new Size(340, 420),
                    BackColor = AppColors.CardBackground
                };
                // Top section
                Panel top = new Panel
                {
                    Location = new Point(0, 0),
                    Size = new Size(340, 160),
                    BackColor = Color.FromArgb(28, 24, 12)
                };
                top.Controls.Add(new Label
                {
                    Text = barber.Name.Substring(0, 1),
                    Font = new Font("Georgia", 40f, FontStyle.Bold),
                    ForeColor = AppColors.Gold,
                    Location = new Point(140, 30),
                    AutoSize = true
                });
                top.Controls.Add(new Label
                {
                    Text = barber.Name,
                    Font = new Font("Georgia", 18f, FontStyle.Bold),
                    ForeColor = AppColors.TextPrimary,
                    Location = new Point(20, 106),
                    AutoSize = true
                });
                card.Controls.Add(top);

                card.Controls.Add(new Label
                {
                    Text = "Specialities",
                    Font = AppFonts.Small,
                    ForeColor = AppColors.Gold,
                    Location = new Point(20, 174),
                    AutoSize = true
                });
                card.Controls.Add(new Label
                {
                    Text = barber.Speciality,
                    Font = AppFonts.Body,
                    ForeColor = AppColors.TextMuted,
                    Location = new Point(20, 196),
                    AutoSize = true
                });
                Panel divider = new Panel
                {
                    Location = new Point(20, 234),
                    Size = new Size(300, 1),
                    BackColor = AppColors.BorderColor
                };
                card.Controls.Add(divider);
                card.Controls.Add(new Label
                {
                    Text = barber.IsAvailable ? "● Available Now" : "● Currently Busy",
                    Font = AppFonts.Small,
                    ForeColor = barber.IsAvailable ? AppColors.Success : AppColors.Danger,
                    Location = new Point(20, 248),
                    AutoSize = true
                });

                // Stats row
                string[] statVals = { "4.9", "3yr", "Haircut" };
                string[] statLabels = { "Rating", "Exp", "Top Service" };
                int sx = 20;
                for (int i = 0; i < 3; i++)
                {
                    card.Controls.Add(new Label
                    {
                        Text = statVals[i],
                        Font = new Font("Georgia", 16f, FontStyle.Bold),
                        ForeColor = AppColors.Gold,
                        Location = new Point(sx, 282),
                        AutoSize = true
                    });
                    card.Controls.Add(new Label
                    {
                        Text = statLabels[i],
                        Font = AppFonts.Small,
                        ForeColor = AppColors.TextMuted,
                        Location = new Point(sx, 312),
                        AutoSize = true
                    });
                    sx += 110;
                }

                Button btn = new Button
                {
                    Text = barber.IsAvailable ? "Book " + barber.Name : "Currently Busy",
                    Location = new Point(20, 356),
                    Size = new Size(300, 46),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = barber.IsAvailable ? AppColors.Gold
                                                   : Color.FromArgb(40, 35, 20),
                    ForeColor = barber.IsAvailable ? Color.FromArgb(26, 26, 26)
                                                   : AppColors.TextMuted,
                    Font = AppFonts.Button,
                    Cursor = barber.IsAvailable ? Cursors.Hand : Cursors.Default,
                    Enabled = barber.IsAvailable
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.Click += (s, e) => { this.Hide(); new LoginSignupForm(this).Show(); };
                card.Controls.Add(btn);

                content.Controls.Add(card);
                x += 380;
            }

            this.Controls.AddRange(new Control[] { content, nav });
        }

        private Panel BuildNav() => NavHelper.Build(
            this,
            onHome: () => this.Close(),
            onBarbers: null,
            onServices: () => { this.Hide(); new ServicesForm(this).Show(); },
            onSlots: () => { this.Hide(); new SlotsForm(this).Show(); },
            onLogin: () => { this.Hide(); new LoginSignupForm(this).Show(); }
        );
    }
}