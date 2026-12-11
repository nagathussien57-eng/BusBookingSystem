using System;
using System.Windows.Forms;

namespace BusBookingSystem2
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            txtID.ForeColor = Color.Black;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string id = txtID.Text.Trim();
            if (DataStore.CheckLogin(id, "123", out User user))
            {
                if (user.IsAdmin)
                {
                    MessageBox.Show("Welcome Team: " + user.Name);
                    AdminForm f = new AdminForm();
                    f.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Welcome Student: " + user.Name);
                    StudentForm f = new StudentForm();
                    f.Show();
                    this.Hide();
                }
            }
            else
            {
                MessageBox.Show("Wrong ID - Try Team or 2024001");
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(120, 255, 255, 255)), e.ClipRectangle);
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtID_TextChanged(object sender, EventArgs e)
        {

        }
    }
}