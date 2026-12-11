using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BusBookingSystem2
{
    public partial class StudentForm : Form
    {
        private int seatNo = 0;  // <-- زودي السطر ده هنا
        public StudentForm()
        {
            InitializeComponent();
        }

        private void btnBook_Click(object sender, EventArgs e)
        {
            if (cmbRoute.SelectedIndex == -1)
            {
                lblStatus.Text = "Please Select Route First";
                return;
            }

            if (cmbSeat.SelectedIndex == -1)
            {
                lblStatus.Text = "Please Select Seat First";
                return;
            }

            seatNo = Convert.ToInt32(cmbSeat.SelectedItem);
            lblStatus.Text = "Seat " + seatNo + " Booked Successfully for " + cmbRoute.Text;
            dgvRoutes.DataSource = null;
            dgvRoutes.DataSource = DataStore.Routes;
            DataStore.SaveData();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "Booking Cancelled";
        }

        private void cmbRoute_SelectedIndexChanged(object sender, EventArgs e)
        {

            seatNo = 0;
            lblStatus.Text = "Select a Seat for " + cmbRoute.Text;

            cmbSeat.Items.Clear();
            for (int i = 1; i <= 20; i++)
            {
                cmbSeat.Items.Add(i);
            }
        }
        private void StudentForm_Load(object sender, EventArgs e)
        {
            cmbRoute.Items.Clear();
            foreach (var r in DataStore.Routes)
            {
                cmbRoute.Items.Add(r.From + " -> " + r.To + " " + r.Time);
            }
            dgvRoutes.DataSource = null;
            dgvRoutes.DataSource = DataStore.Routes;
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblStatus_Click(object sender, EventArgs e)
        {

        }
    }
}
