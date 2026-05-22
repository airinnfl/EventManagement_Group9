using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace EventManagement
{
    public partial class ViewMyTickets : Form
    {
        SqlConnection conn =
            new SqlConnection(
                @"Data Source=.\SQLEXPRESS;
                Initial Catalog=event_database;
                Integrated Security=True"
            );

        public ViewMyTickets()
        {
            InitializeComponent();

            LoadTickets();
        }

        private void LoadTickets()
        {
            try
            {
                conn.Open();

                SqlDataAdapter da =
                    new SqlDataAdapter(
                        @"
                        SELECT
                            events.name AS EventName,
                            tickets.number AS Quantity,
                            tickets.barcode AS Barcode

                        FROM tickets

                        INNER JOIN events
                        ON tickets.event_id = events.id

                        WHERE tickets.user_id = @user_id
                        ",
                        conn
                    );

                da.SelectCommand.Parameters.AddWithValue(
                    "@user_id",
                    Session.UserId
                );

                DataTable dt =
                    new DataTable();

                da.Fill(dt);

                dgvTickets.DataSource = dt;

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message
                );

                if (
                    conn.State ==
                    ConnectionState.Open
                )
                {
                    conn.Close();
                }
            }
        }
    }
}

