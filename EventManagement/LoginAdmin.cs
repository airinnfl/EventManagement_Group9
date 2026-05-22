using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace EventManagement
{
    public partial class LoginAdmin : Form
    {
        SqlConnection conn = new SqlConnection(
            @"Data Source=.\SQLEXPRESS;
            Initial Catalog=event_database;
            Integrated Security=True;
            TrustServerCertificate=True"
        );

        public LoginAdmin()
        {
            InitializeComponent();
        }

        private void button1_Click(
            object sender,
            EventArgs e
        )
        {
            try
            {
                conn.Open();

                SqlCommand cmd =
                    new SqlCommand(
                        @"SELECT * FROM admins
                        WHERE email=@email
                        AND password=@password",
                        conn
                    );

                cmd.Parameters.AddWithValue(
                    "@email",
                    txtEmail.Text
                );

                cmd.Parameters.AddWithValue(
                    "@password",
                    txtPassword.Text
                );

                SqlDataReader dr =
                    cmd.ExecuteReader();

                if (dr.Read())
                {
                    MessageBox.Show(
                        "Admin login success!"
                    );

                    // OPEN ADMIN PAGE
                    Form1 admin =
                        new Form1();

                    admin.Show();

                    this.Hide();
                }
                else
                {
                    MessageBox.Show(
                        "Invalid admin account!"
                    );
                }

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

                if (conn.State ==
                    System.Data.ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }
    }
}