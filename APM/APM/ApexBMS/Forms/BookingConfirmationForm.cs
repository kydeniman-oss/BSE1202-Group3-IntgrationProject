using System;
using System.Drawing;
using System.Windows.Forms;
using ApexBMS.Helpers;
using ApexBMS.Models;

namespace ApexBMS.Forms
{
    public partial class BookingConfirmationForm : Form
    {
        private Form _parent;
        private Booking _booking;

        public BookingConfirmationForm(Form parent, Booking booking)
        {
            InitializeComponent();
            _parent = parent;
            _booking = booking;
            this.Text = "Apex — Booking Confirmed";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = AppColors.Background;
            this.StartPosition = FormStartPosition.CenterScreen;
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

            Panel content = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppColors.Background,
                AutoScroll = true
            };

            // Success area
            content.Controls.Add(new Label
            {
                Text = "● BOOKING CONFIRMED",
                Font = AppFonts.Body,
                ForeColor = AppColors.Success,
                Location = new Point(40, 30),
                AutoSize = true
            });
            content.Controls.Add(new Label
            {
                Text = "You're all set!",
                Font = new Font("Georgia", 26f, FontStyle.Bold),
                ForeColor = AppColors.TextPrimary,
                Location = new Point(40, 56),
                AutoSize = true
            });
            content.Controls.Add(new Label
            {
                Text = "A confirmation email has been sent to: " + _booking.ClientEmail,
                Font = AppFonts.Body,
                ForeColor = AppColors.TextMuted,
                Location = new Point(40, 100),
                AutoSize = true
            });

            // Summary card
            Panel card = new Panel
            {
                Location = new Point(40, 140),
                Size = new Size(600, 280),
                BackColor = AppColors.CardBackground
            };
            Panel cardHead = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(600, 44),
                BackColor = Color.FromArgb(30, 26, 14)
            };
            cardHead.Controls.Add(new Label
            {
                Text = "APPOINTMENT SUMMARY",
                Font = AppFonts.Small,
                ForeColor = AppColors.Gold,
                Location = new Point(18, 12),
                AutoSize = true
            });
            card.Controls.Add(cardHead);

            string[] rows = {
                "Client:   " + _booking.ClientName,
                "Barber:   " + _booking.Barber.Name,
                "Service:  " + _booking.Service.Name,
                "Date:     " + _booking.AppointmentTime.ToString("dddd, dd MMMM yyyy"),
                "Time:     " + _booking.AppointmentTime.ToString("h:mm tt"),
                "Amount:   UGX " + _booking.Service.Price.ToString("N0"),
                "Ref No:   " + _booking.Reference
            };
            int ry = 56;
            foreach (var row in rows)
            {
                bool isGold = row.StartsWith("Time") || row.StartsWith("Amount") ||
                              row.StartsWith("Ref");
                card.Controls.Add(new Label
                {
                    Text = row,
                    Font = AppFonts.Body,
                    ForeColor = isGold ? AppColors.Gold : AppColors.TextPrimary,
                    Location = new Point(18, ry),
                    AutoSize = true
                });
                ry += 30;
            }
            content.Controls.Add(card);

            // Reminder notice
            Panel notice = new Panel
            {
                Location = new Point(40, 440),
                Size = new Size(600, 50),
                BackColor = Color.FromArgb(30, 26, 14)
            };
            notice.Controls.Add(new Label
            {
                Text = "You will receive a reminder email 2 hours before your appointment.",
                Font = AppFonts.Small,
                ForeColor = AppColors.Gold,
                Location = new Point(14, 14),
                AutoSize = true
            });
            content.Controls.Add(notice);

            // Buttons
            Button btnHome = new Button
            {
                Text = "Back to Home",
                Location = new Point(40, 510),
                Size = new Size(280, 46),
                FlatStyle = FlatStyle.Flat,
                BackColor = AppColors.CardBackground,
                ForeColor = AppColors.TextPrimary,
                Font = AppFonts.Button,
                Cursor = Cursors.Hand
            };
            btnHome.FlatAppearance.BorderColor = AppColors.Gold;
            btnHome.FlatAppearance.BorderSize = 1;
            btnHome.Click += (s, e) => {
                this.Close();
                foreach (Form f in Application.OpenForms)
                    if (f is HomeForm) { f.Show(); break; }
            };

            Button btnAnother = GoldBtn("Book Another Appointment", 340, 510, 300, 46);
            btnAnother.Click += (s, e) => {
                this.Hide();
                new BookingForm(this).Show();
            };

            content.Controls.AddRange(new Control[] { btnHome, btnAnother });
            this.Controls.AddRange(new Control[] { content, nav });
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