using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace EventManagement
{
    public partial class Form1 : Form
    {
        SqlConnection conn = new SqlConnection(
            @"Data Source=.\SQLEXPRESS;
            Initial Catalog=event_database;
            Integrated Security=True;
            TrustServerCertificate=True"
        );

        DataTable dtEvents = new DataTable();

        public Form1()
        {
            InitializeComponent();

            this.IsMdiContainer = true;

            // FILTER PANEL
            panel2.Visible = false;

            // FLOWLAYOUT SETTINGS
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.FlowDirection = FlowDirection.LeftToRight;
            flowLayoutPanel1.WrapContents = true;

            // MATIKAN SCROLL SAMPING
            flowLayoutPanel1.HorizontalScroll.Enabled = false;
            flowLayoutPanel1.HorizontalScroll.Visible = false;

            // AKTIFKAN SCROLL BAWAH
            flowLayoutPanel1.VerticalScroll.Enabled = true;
            flowLayoutPanel1.VerticalScroll.Visible = true;

            // LOAD EVENT
            LoadEvents();

            // SEARCH
            searchbar.KeyDown += searchbar_KeyDown;

            searchbar.TextChanged += (s, e) =>
            {
                SearchEvent();
            };
        }

        // =====================================
        // MAIN PAGE
        // =====================================

        private void ShowMainPage()
        {
            panel1.Visible = true;
            panel1.Dock = DockStyle.Fill;

            foreach (Form frm in this.MdiChildren)
            {
                frm.Close();
            }
        }

        private void HideMainPage()
        {
            panel1.Visible = false;
        }

        private void OpenChild(Form child)
        {
            HideMainPage();

            foreach (Form frm in this.MdiChildren)
            {
                frm.Close();
            }

            child.MdiParent = this;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;

            child.Show();
        }

        // =====================================
        // LOAD EVENTS
        // =====================================

        private void LoadEvents()
        {
            try
            {
                conn.Open();

                SqlDataAdapter da =
                    new SqlDataAdapter(
                        "SELECT * FROM events ORDER BY date ASC",
                        conn
                    );

                dtEvents.Clear();

                da.Fill(dtEvents);

                conn.Close();

                // LANGSUNG TAMPILKAN SEMUA EVENT
                DisplayEvents(
                    dtEvents,
                    flowLayoutPanel1
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        // =====================================
        // DISPLAY EVENTS
        // =====================================

        private void DisplayEvents(
    DataTable dt,
    FlowLayoutPanel panel
)
        {
            panel.Controls.Clear();

            foreach (DataRow row in dt.Rows)
            {
                // ====================
                // EVENT DATA
                // ====================

                int eventId =
                    Convert.ToInt32(row["id"]);

                int price = 0;

                if (row["price"] != DBNull.Value)
                {
                    price =
                        Convert.ToInt32(row["price"]);
                }

                string eventName =
                    row["name"].ToString();

                // ====================
                // CARD PANEL
                // ====================

                Panel card = new Panel();

                card.Width = 170;
                card.Height = 165;

                card.BackColor = Color.White;

                card.BorderStyle =
                    BorderStyle.FixedSingle;

                card.Margin =
                    new Padding(10);

                // ====================
                // DATE
                // ====================

                Label lblDate = new Label();

                lblDate.Text =
                    Convert.ToDateTime(row["date"])
                    .ToString("dd MMM yyyy");

                lblDate.Font =
                    new Font(
                        "Segoe UI",
                        7,
                        FontStyle.Regular
                    );

                lblDate.Location =
                    new Point(10, 10);

                lblDate.AutoSize = true;

                // ====================
                // EVENT NAME
                // ====================

                Label lblName = new Label();

                lblName.Text =
                    eventName;

                lblName.Font =
                    new Font(
                        "Segoe UI",
                        10,
                        FontStyle.Bold
                    );

                lblName.Location =
                    new Point(10, 35);

                lblName.MaximumSize =
                    new Size(145, 0);

                lblName.AutoSize = true;

                // ====================
                // LOCATION
                // ====================

                Label lblLocation = new Label();

                lblLocation.Text =
                    row["location"].ToString();

                lblLocation.Font =
                    new Font(
                        "Segoe UI",
                        7,
                        FontStyle.Italic
                    );

                lblLocation.Location =
                    new Point(10, 85);

                lblLocation.AutoSize = true;

                // ====================
                // PLACE
                // ====================

                Label lblPlace = new Label();

                lblPlace.Text =
                    row["place"].ToString();

                if (lblPlace.Text.Length > 22)
                {
                    lblPlace.Text =
                        lblPlace.Text.Substring(0, 22)
                        + "...";
                }

                lblPlace.Font =
                    new Font(
                        "Segoe UI",
                        7,
                        FontStyle.Regular
                    );

                lblPlace.Location =
                    new Point(10, 103);

                lblPlace.AutoSize = true;

                // ====================
                // PRICE
                // ====================

                Label lblPrice = new Label();

                lblPrice.Text =
                    "Rp " +
                    price.ToString("N0");

                lblPrice.Font =
                    new Font(
                        "Segoe UI",
                        8,
                        FontStyle.Bold
                    );

                lblPrice.ForeColor =
                    Color.DarkGreen;

                lblPrice.Location =
                    new Point(10, 128);

                lblPrice.AutoSize = true;

                // ====================
                // JOIN BUTTON
                // ====================

                Button btnJoin =
                    new Button();

                btnJoin.Text = "Join";

                btnJoin.Width = 55;
                btnJoin.Height = 25;

                btnJoin.Location =
                    new Point(100, 125);

                btnJoin.BackColor =
                    Color.Black;

                btnJoin.ForeColor =
                    Color.White;

                btnJoin.FlatStyle =
                    FlatStyle.Flat;

                btnJoin.FlatAppearance.BorderSize = 0;

                btnJoin.Font =
                    new Font(
                        "Segoe UI",
                        7,
                        FontStyle.Regular
                    );

                // ====================
                // OPEN TICKET FORM
                // ====================

                btnJoin.Click +=
                    (s, e) =>
                    {
                        TicketForm tf =
                            new TicketForm(
                                eventId,
                                eventName,
                                price
                            );

                        tf.ShowDialog();
                    };

                // ====================
                // ADD TO CARD
                // ====================

                card.Controls.Add(lblDate);
                card.Controls.Add(lblName);
                card.Controls.Add(lblLocation);
                card.Controls.Add(lblPlace);
                card.Controls.Add(lblPrice);
                card.Controls.Add(btnJoin);

                // ====================
                // ADD TO PANEL
                // ====================

                panel.Controls.Add(card);
            }
        }
        // =====================================
        // SEARCH
        // =====================================

        private void searchbar_KeyDown(
            object sender,
            KeyEventArgs e
        )
        {
            if (e.KeyCode == Keys.Enter)
            {
                SearchEvent();

                e.SuppressKeyPress = true;
            }
        }

        private void SearchEvent()
        {
            string keyword =
                searchbar.Text
                .ToLower()
                .Trim();

            if (string.IsNullOrEmpty(keyword))
            {
                DisplayEvents(
                    dtEvents,
                    flowLayoutPanel1
                );

                return;
            }

            var filtered =
                dtEvents.AsEnumerable()
                .Where(x =>

                    x["name"]
                    .ToString()
                    .ToLower()
                    .Contains(keyword)

                    ||

                    x["place"]
                    .ToString()
                    .ToLower()
                    .Contains(keyword)

                    ||

                    x["location"]
                    .ToString()
                    .ToLower()
                    .Contains(keyword)

                    ||

                    Convert.ToDateTime(x["date"])
                    .ToString("dd MMM yyyy")
                    .ToLower()
                    .Contains(keyword)
                );

            if (!filtered.Any())
            {
                flowLayoutPanel1.Controls.Clear();

                return;
            }

            DisplayEvents(
                filtered.CopyToDataTable(),
                flowLayoutPanel1
            );
        }

        // =====================================
        // FILTERS
        // =====================================

        private void FilterAll()
        {
            DisplayEvents(
                dtEvents,
                flowLayoutPanel1
            );
        }

        private void FilterRunning()
        {
            var filtered =
                dtEvents.AsEnumerable()
                .Where(x =>
                    Convert.ToDateTime(
                        x["date"]
                    ).Date
                    == DateTime.Now.Date
                );

            if (filtered.Any())
            {
                DisplayEvents(
                    filtered.CopyToDataTable(),
                    flowLayoutPanel1
                );
            }
            else
            {
                flowLayoutPanel1.Controls.Clear();
            }
        }

        private void FilterUpcoming()
        {
            var filtered =
                dtEvents.AsEnumerable()
                .Where(x =>
                    Convert.ToDateTime(
                        x["date"]
                    ).Date
                    > DateTime.Now.Date
                );

            if (filtered.Any())
            {
                DisplayEvents(
                    filtered.CopyToDataTable(),
                    flowLayoutPanel1
                );
            }
            else
            {
                flowLayoutPanel1.Controls.Clear();
            }
        }

        private void FilterNewest()
        {
            var filtered =
                dtEvents.AsEnumerable()
                .OrderByDescending(x =>
                    Convert.ToDateTime(
                        x["date"]
                    )
                );

            DisplayEvents(
                filtered.CopyToDataTable(),
                flowLayoutPanel1
            );
        }

        private void FilterOldest()
        {
            var filtered =
                dtEvents.AsEnumerable()
                .OrderBy(x =>
                    Convert.ToDateTime(
                        x["date"]
                    )
                );

            DisplayEvents(
                filtered.CopyToDataTable(),
                flowLayoutPanel1
            );
        }

        // =====================================
        // MENU
        // =====================================

        private void mainPageToolStripMenuItem1_Click(
            object sender,
            EventArgs e
        )
        {
            ShowMainPage();
        }

        private void viewMyProfileToolStripMenuItem_Click(
            object sender,
            EventArgs e
        )
        {
            OpenChild(new ProfileAdmin());
        }

        private void currentEventsToolStripMenuItem_Click(
            object sender,
            EventArgs e
        )
        {
            OpenChild(new ViewEventsAdmin("Current"));
        }

        private void pastEventToolStripMenuItem_Click(
            object sender,
            EventArgs e
        )
        {
            OpenChild(new ViewEventsAdmin("Past"));
        }

        private void viewMyEventsToolStripMenuItem_Click(
            object sender,
            EventArgs e
        )
        {
            OpenChild(new ViewEventsAdmin("All"));
        }

        private void createOnEventToolStripMenuItem_Click(
            object sender,
            EventArgs e
        )
        {
            OpenChild(new Form2());
        }

        private void pROPACKAGEToolStripMenuItem_Click(
            object sender,
            EventArgs e
        )
        {
            OpenChild(new ProPackage());
        }

        private void lOGOUTToolStripMenuItem_Click(
            object sender,
            EventArgs e
        )
        {
            Application.Exit();
        }

        // =====================================
        // NOTIFICATION PANEL
        // =====================================

        private void pictureBox1_Click(
            object sender,
            EventArgs e
        )
        {
            panel2.Visible =
                !panel2.Visible;
        }

        // =====================================
        // FILTER BUTTONS
        // =====================================

        // ALL
        private void button4_Click(
            object sender,
            EventArgs e
        )
        {
            FilterAll();

            panel2.Visible = false;
        }

        // RUNNING
        private void button5_Click(
            object sender,
            EventArgs e
        )
        {
            FilterRunning();

            panel2.Visible = false;
        }

        // UPCOMING
        private void button6_Click(
            object sender,
            EventArgs e
        )
        {
            FilterUpcoming();

            panel2.Visible = false;
        }

        // NEWEST
        private void button7_Click(
            object sender,
            EventArgs e
        )
        {
            FilterNewest();

            panel2.Visible = false;
        }

        // OLDEST
        private void button8_Click(
            object sender,
            EventArgs e
        )
        {
            FilterOldest();

            panel2.Visible = false;
        }

        private void reportToolStripMenuItem_Click(
            object sender,
            EventArgs e
        )
        {

        }

        private void ticketReportToolStripMenuItem_Click(
            object sender,
            EventArgs e
        )
        {
            OpenChild(new TicketReportViewer());
        }
    }
}