using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using ApexBMS.Helpers;
using ApexBMS.Data;

namespace ApexBMS.Forms
{
    public partial class ExportReportForm : Form
    {
        private Form _parent;
        private DateTimePicker _dtpFrom, _dtpTo;
        private ListBox _lstPreview;

        public ExportReportForm(Form parent)
        {
            InitializeComponent();
            _parent = parent;
            this.Text = "Apex — Export Report";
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
                Text = "APEX  Export Report",
                Font = AppFonts.Heading,
                ForeColor = AppColors.Gold,
                Location = new Point(24, 16),
                AutoSize = true
            });
            Button btnBack = new Button
            {
                Text = "← Back to Dashboard",
                Location = new Point(980, 14),
                Size = new Size(180, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = AppColors.NavBackground,
                ForeColor = AppColors.TextMuted,
                Font = AppFonts.Button,
                Cursor = Cursors.Hand
            };
            btnBack.FlatAppearance.BorderColor = Color.FromArgb(80, 70, 50);
            btnBack.FlatAppearance.BorderSize = 1;
            btnBack.Click += (s, e) => this.Close();
            nav.Controls.Add(btnBack);

            Panel content = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppColors.Background,
                AutoScroll = true
            };

            content.Controls.Add(new Label
            {
                Text = "REPORTING",
                Font = AppFonts.Small,
                ForeColor = AppColors.Gold,
                Location = new Point(40, 20),
                AutoSize = true
            });
            content.Controls.Add(new Label
            {
                Text = "Export Client Log",
                Font = new Font("Georgia", 22f, FontStyle.Bold),
                ForeColor = AppColors.TextPrimary,
                Location = new Point(40, 42),
                AutoSize = true
            });

            content.Controls.Add(FieldLabel("From Date", 40, 100));
            _dtpFrom = new DateTimePicker
            {
                Location = new Point(40, 122),
                Size = new Size(300, 34),
                Value = DateTime.Today.AddDays(-30),
                Format = DateTimePickerFormat.Short,
                Font = AppFonts.Body
            };
            _dtpFrom.ValueChanged += (s, e) => LoadPreview();

            content.Controls.Add(FieldLabel("To Date", 380, 100));
            _dtpTo = new DateTimePicker
            {
                Location = new Point(380, 122),
                Size = new Size(300, 34),
                Value = DateTime.Today,
                Format = DateTimePickerFormat.Short,
                Font = AppFonts.Body
            };
            _dtpTo.ValueChanged += (s, e) => LoadPreview();

            content.Controls.AddRange(new Control[] { _dtpFrom, _dtpTo });

            content.Controls.Add(FieldLabel("Report Preview", 40, 174));
            _lstPreview = new ListBox
            {
                Location = new Point(40, 196),
                Size = new Size(1160, 320),
                BackColor = AppColors.CardBackground,
                ForeColor = AppColors.TextPrimary,
                Font = new Font("Courier New", 10f),
                BorderStyle = BorderStyle.None,
                ItemHeight = 24
            };
            LoadPreview();
            content.Controls.Add(_lstPreview);

            Button btnExport = new Button
            {
                Text = "Save Report as .txt File",
                Location = new Point(40, 536),
                Size = new Size(340, 50),
                FlatStyle = FlatStyle.Flat,
                BackColor = AppColors.Gold,
                ForeColor = Color.FromArgb(26, 26, 26),
                Font = AppFonts.Button,
                Cursor = Cursors.Hand
            };
            btnExport.FlatAppearance.BorderSize = 0;
            btnExport.Click += SaveReport;
            content.Controls.Add(btnExport);

            this.Controls.AddRange(new Control[] { content, nav });
        }

        private void LoadPreview()
        {
            _lstPreview.Items.Clear();
            _lstPreview.Items.Add(
                string.Format("{0,-4} {1,-22} {2,-10} {3,-14} {4,-13} {5,-10} {6}",
                    "#", "Client", "Barber", "Service", "Date", "Type", "UGX"));
            _lstPreview.Items.Add(new string('-', 90));
            int i = 1; int tot = 0;
            foreach (var b in DataStore.Bookings)
            {
                if (b.AppointmentTime.Date < _dtpFrom.Value.Date) continue;
                if (b.AppointmentTime.Date > _dtpTo.Value.Date) continue;
                _lstPreview.Items.Add(string.Format(
                    "{0,-4} {1,-22} {2,-10} {3,-14} {4,-13} {5,-10} {6}",
                    i++, b.ClientName, b.Barber.Name, b.Service.Name,
                    b.AppointmentTime.ToString("dd MMM yyyy"),
                    "Booking", b.Service.Price.ToString("N0")));
                tot += b.Service.Price;
            }
            foreach (var w in DataStore.WalkInRecords)
            {
                if (w.RegisteredAt.Date < _dtpFrom.Value.Date) continue;
                if (w.RegisteredAt.Date > _dtpTo.Value.Date) continue;
                _lstPreview.Items.Add(string.Format(
                    "{0,-4} {1,-22} {2,-10} {3,-14} {4,-13} {5,-10} {6}",
                    i++, w.ClientName, w.Barber.Name, w.Service.Name,
                    w.RegisteredAt.ToString("dd MMM yyyy"),
                    "Walk-in", w.Service.Price.ToString("N0")));
                tot += w.Service.Price;
            }
            _lstPreview.Items.Add(new string('-', 90));
            _lstPreview.Items.Add("TOTAL REVENUE:  UGX " + tot.ToString("N0"));
        }

        private void SaveReport(object s, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Text Files|*.txt",
                FileName = "ApexReport_" + DateTime.Today.ToString("yyyyMMdd") + ".txt"
            };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using StreamWriter sw = new StreamWriter(sfd.FileName);
                sw.WriteLine("APEX HAIR SALON — CLIENT REPORT");
                sw.WriteLine("Generated: " + DateTime.Now.ToString("dd MMM yyyy HH:mm"));
                sw.WriteLine("Period: " + _dtpFrom.Value.ToString("dd MMM yyyy") +
                             " to " + _dtpTo.Value.ToString("dd MMM yyyy"));
                sw.WriteLine(new string('=', 90));
                foreach (var item in _lstPreview.Items)
                    sw.WriteLine(item.ToString());
                MessageBox.Show("Report saved successfully!", "Exported",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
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