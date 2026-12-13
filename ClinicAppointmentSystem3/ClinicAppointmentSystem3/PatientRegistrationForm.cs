
using System;
using System.Windows.Forms;
using ClinicAppointmentSystem3.Services;

namespace ClinicAppointmentSystem3
{
    public partial class PatientRegistrationForm : Form
    {
        private readonly ApiClient _apiClient = new();
        public PatientRegistrationForm()
        {
            InitializeComponent();
            ConfigureForm();

            btnRegister.Click += btnRegister_Click;
            btnClear.Click += btnClear_Click;
            btnCancel.Click += btnCancel_Click;
        }
        private void ConfigureForm()
        {
            cmbGender.Items.Clear();
            cmbGender.Items.AddRange(new object[] { "Male", "Female", "Other" });

            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            numAge.Minimum = 1;
            numAge.Maximum = 120;
            numAge.Value = 18;
            txtPassword.UseSystemPasswordChar = true;
            txtConfirmPassword.UseSystemPasswordChar = true;
        }

        private async void btnRegister_Click(object? sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;
            string phone = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword) || string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(email) ||
                cmbGender.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            if (fullName.Length < 3)
            {
                MessageBox.Show("Full name must contain at least 3 characters.");
                return;
            }

            if (username.Length < 4)
            {
                MessageBox.Show("Username must contain at least 4 characters.");
                return;
            }

            if (password.Length < 8)
            {
                MessageBox.Show("Password must contain at least 8 characters.");
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }

            if (!email.Contains("@") || !email.Contains(".") || email.StartsWith("@") || email.EndsWith("@"))
            {
                MessageBox.Show("Please enter a valid email address.");
                return;
            }

            if (phone.Length < 9)
            {
                MessageBox.Show("Please enter a valid phone number.");
                return;
            }

            if (cmbGender.SelectedItem is not string gender)
            {
                MessageBox.Show("Please select a gender.");
                return;
            }

            btnRegister.Enabled = false;

            try
            {
                string? error = await _apiClient.RegisterPatientAsync(fullName,username,password, (int)numAge.Value, gender, phone,email);

                if (error != null)
                {
                    MessageBox.Show( error,"Registration Failed", MessageBoxButtons.OK,MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Registration completed successfully! You can now log in.", "Registration Successful",  MessageBoxButtons.OK,MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to connect to the API: " + ex.Message,"Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnRegister.Enabled = true;
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }
        private void btnCancel_Click(object? sender, EventArgs e)
        {
            this.Close();
        }
        private void ClearFields()
        {
            txtFullName.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            txtConfirmPassword.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            numAge.Value = 18;
            cmbGender.SelectedIndex = -1;
            txtFullName.Focus();
        }
    }
}
