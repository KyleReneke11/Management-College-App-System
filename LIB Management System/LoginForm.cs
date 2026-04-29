using System;
using System.Windows.Forms;

namespace LIB_Management_System
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // Simple validation - replace with your actual authentication logic
            if (ValidateCredentials(username, password))
            {
                // Login successful - open main form
                Form1 mainForm = new Form1();
                mainForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid username or password!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtUsername.Focus();
            }
        }

        private bool ValidateCredentials(string username, string password)
        {
            // TODO: Replace with actual database validation or authentication service
            // For now, using simple hardcoded credentials
            return username == "admin" && password == "admin123";
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void LoginForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow Enter key to login
            if (e.KeyChar == (char)Keys.Return)
            {
                btnLogin_Click(null, null);
                e.Handled = true;
            }
        }
    }
}
