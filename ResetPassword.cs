using Digital_Shop_Software.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Digital_Shop_Software
{
    public partial class ResetPassword : Form
    {
        // Creating objects and instance
        public static ResetPassword r_pass = null!;
        User user = new User();
        ToolTip toolTip = new ToolTip();
        // Variables 
        bool rb_button = false;
        public ResetPassword()
        {
            InitializeComponent();
            r_pass = this;
        }

        // Showing hint upon mouse hover whee username is inserted
        private void Hint_MouseHover(object sender, EventArgs e)
        {
            string username = Username.Text;

            UserService userService = Program.ServiceProvider.GetRequiredService<UserService>();

            string? securityQuestion = userService.GetSecurityQuestion(username);

            if (username.Length == 0 || securityQuestion == null)
            {
                toolTip.SetToolTip(
                    Hint,
                    "Please insert a correct username for the hint to be displayed!");
            }
            else
            {
                toolTip.SetToolTip(Hint, securityQuestion);
            }
        }

        private void Hint_MouseLeave(object sender, EventArgs e)
        {
            toolTip.RemoveAll();
        }

        // Validating credentials in order to change the password
        private void ResetButton_Click(object sender, EventArgs e)
        {
            rb_button = true;
            string username = Username.Text;
            string sq_answer = SQAnswer.Text;
            string new_pass = New_pass.Text;
            string new_pass_conf = New_pass_conf.Text;
            user.ResetPassUsername(username, sq_answer, new_pass, new_pass_conf);
        }

        // Closing form upon pressing Cancel button
        private void CancelButton_Click(object sender, EventArgs e)
        {
            this.Close();
            Login.login.BringToFront();
        }

        // When the form closes from different reasons a confirmation window will appear or not
        private void ResetPassword_FormClosing_1(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing && rb_button == true)
            {
                e.Cancel = false;
                Login.login.Show();
                rb_button = false;
            }
            else
            {
                DialogResult dialog_res = MessageBox.Show("Are you sure you want to exit?", "Exit", MessageBoxButtons.YesNo);
                if (dialog_res == DialogResult.No)
                {
                    e.Cancel = true;
                }
                else
                {
                    e.Cancel = false;
                    Login.login.Show();
                }
            }
        }
    }
}
