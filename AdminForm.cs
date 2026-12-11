using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BusBookingSystem2
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
            LoadRoutes();
            this.Activated += (s, ev) => LoadRoutes();
        }
        private void LoadRoutes()
        {
            dgvRoutes.DataSource = null;
            dgvRoutes.DataSource = DataStore.Routes;
        }
        private void btnAddRoute_Click(object sender, EventArgs e)
        {
            if (txtFrom.Text == "" || txtTo.Text == "" || txtTime.Text == "" || txtSeats.Text == "")
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            DataStore.Routes.Add(new Route
            {
                From = txtFrom.Text,
                To = txtTo.Text,
                Time = txtTime.Text,
                TotalSeats = int.Parse(txtSeats.Text)
            });
            DataStore.SaveData();

            MessageBox.Show("Route Added Successfully");

            dgvRoutes.DataSource = null;
            dgvRoutes.DataSource = DataStore.Routes;

            txtFrom.Clear();
            txtTo.Clear();
            txtTime.Clear();
            txtSeats.Clear();
        }

        private void lblSeats_Click(object sender, EventArgs e)
        {

        }

        private void lblFrom_Click(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Close();
        }
    }
}
