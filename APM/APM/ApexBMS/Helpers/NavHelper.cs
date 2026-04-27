using System;
using System.Drawing;
using System.Windows.Forms;

namespace ApexBMS.Helpers
{
    public static class NavHelper
    {
        public static Panel Build(
            Form owner,
            Action? onHome,
            Action? onBarbers,
            Action? onServices,
            Action? onSlots,
            Action? onLogin)
        {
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

            (string text, int x, Action? action)[] links = {
                ("Home",     700, onHome),
                ("Barbers",  776, onBarbers),
                ("Services", 856, onServices),
                ("Slots",    940, onSlots)
            };
            foreach (var (text, x, action) in links)
            {
                Button b = new Button
                {
                    Text = text,
                    Location = new Point(x, 18),
                    Size = new Size(70, 24),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = AppColors.NavBackground,
                    ForeColor = action == null ? AppColors.Gold : AppColors.TextMuted,
                    Font = AppFonts.NavLink,
                    Cursor = Cursors.Hand
                };
                b.FlatAppearance.BorderSize = 0;
                if (action != null) b.Click += (s, e) => action();
                nav.Controls.Add(b);
            }

            Button btnLogin = new Button
            {
                Text = "Login / Sign Up",
                Location = new Point(1010, 14),
                Size = new Size(130, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = AppColors.NavBackground,
                ForeColor = AppColors.Gold,
                Font = AppFonts.Button,
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderColor = AppColors.Gold;
            btnLogin.FlatAppearance.BorderSize = 1;
            if (onLogin != null) btnLogin.Click += (s, e) => onLogin();
            nav.Controls.Add(btnLogin);

            return nav;
        }
    }
}