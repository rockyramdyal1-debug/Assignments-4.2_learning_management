using Assignments_4._2_learning_management.Models;

namespace Assignments_4._2_learning_management
{
    public partial class Form1 : Form
    {
        private readonly Teacher _teacher = new Teacher();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string userId = txtUserId.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (_teacher.Validate(userId, password))
            {
                MainForm mainForm = new MainForm();
                mainForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid User Id or Password.", "Login Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
