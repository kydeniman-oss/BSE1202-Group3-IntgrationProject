using System;
using System.Drawing;
using System.Windows.Forms;
using ApexBMS.Helpers;
using ApexBMS.Data;
using ApexBMS.Models;

namespace ApexBMS.Forms
{
    public partial class BookingForm : Form
    {
        private Form _parent;
        private ComboBox _cmbBarber, _cmbService;
        private DateTimePicker _dtp;
        private ListBox _lstSlots;
        private TextBox _txtName, _txtEmail;
        private string _selectedTime = "";

        public BookingForm(Form parent)
        {
            InitializeComponent();
            _parent = parent;
            this.Text = "Apex — Book Appointment";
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
            nav.Controls.Add(new Label
            {
                Text = "Logged in as: " + (DataStore.LoggedInUser?.Email ?? ""),
                Font = AppFonts.Small,
                ForeColor = AppColors.Gold,
                Location = new Point(900, 20),
                AutoSize = true
            });

            Panel content = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppColors.Background,
                AutoScroll = true
            };

            content.Controls.Add(new Label
            {
                Text = "STEP 1 OF 2 — CHOOSE YOUR SLOT",
                Font = AppFonts.Small,
                ForeColor = AppColors.Gold,
                Location = new Point(40, 20),
                AutoSize = true
            });
            content.Controls.Add(new Label
            {
                Text = "Book Your Appointment",
                Font = new Font("Georgia", 22f, FontStyle.Bold),
                ForeColor = AppColors.TextPrimary,
                Location = new Point(40, 42),
                AutoSize = true
            });

