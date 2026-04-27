using System;
using System.Drawing;
using System.Windows.Forms;
using ApexBMS.Helpers;
using ApexBMS.Data;
using ApexBMS.Models;

namespace ApexBMS.Forms
{
    public partial class WalkInRegistrationForm : Form
    {
        private Form _parent;
        private TextBox _txtName;
        private ListBox _lstServices, _lstBarbers;
        private Panel _resultPanel;
        private Label _lblQueue;
        private Button _btnRegister;

        public WalkInRegistrationForm(Form parent)
        {
            InitializeComponent();
            _parent = parent;
            this.Text = "Apex — Walk-in Registration";
            this.Size = new Size(660, 660);
            this.BackColor = AppColors.Background;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.FormClosed += (s, e) => _parent.Show();
            BuildUI();
        }

        private void BuildUI()
        {
            this.Controls.Clear();

            this.Controls.Add(new Label
            {
                Text = "WALK-IN REGISTRATION — STEP 2 OF 2",
                Font = AppFonts.Small,
                ForeColor = AppColors.Gold,
                Location = new Point(30, 20),
                AutoSize = true
            });
            this.Controls.Add(new Label
            {
                Text = "Register Walk-in Client",
                Font = new Font("Georgia", 18f, FontStyle.Bold),
                ForeColor = AppColors.TextPrimary,
                Location = new Point(30, 44),
                AutoSize = true
            });

            this.Controls.Add(FieldLabel("Client Name", 30, 94));
            _txtName = new TextBox
            {
                Location = new Point(30, 116),
                Size = new Size(590, 38),
                BackColor = AppColors.CardBackground,
                ForeColor = AppColors.TextPrimary,
                Font = new Font("Segoe UI", 13f),
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(_txtName);

            this.Controls.Add(FieldLabel("Select Service (click to select)", 30, 168));
            _lstServices = new ListBox
            {
                Location = new Point(30, 190),
                Size = new Size(590, 112),
                BackColor = AppColors.CardBackground,
                ForeColor = AppColors.TextPrimary,
                Font = AppFonts.Body,
                BorderStyle = BorderStyle.None,
                ItemHeight = 28
            };
            foreach (var sv in DataStore.Services)
                _lstServices.Items.Add(sv.Name + "  —  UGX " + sv.Price.ToString("N0") +
                    "  (" + sv.Duration + " min)");
            this.Controls.Add(_lstServices);

            this.Controls.Add(FieldLabel("Assign Barber (click to select)", 30, 316));
            _lstBarbers = new ListBox
            {
                Location = new Point(30, 338),
                Size = new Size(590, 94),
                BackColor = AppColors.CardBackground,
                ForeColor = AppColors.TextPrimary,
                Font = AppFonts.Body,
                BorderStyle = BorderStyle.None,
                ItemHeight = 32
            };
            foreach (var b in DataStore.Barbers)
                _lstBarbers.Items.Add(b.Name + "  —  " + b.Speciality);
            this.Controls.Add(_lstBarbers);

            _btnRegister = new Button
            {
                Text = "Register Client & Assign Queue Number",
                Location = new Point(30, 452),
                Size = new Size(590, 52),
                FlatStyle = FlatStyle.Flat,
                BackColor = AppColors.Gold,
                ForeColor = Color.FromArgb(26, 26, 26),
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnRegister.FlatAppearance.BorderSize = 0;
            _btnRegister.Click += RegisterClient;
            this.Controls.Add(_btnRegister);

            // RESULT PANEL
            _resultPanel = new Panel
            {
                Location = new Point(30, 452),
                Size = new Size(590, 130),
                BackColor = AppColors.CardBackground,
                Visible = false
            };
            _resultPanel.Controls.Add(new Label
            {
                Text = "QUEUE NUMBER ASSIGNED",
                Font = AppFonts.Small,
                ForeColor = AppColors.Success,
                Location = new Point(190, 8),
                AutoSize = true
            });
            _lblQueue = new Label
            {
                Text = "01",
                Font = new Font("Georgia", 52f, FontStyle.Bold),
                ForeColor = AppColors.Gold,
                Location = new Point(220, 26),
                AutoSize = true
            };
            _resultPanel.Controls.Add(_lblQueue);

            Button btnNext = new Button
            {
                Text = "Register Next Client",
                Location = new Point(170, 92),
                Size = new Size(250, 36),
                FlatStyle = FlatStyle.Flat,
                BackColor = AppColors.CardBackground,
                ForeColor = AppColors.Gold,
                Font = AppFonts.Button,
                Cursor = Cursors.Hand
            };
            btnNext.FlatAppearance.BorderColor = AppColors.Gold;
            btnNext.FlatAppearance.BorderSize = 1;
            btnNext.Click += (s, e) => {
                _txtName.Text = "";
                _lstServices.ClearSelected();
                _lstBarbers.ClearSelected();
                _resultPanel.Visible = false;
                _btnRegister.Visible = true;
            };
            _resultPanel.Controls.Add(btnNext);
            this.Controls.Add(_resultPanel);
        }

        private void RegisterClient(object s, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtName.Text) ||
                _lstServices.SelectedIndex < 0 ||
                _lstBarbers.SelectedIndex < 0)
            {
                MessageBox.Show("Please complete all fields.", "Missing Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DataStore.QueueCounter++;
            var record = new WalkInRecord
            {
                Id = DataStore.WalkInRecords.Count + 1,
                ClientName = _txtName.Text,
                Barber = DataStore.Barbers[_lstBarbers.SelectedIndex],
                Service = DataStore.Services[_lstServices.SelectedIndex],
                RegisteredAt = DateTime.Now,
                QueueNumber = DataStore.QueueCounter
            };
            DataStore.WalkInRecords.Add(record);
            _lblQueue.Text = DataStore.QueueCounter.ToString("D2");
            _resultPanel.Visible = true;
            _btnRegister.Visible = false;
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
    }
}