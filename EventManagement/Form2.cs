using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace EventManagement
{
    public partial class Form2 : Form
    {
        SqlConnection conn = new SqlConnection(
            @"Data Source=.\SQLEXPRESS;
            Initial Catalog=event_database;
            Integrated Security=True;
            TrustServerCertificate=True"
        );

        int selectedId = 0;

        public Form2()
        {
            InitializeComponent();
        }

        void LoadData()
        {
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM events", conn);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }

        void ClearForm()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();

            dateTimePicker1.Value = DateTime.Now;
            dateTimePicker2.Value = DateTime.Now;

            selectedId = 0;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        // INSERT
        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO events(admin_id, name, description, date, place, time, location, price) " +
                    "VALUES(5, @name, @description, @date, @place, @time, @location, @price)", conn);

                cmd.Parameters.AddWithValue("@name", textBox1.Text);
                cmd.Parameters.AddWithValue("@description", textBox2.Text);
                cmd.Parameters.AddWithValue("@date", dateTimePicker1.Value.Date);
                cmd.Parameters.AddWithValue("@place", textBox3.Text);
                cmd.Parameters.AddWithValue("@time", dateTimePicker2.Value.TimeOfDay);
                cmd.Parameters.AddWithValue("@location", textBox4.Text);
                cmd.Parameters.AddWithValue("@price", textBox5.Text);

                cmd.ExecuteNonQuery();

                conn.Close();

                MessageBox.Show("Event added successfully");

                LoadData();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // UPDATE
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "UPDATE events SET " +
                    "name=@name, " +
                    "description=@description, " +
                    "date=@date, " +
                    "place=@place, " +
                    "time=@time, " +
                    "location=@location, " +
                    "price=@price " +
                    "WHERE id=@id", conn);

                cmd.Parameters.AddWithValue("@id", selectedId);
                cmd.Parameters.AddWithValue("@name", textBox1.Text);
                cmd.Parameters.AddWithValue("@description", textBox2.Text);
                cmd.Parameters.AddWithValue("@date", dateTimePicker1.Value.Date);
                cmd.Parameters.AddWithValue("@place", textBox3.Text);
                cmd.Parameters.AddWithValue("@time", dateTimePicker2.Value.TimeOfDay);
                cmd.Parameters.AddWithValue("@location", textBox4.Text);
                cmd.Parameters.AddWithValue("@price", textBox5.Text);

                cmd.ExecuteNonQuery();

                conn.Close();

                MessageBox.Show("Event updated successfully");

                LoadData();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // DELETE
        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM events WHERE id=@id", conn);

                cmd.Parameters.AddWithValue("@id", selectedId);

                cmd.ExecuteNonQuery();

                conn.Close();

                MessageBox.Show("Event deleted successfully");

                LoadData();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // CLICK DATAGRIDVIEW
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                selectedId = Convert.ToInt32(row.Cells["id"].Value);

                textBox1.Text = row.Cells["name"].Value.ToString();
                textBox2.Text = row.Cells["description"].Value.ToString();
                textBox3.Text = row.Cells["place"].Value.ToString();
                textBox4.Text = row.Cells["location"].Value.ToString();
                textBox5.Text = row.Cells["price"].Value.ToString();

                dateTimePicker1.Value =
                    Convert.ToDateTime(row.Cells["date"].Value);

                dateTimePicker2.Value =
                    DateTime.Today + (TimeSpan)row.Cells["time"].Value;
            }
        }
    }
}