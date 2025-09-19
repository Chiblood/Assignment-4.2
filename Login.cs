namespace Assignment_4._2
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void LogInBtn_Click(object sender, EventArgs e)
        {
            PasswordTextBox.UseSystemPasswordChar = true; // not the ideal method to hide password but works for now
            string username = UsernameTextBox.Text;
            string password = PasswordTextBox.Text;

            if (username == "Teacher" && password == "Admin")
            {
                MessageBox.Show("Login successful!");
                Dashboard dashboard = new Dashboard();
                // Open the main form for the teacher
                dashboard.Show();this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid username or password.");
            }
        }
    }
}
