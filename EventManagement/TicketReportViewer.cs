using System;
using System.Windows.Forms;

namespace EventManagement
{
    public partial class TicketReportViewer : Form
    {
        public TicketReportViewer()
        {
            InitializeComponent();

            // Jalankan method saat form dibuka
            this.Load += TicketReportViewer_Load;
        }

        private void TicketReportViewer_Load(object sender, EventArgs e)
        {
            try
            {
                // ==========================================
                // 1. Buat DataSet berdasarkan file XSD
                // ==========================================
                TicketReportDataSet ds = new TicketReportDataSet();

                // ==========================================
                // 2. Tambahkan data dummy
                // ==========================================
                ds.TicketReport.Rows.Add(
                    "airin",                    // username
                    "Music Fest 2025",          // event_name
                    new DateTime(2025, 8, 10),  // event_date
                    2,                          // quantity
                    500000,                    // total_price
                    DateTime.Now                // purchase_date
                );

                ds.TicketReport.Rows.Add(
                    "johanes",
                    "Tech Expo 2025",
                    new DateTime(2025, 7, 20),
                    1,
                    250000,
                    DateTime.Now
                );

                ds.TicketReport.Rows.Add(
                    "dora",
                    "Startup Summit",
                    new DateTime(2025, 9, 15),
                    3,
                    750000,
                    DateTime.Now
                );

                ds.TicketReport.Rows.Add(
                    "pelin",
                    "Gaming Tournament",
                    new DateTime(2025, 10, 5),
                    4,
                    1000000,
                    DateTime.Now
                );

                // ==========================================
                // 3. Load Crystal Report
                // ==========================================
                TicketReport report = new TicketReport();
                report.SetDataSource(ds);

                // ==========================================
                // 4. Tampilkan ke CrystalReportViewer
                // ==========================================
                crystalReportViewer1.ReportSource = report;
                crystalReportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal menampilkan report.\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}