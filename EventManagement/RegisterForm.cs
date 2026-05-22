using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace EventManagement
{
    public partial class RegisterForm : Form
    {
        SqlConnection conn =
            new SqlConnection(
                @"Data Source=.\SQLEXPRESS;
                Initial Catalog=event_database;
                Integrated Security=True;
                TrustServerCertificate=True"
            );

        public RegisterForm()
        {
            InitializeComponent();
        }

        // =========================
        // REGISTER BUTTON
        // =========================
        private void btnRegister_Click(
            object sender,
            EventArgs e
        )
        {
            // VALIDATION
            if (
                txtName.Text == "" ||
                txtEmail.Text == "" ||
                txtPassword.Text == "" ||
                txtConfirm.Text == ""
            )
            {
                MessageBox.Show(
                    "Please fill all fields!"
                );

                return;
            }

            // PASSWORD CHECK
            if (
                txtPassword.Text !=
                txtConfirm.Text
            )
            {
                MessageBox.Show(
                    "Password does not match!"
                );

                return;
            }

            try
            {
                conn.Open();

                // =========================
                // CHECK EMAIL
                // =========================
                SqlCommand check =
                    new SqlCommand(
                        @"SELECT * FROM users
                        WHERE email=@email",
                        conn
                    );

                check.Parameters.AddWithValue(
                    "@email",
                    txtEmail.Text
                );

                SqlDataReader dr =
                    check.ExecuteReader();

                if (dr.Read())
                {
                    MessageBox.Show(
                        "Email already exists!"
                    );

                    dr.Close();
                    conn.Close();

                    return;
                }

                dr.Close();

                // =========================
                // INSERT USER
                // =========================
                SqlCommand cmd =
                    new SqlCommand(
                        @"INSERT INTO users
                        (name,email,password)
                        VALUES
                        (@name,@email,@password)",
                        conn
                    );

                cmd.Parameters.AddWithValue(
                    "@name",
                    txtName.Text
                );

                cmd.Parameters.AddWithValue(
                    "@email",
                    txtEmail.Text
                );

                cmd.Parameters.AddWithValue(
                    "@password",
                    txtPassword.Text
                );

                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Register successful!"
                );

                conn.Close();

                // OPEN LOGIN
                LoginUser login =
                    new LoginUser();

                login.Show();

                this.Hide();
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

        // =========================
        // LOGIN BUTTON
        // =========================
        private void btnLogin_Click(
            object sender,
            EventArgs e
        )
        {
            LoginUser login =
                new LoginUser();

            login.Show();

            this.Hide();
        }
    }
}