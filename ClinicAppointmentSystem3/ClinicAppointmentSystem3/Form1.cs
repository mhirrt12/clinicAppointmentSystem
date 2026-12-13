
using System;
using System.Windows.Forms;
using ClinicAppointmentSystem3.Models;
using ClinicAppointmentSystem3.Services;

namespace ClinicAppointmentSystem3
{
    public partial class LoginForm : Form
    {
        private readonly ApiClient _apiClient = new();
        public LoginForm()
        {
            InitializeComponent();

            lblMessage.Text = "";
            lblMessage.Visible = false;
            btnLogin.Click += btnLogin_Click;
            btnRegister.Click += btnRegister_Click;
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private async void btnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            lblMessage.Text = "";
            lblMessage.Visible = false;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                ShowMessage("Please enter username and password.");
                return;
            }
            btnLogin.Enabled = false;
            try
            {
                var result = await _apiClient.LoginAsync(username, password);
                if (result == null)
                {
                    ShowMessage("Invalid username or password.");
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                if (!Enum.TryParse<UserRole>(result.Role, true, out var role))
                {
                    ShowMessage("Unknown user role.");
                    return;
                }

                User user = new User
                {
                    Id = result.UserId ?? 0,
                    FullName = result.FullName ?? "",
                    Username = username,
                    Role = role,
                    Token = result.Token ?? ""
                };

                MessageBox.Show( $"Welcome {user.FullName}!\nYour role is {user.Role}", "Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                using (DashboardForm dashboard = new DashboardForm(user))
                {
                    this.Hide();
                    dashboard.ShowDialog();
                    this.Show();
                }

                _apiClient.Logout();
                txtPassword.Clear();
                txtUsername.Focus();
            }
            catch (Exception ex)
            {
                ShowMessage("Unable to connect to the API: " + ex.Message);
            }
            finally
            {
                btnLogin.Enabled = true;
            }
        }

        private void btnRegister_Click(object? sender, EventArgs e)
        {
            PatientRegistrationForm registrationForm = new PatientRegistrationForm();
            registrationForm.ShowDialog();
        }

        private void ShowMessage(string message)
        {
            lblMessage.Text = message;
            lblMessage.Visible = true;
        }
    }
}
