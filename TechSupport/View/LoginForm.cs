using TechSupport.Controller;
using TechSupport.View;

namespace TechSupport
{
    /// <summary>
    /// Represents the login form.
    /// </summary>
    /// <seealso cref="System.Windows.Forms.Form" />
    public partial class LoginForm : Form
    {
        private readonly LoginController _loginController;
        /// <summary>
        /// Initializes a new instance of the a LoginForm.
        /// </summary>
        public LoginForm()
        {
            InitializeComponent();

            _loginController = new LoginController(AppConfig.ConnectionString);
        }

        /// <summary>
        /// Clears the error message.
        /// </summary>
        private void ClearErrorMessage()
        {
            errorMessageLabel.Text = string.Empty;
        }

        /// <summary>
        /// Handles the TextChanged event of the passwordTextBox control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void PasswordTextBox_TextChanged(object sender, EventArgs e)
        {
            ClearErrorMessage();
        }


        /// <summary>
        /// Handles the TextChanged event of the usernameTextBox control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void UsernameTextBox_TextChanged(object sender, EventArgs e)
        {
            ClearErrorMessage();
        }


        /// <summary>
        /// Handles login button click and validates credentials.
        /// </summary>
        private void loginButton_Click(object sender, EventArgs e)
        {
            string username = usernameTextBox.Text.Trim();
            string password = passwordTextBox.Text;

            bool authenticated = _loginController.Authenticate(username, password);

            if (authenticated)
            {
                this.Hide();
                var dashboard = new MainDashboard();
                dashboard.Show();
            }
            else
            {
                MessageBox.Show(
                    "Invalid username or password.",
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}

