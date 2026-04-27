using System;
using System.Drawing;
using System.Windows.Forms;
using ApexBMS.Helpers;
using ApexBMS.Data;
using ApexBMS.Models;

namespace ApexBMS.Forms
{
    public partial class OwnerDashboardForm : Form
    {
        private Form _parent;
        private DataGridView _dgv;
        private ComboBox _cmbType, _cmbBarber;

        public OwnerDashboardForm(Form parent)
        {
            InitializeComponent();
            _parent = parent;
            this.Text = "Apex — Owner Dashboard";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = AppColors.Background;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormClosed += (s, e) => _parent.Show();
            BuildUI();
        }

        private void BuildUI()
        {
            this.Controls.Clear();

            // NAV
            Panel nav = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = AppColors.NavBackground
            };
            nav.Controls.Add(new Label
            {
                Text = "APEX  Owner Dashboard",
                Font = AppFonts.Heading,
                ForeColor = AppColors.Gold,
                Location = new Point(20, 14),
                AutoSize = true
            });
            nav.Controls.Add(new Label
            {
                Text = "Owner — Mr. Kato",
                Font = AppFonts.Small,
                ForeColor = AppColors.Gold,
                Location = new Point(1020, 18),
                AutoSize = true
            });
            Button btnLogout = new Button
            {
                Text = "Logout",
                Location = new Point(1150, 12),
                Size = new Size(80, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = AppColors.NavBackground,
                ForeColor = AppColors.TextMuted,
                Font = AppFonts.Small,
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderColor = Color.FromArgb(80, 70, 50);
            btnLogout.FlatAppearance.BorderSize = 1;
            btnLogout.Click += (s, e) => this.Close();
            nav.Controls.Add(btnLogout);

            // METRICS
            Panel metrics = new Panel
            {
                Dock = DockStyle.Top,
                Height = 100,
                BackColor = AppColors.Background
            };
            int bookRev = 0; int walkRev = 0;
            foreach (var b in DataStore.Bookings)
                bookRev += b.Service.Price;
            foreach (var w in DataStore.WalkInRecords)
                walkRev += w.Service.Price;
            int total = bookRev + walkRev;
            int totalClients = DataStore.Bookings.Count +
                               DataStore.WalkInRecords.Count;

            AddMetric(metrics, 20, "Total Clients",
                totalClients.ToString());
            AddMetric(metrics, 230, "Pre-bookings",
                DataStore.Bookings.Count.ToString());
            AddMetric(metrics, 440, "Walk-ins",
                DataStore.WalkInRecords.Count.ToString());
            AddMetric(metrics, 650, "Booking Revenue",
                "UGX " + bookRev.ToString("N0"));
            AddMetric(metrics, 860, "Walk-in Revenue",
                "UGX " + walkRev.ToString("N0"));
            AddMetric(metrics, 1070, "Grand Total",
                "UGX " + total.ToString("N0"));

            // FILTER ROW
            Panel filterRow = new Panel
            {
                Dock = DockStyle.Top,
                Height = 54,
                BackColor = AppColors.Background
            };

            filterRow.Controls.Add(new Label
            {
                Text = "Type:",
                Font = AppFonts.Small,
                ForeColor = AppColors.Gold,
                Location = new Point(20, 16),
                AutoSize = true
            });
            _cmbType = new ComboBox
            {
                Location = new Point(58, 12),
                Size = new Size(140, 30),
                BackColor = AppColors.CardBackground,
                ForeColor = AppColors.TextPrimary,
                Font = AppFonts.Body,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _cmbType.Items.AddRange(
                new object[] { "All", "Booking", "Walk-in" });
            _cmbType.SelectedIndex = 0;

            filterRow.Controls.Add(new Label
            {
                Text = "Barber:",
                Font = AppFonts.Small,
                ForeColor = AppColors.Gold,
                Location = new Point(216, 16),
                AutoSize = true
            });
            _cmbBarber = new ComboBox
            {
                Location = new Point(266, 12),
                Size = new Size(160, 30),
                BackColor = AppColors.CardBackground,
                ForeColor = AppColors.TextPrimary,
                Font = AppFonts.Body,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _cmbBarber.Items.Add("All Barbers");
            foreach (var b in DataStore.Barbers)
                _cmbBarber.Items.Add(b.Name);
            _cmbBarber.SelectedIndex = 0;

            Button btnFilter = new Button
            {
                Text = "Apply Filter",
                Location = new Point(444, 10),
                Size = new Size(120, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = AppColors.Gold,
                ForeColor = Color.FromArgb(26, 26, 26),
                Font = AppFonts.Button,
                Cursor = Cursors.Hand
            };
            btnFilter.FlatAppearance.BorderSize = 0;
            btnFilter.Click += (s, e) => LoadGrid();

            Button btnReset = new Button
            {
                Text = "Reset",
                Location = new Point(576, 10),
                Size = new Size(80, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = AppColors.CardBackground,
                ForeColor = AppColors.TextMuted,
                Font = AppFonts.Button,
                Cursor = Cursors.Hand
            };
            btnReset.FlatAppearance.BorderColor = Color.FromArgb(80, 70, 50);
            btnReset.FlatAppearance.BorderSize = 1;
            btnReset.Click += (s, e) => {
                _cmbType.SelectedIndex = 0;
                _cmbBarber.SelectedIndex = 0;
                LoadGrid();
            };

            // DELETE SELECTED button — owner only
            Button btnDelete = new Button
            {
                Text = "Delete Selected Client",
                Location = new Point(680, 10),
                Size = new Size(200, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = AppColors.CardBackground,
                ForeColor = AppColors.Danger,
                Font = AppFonts.Button,
                Cursor = Cursors.Hand
            };
            btnDelete.FlatAppearance.BorderColor = AppColors.Danger;
            btnDelete.FlatAppearance.BorderSize = 1;
            btnDelete.Click += DeleteSelectedClient;

            Button btnExport = new Button
            {
                Text = "Export Report",
                Location = new Point(1040, 10),
                Size = new Size(160, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = AppColors.CardBackground,
                ForeColor = AppColors.Gold,
                Font = AppFonts.Button,
                Cursor = Cursors.Hand
            };
            btnExport.FlatAppearance.BorderColor = AppColors.Gold;
            btnExport.FlatAppearance.BorderSize = 1;
            btnExport.Click += (s, e) => {
                this.Hide();
                new ExportReportForm(this).Show();
            };

            filterRow.Controls.AddRange(new Control[] {
                _cmbType, _cmbBarber,
                btnFilter, btnReset, btnDelete, btnExport
            });

            // GRID — has an extra Delete column
            _dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = AppColors.Background,
                GridColor = Color.FromArgb(44, 38, 24),
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                Font = AppFonts.Body,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = AppColors.CardBackground,
                    ForeColor = AppColors.TextPrimary,
                    SelectionBackColor = Color.FromArgb(60, 50, 20),
                    SelectionForeColor = AppColors.Gold,
                    Padding = new Padding(4)
                },
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = AppColors.NavBackground,
                    ForeColor = AppColors.Gold,
                    Font = AppFonts.Button
                },
                ColumnHeadersHeight = 38,
                RowTemplate = { Height = 34 },
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };

            _dgv.Columns.Add("no", "#");
            _dgv.Columns.Add("client", "Client Name");
            _dgv.Columns.Add("barber", "Barber");
            _dgv.Columns.Add("svc", "Service");
            _dgv.Columns.Add("time", "Date & Time");
            _dgv.Columns.Add("type", "Type");
            _dgv.Columns.Add("amt", "Amount (UGX)");

            // Hidden columns to track record identity
            DataGridViewTextBoxColumn colRecordType = new DataGridViewTextBoxColumn
            {
                Name = "recordType",
                HeaderText = "recordType",
                Visible = false
            };
            DataGridViewTextBoxColumn colRecordId = new DataGridViewTextBoxColumn
            {
                Name = "recordId",
                HeaderText = "recordId",
                Visible = false
            };
            _dgv.Columns.Add(colRecordType);
            _dgv.Columns.Add(colRecordId);

            _dgv.Columns["no"].FillWeight = 40;
            _dgv.Columns["type"].FillWeight = 70;
            _dgv.Columns["amt"].FillWeight = 100;

            LoadGrid();

            // Tip label
            Label tipLabel = new Label
            {
                Text = "Tip: Click a row to select it, then click Delete Selected Client to remove that record.",
                Font = AppFonts.Small,
                ForeColor = Color.FromArgb(100, 90, 70),
                Dock = DockStyle.Bottom,
                Height = 28,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0)
            };

            this.Controls.Add(_dgv);
            this.Controls.Add(tipLabel);
            this.Controls.Add(filterRow);
            this.Controls.Add(metrics);
            this.Controls.Add(nav);
        }

        private void LoadGrid()
        {
            _dgv.Rows.Clear();
            string typeFilter = _cmbType.SelectedItem?.ToString() ?? "All";
            string barberFilter = _cmbBarber.SelectedItem?.ToString() ?? "All Barbers";

            int i = 1; int total = 0;

            foreach (var b in DataStore.Bookings)
            {
                if (typeFilter == "Walk-in") continue;
                if (barberFilter != "All Barbers" &&
                    b.Barber.Name != barberFilter) continue;
                int rowIdx = _dgv.Rows.Add(
                    i++,
                    b.ClientName,
                    b.Barber.Name,
                    b.Service.Name,
                    b.AppointmentTime.ToString("dd MMM  h:mm tt"),
                    "Booking",
                    b.Service.Price.ToString("N0"),
                    "Booking",
                    b.Id.ToString()
                );
                total += b.Service.Price;
            }

            foreach (var w in DataStore.WalkInRecords)
            {
                if (typeFilter == "Booking") continue;
                if (barberFilter != "All Barbers" &&
                    w.Barber.Name != barberFilter) continue;
                int rowIdx = _dgv.Rows.Add(
                    i++,
                    w.ClientName,
                    w.Barber.Name,
                    w.Service.Name,
                    w.RegisteredAt.ToString("dd MMM  h:mm tt"),
                    "Walk-in",
                    w.Service.Price.ToString("N0"),
                    "Walk-in",
                    w.Id.ToString()
                );
                total += w.Service.Price;
            }

            // Total row
            _dgv.Rows.Add(
                "", "TOTAL", "", "", "", "",
                total.ToString("N0"), "", "");

            // Style total row
            if (_dgv.Rows.Count > 0)
            {
                var lastRow = _dgv.Rows[_dgv.Rows.Count - 1];
                foreach (DataGridViewCell cell in lastRow.Cells)
                    cell.Style.ForeColor = AppColors.Gold;
            }
        }

        private void DeleteSelectedClient(object sender, EventArgs e)
        {
            if (_dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please click on a client row first to select it,\n" +
                    "then click Delete Selected Client.",
                    "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var row = _dgv.SelectedRows[0];

            // Block deleting the total row
            string clientName = row.Cells["client"].Value?.ToString() ?? "";
            if (clientName == "TOTAL" || clientName == "")
            {
                MessageBox.Show(
                    "Please select a client record to delete, not the total row.",
                    "Invalid Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string recordType = row.Cells["recordType"].Value?.ToString() ?? "";
            string recordIdStr = row.Cells["recordId"].Value?.ToString() ?? "";

            if (!int.TryParse(recordIdStr, out int recordId))
            {
                MessageBox.Show("Could not identify this record.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Confirm deletion
            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to permanently delete the record for:\n\n" +
                "Client:  " + clientName + "\n" +
                "Type:    " + recordType + "\n\n" +
                "This action cannot be undone.",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            // Delete from DataStore
            bool deleted = false;
            if (recordType == "Booking")
            {
                deleted = DataStore.Bookings.RemoveAll(
                    b => b.Id == recordId) > 0;
            }
            else if (recordType == "Walk-in")
            {
                deleted = DataStore.WalkInRecords.RemoveAll(
                    w => w.Id == recordId) > 0;
            }

            if (deleted)
            {
                MessageBox.Show(
                    "Record for " + clientName + " has been permanently deleted.",
                    "Deleted",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadGrid(); // Refresh the grid
            }
            else
            {
                MessageBox.Show(
                    "Could not find and delete this record.",
                    "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddMetric(Panel p, int x, string label, string value)
        {
            Panel card = new Panel
            {
                Location = new Point(x, 10),
                Size = new Size(200, 78),
                BackColor = AppColors.CardBackground
            };
            card.Controls.Add(new Label
            {
                Text = label.ToUpper(),
                Font = AppFonts.Small,
                ForeColor = AppColors.TextMuted,
                Location = new Point(10, 10),
                AutoSize = true
            });
            card.Controls.Add(new Label
            {
                Text = value,
                Font = new Font("Georgia", 13f, FontStyle.Bold),
                ForeColor = AppColors.Gold,
                Location = new Point(10, 34),
                AutoSize = true
            });
            p.Controls.Add(card);
        }
    }
}