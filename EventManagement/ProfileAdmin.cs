using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace EventManagement
{
    public partial class ProfileAdmin : Form
    {
        private SqlConnection conn = new SqlConnection(
            @"Data Source=.\SQLEXPRESS;
              Initial Catalog=event_database;
              Integrated Security=True"
        );

        public ProfileAdmin()
        {
            InitializeComponent();

            LoadProfile();
            LoadStatistics();
            LoadBirthdayEvent();
            LoadEventPhotos();
            LoadActivities();
        }

        // =========================
        // LOAD PROFILE
        // =========================
        private void LoadProfile()
        {
            // Sementara hardcode dulu
            lblName.Text = "Cheguevaran";
            lblRole.Text = "UI/UX Designer";

            // Kalau punya foto:
            // pictureBoxProfile.Image = Image.FromFile("profile.jpg");
        }

        // =========================
        // LOAD STATISTICS
        // =========================
        private void LoadStatistics()
        {
            lblCreateEvent.Text = "10";
            lblFollowing.Text = "9";
            lblFollowers.Text = "90";
        }

        // =========================
        // LOAD BIRTHDAY EVENT
        // =========================
        private void LoadBirthdayEvent()
        {
            lblBirthdayTitle.Text = "Birthday Event";
            lblBirthdayDate.Text = "16th Nov, 2022";
            lblBirthdayDesc.Text =
                "Something that happens or is regarded as happening, especially one of importance.";
        }

        // =========================
        // LOAD EVENT PHOTOS
        // =========================
        private void LoadEventPhotos()
        {
            flowLayoutPanelPhotos.Controls.Clear();

            for (int i = 1; i <= 4; i++)
            {
                PictureBox pic = new PictureBox();
                pic.Width = 180;
                pic.Height = 100;
                pic.Margin = new Padding(5);
                pic.SizeMode = PictureBoxSizeMode.StretchImage;
                pic.BorderStyle = BorderStyle.FixedSingle;
                pic.BackColor = Color.LightGray;

                // Jika punya gambar:
                // pic.Image = Image.FromFile($"event{i}.jpg");

                flowLayoutPanelPhotos.Controls.Add(pic);
            }
        }

        // =========================
        // LOAD ACTIVITIES
        // =========================
        private void LoadActivities()
        {
            flowLayoutPanelActivity.Controls.Clear();

            for (int i = 1; i <= 3; i++)
            {
                PictureBox pic = new PictureBox();
                pic.Width = 80;
                pic.Height = 80;
                pic.Margin = new Padding(5);
                pic.SizeMode = PictureBoxSizeMode.StretchImage;
                pic.BorderStyle = BorderStyle.FixedSingle;
                pic.BackColor = Color.LightGray;
 
                flowLayoutPanelActivity.Controls.Add(pic);
            }
        }
    }
}