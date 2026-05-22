using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace EventManagement
{
    public partial class ViewEventsAdmin : Form
    {
        // =========================
        // KONEKSI DATABASE
        // =========================
        SqlConnection conn = new SqlConnection(
            @"Data Source=.;Initial Catalog=event_database;Integrated Security=True");

        // Filter yang dikirim dari Form1:
        // "All", "Current", "Past"
        private string filterType = "All";

        // =========================
        // CONSTRUCTOR DEFAULT
        // =========================
        public ViewEventsAdmin()
        {
            InitializeComponent();
        }

        // =========================
        // CONSTRUCTOR DENGAN FILTER
        // =========================
        public ViewEventsAdmin(string filter)
        {
            InitializeComponent();
            filterType = filter;
        }

        // =========================
        // LOAD FORM
        // =========================
        private void ViewEventsAdmin_Load(object sender, EventArgs e)
        {

        }

        // =========================
        // LOAD EVENT BERDASARKAN FILTER
        // =========================
        private void LoadEventsByType()
        {
            if (filterType == "Current")
            {
                lblTitle.Text = "Current Events";

                LoadEvents(
                    "SELECT * FROM events " +
                    "WHERE event_date >= CAST(GETDATE() AS DATE) " +
                    "ORDER BY event_date ASC");
            }
            else if (filterType == "Past")
            {
                lblTitle.Text = "Past Events";

                LoadEvents(
                    "SELECT * FROM events " +
                    "WHERE event_date < CAST(GETDATE() AS DATE) " +
                    "ORDER BY event_date DESC");
            }
            else
            {
                lblTitle.Text = "My Events";

                LoadEvents(
                    "SELECT * FROM events " +
                    "ORDER BY event_date DESC");
            }
        }

        // =========================
        // LOAD DATA DARI DATABASE
        // =========================
        private void LoadEvents(string query)
        {
            flowLayoutPanel1.Controls.Clear();

            DataTable dt = new DataTable();

            using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
            {
                da.Fill(dt);
            }

            foreach (DataRow row in dt.Rows)
            {
                Panel card = CreateEventCard(row);
                flowLayoutPanel1.Controls.Add(card);
            }
        }

        // =========================
        // MEMBUAT CARD EVENT
        // =========================
        private Panel CreateEventCard(DataRow row)
        {
            Panel card = new Panel();
            card.Size = new Size(320, 80);
            card.BackColor = Color.FromArgb(80, 200, 120);
            card.Margin = new Padding(10);

            // Event Name
            Label lblName = new Label();
            lblName.Text = row["event_name"].ToString();
            lblName.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblName.ForeColor = Color.White;
            lblName.Location = new Point(90, 10);
            lblName.AutoSize = true;

            // Date
            Label lblDate = new Label();
            lblDate.Text = Convert.ToDateTime(row["event_date"])
                .ToString("dd MMM yyyy");
            lblDate.Font = new Font("Segoe UI", 8);
            lblDate.ForeColor = Color.White;
            lblDate.Location = new Point(90, 35);
            lblDate.AutoSize = true;

            // Location
            Label lblLocation = new Label();
            lblLocation.Text = row["event_location"].ToString();
            lblLocation.Font = new Font("Segoe UI", 8);
            lblLocation.ForeColor = Color.White;
            lblLocation.Location = new Point(90, 55);
            lblLocation.AutoSize = true;

            card.Controls.Add(lblName);
            card.Controls.Add(lblDate);
            card.Controls.Add(lblLocation);

            return card;
        }
    }
}