using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace EventManagement
{
    public partial class TicketForm : Form
    {
        // =========================
        // DATABASE CONNECTION
        // =========================
        SqlConnection conn =
            new SqlConnection(
                @"Data Source=.\SQLEXPRESS;
                Initial Catalog=event_database;
                Integrated Security=True;
                TrustServerCertificate=True"
            );

        // =========================
        // VARIABLES
        // =========================
        private int eventId;
        private string eventName;
        private int price;

        // =========================
        // CONSTRUCTOR
        // =========================
        public TicketForm(
            int eventId,
            string eventName,
            int price
        )
        {
            InitializeComponent();

            // SAVE DATA
            this.eventId = eventId;
            this.eventName = eventName;
            this.price = price;

            // AUTO FILL EVENT
            lblEventName.Text = eventName;

            lblPrice.Text =
                "Rp " + price.ToString("N0");

            // DEFAULT QTY
            numQty.Value = 1;

            // CALCULATE TOTAL
            CalculateTotal();

            // UPDATE TOTAL
            numQty.ValueChanged +=
                (s, e) =>
                {
                    CalculateTotal();
                };
        }

        // =========================
        // CALCULATE TOTAL
        // =========================
        private void CalculateTotal()
        {
            int total =
                price *
                (int)numQty.Value;

            lblTotal.Text =
                "Rp " + total.ToString("N0");
        }

        // =========================
        // CONFIRM PURCHASE
        // =========================
        private void btnConfirm_Click(
            object sender,
            EventArgs e
        )
        {
            try
            {
                conn.Open();

                // QUANTITY
                int qty =
                    (int)numQty.Value;

                // BARCODE
                string barcode =
                    Guid.NewGuid()
                    .ToString()
                    .Substring(0, 8)
                    .ToUpper();

                // INSERT QUERY
                SqlCommand cmd =
                    new SqlCommand(
                        @"INSERT INTO tickets
                        (
                            user_id,
                            event_id,
                            number,
                            barcode
                        )

                        VALUES
                        (
                            @user_id,
                            @event_id,
                            @number,
                            @barcode
                        )",
                        conn
                    );

                // PARAMETERS
                cmd.Parameters.AddWithValue(
                    "@user_id",
                    Session.UserId
                );

                cmd.Parameters.AddWithValue(
                    "@event_id",
                    eventId
                );

                cmd.Parameters.AddWithValue(
                    "@number",
                    qty
                );

                cmd.Parameters.AddWithValue(
                    "@barcode",
                    barcode
                );

                // EXECUTE
                cmd.ExecuteNonQuery();

                conn.Close();

                MessageBox.Show(
                    "Ticket purchased successfully!"
                );

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

                if (
                    conn.State ==
                    System.Data.ConnectionState.Open
                )
                {
                    conn.Close();
                }
            }
        }
    }
}