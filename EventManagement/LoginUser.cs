using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace EventManagement
{
    public partial class LoginUser : Form
    {
        SqlConnection conn = new SqlConnection(
            @"Data Source=.\SQLEXPRESS;
            Initial Catalog=event_database;
            Integrated Security=True;
            TrustServerCertificate=True"
        );

        public LoginUser()
        {
            InitializeComponent();
        }

        // =========================
        // LOGIN BUTTON
        // =========================
        private void btnLogin_Click(
            object sender,
            EventArgs e
        )
        {
            if (
                txtEmail.Text == "" ||
                txtPassword.Text == ""
            )
            {
                MessageBox.Show(
                    "Please fill all fields!"
                );

                return;
            }

            try
            {
                conn.Open();

                SqlCommand cmd =
                    new SqlCommand(
                        @"SELECT * FROM users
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
                    // SAVE SESSION
                    Session.UserId =
                        Convert.ToInt32(dr["id"]);

                    Session.UserName =
                        dr["name"].ToString();

                    MessageBox.Show(
                        "Login successful!"
                    );

                    HomeUser f = new HomeUser();
                    f.Show();

                    this.Hide();
                }
                else
                {
                    MessageBox.Show(
                        "Invalid email or password!"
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

        // =========================
        // OPEN REGISTER
        // =========================
        private void btnRegister_Click(
            object sender,
            EventArgs e
        )
        {
            RegisterForm register =
                new RegisterForm();

            register.Show();

            this.Hide();
        }

    }
}