            // Barber
            content.Controls.Add(FieldLabel("Select Barber", 40, 96));
            _cmbBarber = new ComboBox
            {
                Location = new Point(40, 118),
                Size = new Size(320, 34),
                BackColor = AppColors.CardBackground,
                ForeColor = AppColors.TextPrimary,
                Font = AppFonts.Body,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _cmbBarber.Items.Add("— Choose a barber —");
            foreach (var b in DataStore.Barbers) _cmbBarber.Items.Add(b.Name);
            _cmbBarber.SelectedIndex = 0;
            _cmbBarber.SelectedIndexChanged += (s, e) => LoadSlots();
            content.Controls.Add(_cmbBarber);

            // Service
            content.Controls.Add(FieldLabel("Select Service", 400, 96));
            _cmbService = new ComboBox
            {
                Location = new Point(400, 118),
                Size = new Size(380, 34),
                BackColor = AppColors.CardBackground,
                ForeColor = AppColors.TextPrimary,
                Font = AppFonts.Body,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _cmbService.Items.Add("— Choose a service —");
            foreach (var sv in DataStore.Services)
                _cmbService.Items.Add(sv.Name + "  —  UGX " + sv.Price.ToString("N0"));
            _cmbService.SelectedIndex = 0;
            content.Controls.Add(_cmbService);

            // Date
            content.Controls.Add(FieldLabel("Select Date", 40, 168));
            _dtp = new DateTimePicker
            {
                Location = new Point(40, 190),
                Size = new Size(280, 34),
                MinDate = DateTime.Today,
                Font = AppFonts.Body,
                Format = DateTimePickerFormat.Short
            };
            _dtp.ValueChanged += (s, e) => LoadSlots();
            content.Controls.Add(_dtp);

            // Slots
            content.Controls.Add(FieldLabel("Available Time Slots", 40, 244));
            _lstSlots = new ListBox
            {
                Location = new Point(40, 268),
                Size = new Size(740, 180),
                BackColor = AppColors.CardBackground,
                ForeColor = AppColors.TextPrimary,
                Font = AppFonts.Body,
                BorderStyle = BorderStyle.None,
                ItemHeight = 28
            };
            _lstSlots.SelectedIndexChanged += (s, e) => {
                if (_lstSlots.SelectedItem == null) return;
                string item = _lstSlots.SelectedItem.ToString() ?? "";
                if (item.Contains("BOOKED")) { _lstSlots.ClearSelected(); _selectedTime = ""; }
                else _selectedTime = item.Replace("  — Open", "").Trim();
            };
            LoadSlots();
            content.Controls.Add(_lstSlots);

            // Client details
            content.Controls.Add(FieldLabel("Your Name", 40, 468));
            _txtName = new TextBox
            {
                Location = new Point(40, 490),
                Size = new Size(340, 34),
                BackColor = AppColors.CardBackground,
                ForeColor = AppColors.TextPrimary,
                Font = AppFonts.Body,
                Text = DataStore.LoggedInUser?.FullName ?? ""
            };
            content.Controls.Add(_txtName);

            content.Controls.Add(FieldLabel("Your Email", 420, 468));
            _txtEmail = new TextBox
            {
                Location = new Point(420, 490),
                Size = new Size(360, 34),
                BackColor = AppColors.CardBackground,
                ForeColor = AppColors.TextPrimary,
                Font = AppFonts.Body,
                Text = DataStore.LoggedInUser?.Email ?? ""
            };
            content.Controls.Add(_txtEmail);

            Button btnConfirm = GoldBtn("Confirm Booking →", 40, 550, 740, 50);
            btnConfirm.Click += ConfirmBooking;
            content.Controls.Add(btnConfirm);

            this.Controls.AddRange(new Control[] { content, nav });
        }

        private void LoadSlots()
        {
            _lstSlots.Items.Clear();
            if (_cmbBarber.SelectedIndex == 0) return;
            var barber = DataStore.Barbers[_cmbBarber.SelectedIndex - 1];
            string[] times = {
                "9:00 AM","9:30 AM","10:00 AM","10:30 AM","11:00 AM",
                "11:30 AM","2:00 PM","2:30 PM","3:00 PM","3:30 PM"
            };
            foreach (var t in times)
            {
                try
                {
                    DateTime slot = _dtp.Value.Date.Add(
                        DateTime.Parse(t).TimeOfDay);
                    bool taken = DataStore.IsSlotTaken(barber.Id, slot);
                    _lstSlots.Items.Add(taken ? t + "  — BOOKED" : t + "  — Open");
                }
                catch { _lstSlots.Items.Add(t + "  — Open"); }
            }
        }

        private void ConfirmBooking(object s, EventArgs e)
        {
            if (_cmbBarber.SelectedIndex == 0 || _cmbService.SelectedIndex == 0 ||
                string.IsNullOrEmpty(_selectedTime))
            {
                MessageBox.Show("Please select a barber, service and time slot.",
                    "Incomplete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var barber = DataStore.Barbers[_cmbBarber.SelectedIndex - 1];
            var service = DataStore.Services[_cmbService.SelectedIndex - 1];
            DateTime apptTime;
            try
            {
                apptTime = _dtp.Value.Date.Add(DateTime.Parse(_selectedTime).TimeOfDay);
            }
            catch
            {
                MessageBox.Show("Invalid time slot selected.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (DataStore.IsSlotTaken(barber.Id, apptTime))
            {
                MessageBox.Show("That slot was just taken! Please choose another.",
                    "Slot Taken", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadSlots(); return;
            }
            var booking = new Booking
            {
                Id = DataStore.Bookings.Count + 1,
                ClientName = _txtName.Text,
                ClientEmail = _txtEmail.Text,
                Barber = barber,
                Service = service,
                AppointmentTime = apptTime,
                Reference = DataStore.GenerateRef()
            };
            DataStore.Bookings.Add(booking);
            this.Hide();
            new BookingConfirmationForm(this, booking).Show();
        }

        private Label FieldLabel(string t, int x, int y) =>
            new Label
            {
                Text = t,
                Font = AppFonts.Small,
                ForeColor = AppColors.Gold,
                Location = new Point(x, y),
                AutoSize = true
            };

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