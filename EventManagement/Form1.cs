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

            panel2.Visible = false;

            LoadEvents();

            searchbar.KeyDown += searchbar_KeyDown;

            searchbar.TextChanged += (s, e) =>
            {
                SearchEvent();
            };
        }

        // =========================
        // MAIN PAGE
        // =========================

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
            child.Dock = DockStyle.Fill;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Show();
        }

        // =========================
        // LOAD EVENTS
        // =========================

        private void LoadEvents()
        {
            try
            {
                conn.Open();

                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT * FROM Events",
                    conn
                );

                dtEvents.Clear();

                da.Fill(dtEvents);

                conn.Close();

                DisplayEvents(dtEvents, flowLayoutPanel1);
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

        // =========================
        // DISPLAY EVENTS
        // =========================

        private void DisplayEvents(
            DataTable dt,
            FlowLayoutPanel panel
        )
        {
            panel.Controls.Clear();

            foreach (DataRow row in dt.Rows)
            {
                // CARD PANEL
                Panel card = new Panel();

                card.Width = 180;
                card.Height = 170;
                card.BackColor = Color.White;
                card.BorderStyle = BorderStyle.FixedSingle;
                card.Margin = new Padding(10);

                // EVENT DATE
                Label lblDate = new Label();

                lblDate.Text =
                    Convert.ToDateTime(row["date"])
                    .ToString("dd MMM yyyy");

                lblDate.Font = new Font(
                    "Segoe UI",
                    8,
                    FontStyle.Regular
                );

                lblDate.Location = new Point(10, 10);
                lblDate.AutoSize = true;

                // EVENT NAME
                Label lblName = new Label();

                lblName.Text = row["name"].ToString();

                lblName.Font = new Font(
                    "Segoe UI",
                    11,
                    FontStyle.Bold
                );

                lblName.Location = new Point(10, 40);

                lblName.MaximumSize = new Size(150, 0);

                lblName.AutoSize = true;

                // LOCATION
                Label lblLocation = new Label();

                lblLocation.Text =
                    row["location"].ToString();

                lblLocation.Font = new Font(
                    "Segoe UI",
                    8,
                    FontStyle.Italic
                );

                lblLocation.Location =
                    new Point(10, 90);

                lblLocation.AutoSize = true;

                // PLACE
                Label lblPlace = new Label();

                lblPlace.Text =
                    row["place"].ToString();

                lblPlace.Font = new Font(
                    "Segoe UI",
                    8,
                    FontStyle.Regular
                );

                lblPlace.Location =
                    new Point(10, 110);

                lblPlace.AutoSize = true;

                // JOIN BUTTON
                Button btnJoin = new Button();

                btnJoin.Text = "Join";

                btnJoin.Width = 70;
                btnJoin.Height = 30;

                btnJoin.Location =
                    new Point(90, 125);

                btnJoin.BackColor =
                    Color.Black;

                btnJoin.ForeColor =
                    Color.White;

                // ADD TO CARD
                card.Controls.Add(lblDate);
                card.Controls.Add(lblName);
                card.Controls.Add(lblLocation);
                card.Controls.Add(lblPlace);
                card.Controls.Add(btnJoin);

                // ADD CARD TO FLOW PANEL
                panel.Controls.Add(card);
            }
        }

        // =========================
        // SEARCH
        // =========================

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

        // =========================
        // FILTERS
        // =========================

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

        // =========================
        // MENU
        // =========================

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

        private void viewMyEventsToolStripMenuItem_Click(
            object sender,
            EventArgs e
        )
        {
            OpenChild(new ViewEventsAdmin());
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

        // =========================
        // NOTIFICATION PANEL
        // =========================

        private void pictureBox1_Click(
            object sender,
            EventArgs e
        )
        {
            panel2.Visible =
                !panel2.Visible;
        }

        // =========================
        // FILTER BUTTONS
        // =========================

        private void button4_Click(
            object sender,
            EventArgs e
        )
        {
            FilterAll();
        }

        private void button5_Click(
            object sender,
            EventArgs e
        )
        {
            FilterRunning();
        }

        private void button6_Click(
            object sender,
            EventArgs e
        )
        {
            FilterUpcoming();
        }

        private void button7_Click(
            object sender,
            EventArgs e
        )
        {
            FilterNewest();
        }

        private void button8_Click(
            object sender,
            EventArgs e
        )
        {
            FilterOldest();
        }
    }
}