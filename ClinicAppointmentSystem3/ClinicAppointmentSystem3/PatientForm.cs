
using ClinicAppointmentSystem3.Data;
using ClinicAppointmentSystem3.Models;
using ClinicAppointmentSystem3.Services;
using System;
using System.Linq;
using System.Windows.Forms;

namespace ClinicAppointmentSystem3
{
    public partial class PatientForm : Form
    {
        private int selectedPatientId = 0;
        private readonly User currentUser;
        private readonly ApiClient _apiClient = new();
        public PatientForm(User user)
        {
            InitializeComponent();

            currentUser = user;
            _apiClient.SetToken(currentUser.Token);
            LoadPatients();
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            btnSearch.Click += btnSearch_Click;
            dgvPatients.CellClick += dgvPatients_CellClick;
        }
        private List<PatientDto> patients = new();
        private async void LoadPatients()
        {
            try
            {
                patients = await _apiClient.GetPatientsAsync();
                DisplayPatients(patients);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load patients: " + ex.Message, "API Error", MessageBoxButtons.OK,  MessageBoxIcon.Error);
            }
        }

        private void DisplayPatients(List<PatientDto> list)
        {
            dgvPatients.AutoGenerateColumns = false;
            dgvPatients.DataSource = null;
            dgvPatients.DataSource = list;
        }
        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs(isCreating: true))
                return;

            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter username and password.");
                return;
            }

            var request = new CreatePatientRequest
            {
                FullName = txtFullName.Text.Trim(),
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text,
                Age = (int)numAge.Value,
                Gender = cmbGender.Text,
                Phone = txtPhone.Text.Trim(),
                Email = txtEmail.Text.Trim()
            };
            btnAdd.Enabled = false;
            try
            {
                string? error = await _apiClient.CreatePatientAsync(request);

                if (error != null)
                {
                    MessageBox.Show(error, "Patient Creation Failed");
                    return;
                }

                MessageBox.Show("Patient and login account created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                await ReloadPatientsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("API Error: " + ex.Message);
            }
            finally
            {
                btnAdd.Enabled = true;
            }
        }
        private void dgvPatients_CellClick( object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvPatients.Rows[e.RowIndex].DataBoundItem is not PatientDto patient)
                return;

            selectedPatientId = patient.Id;

            txtFullName.Text = patient.FullName;
            numAge.Value = Math.Clamp(patient.Age, (int)numAge.Minimum, (int)numAge.Maximum);
            cmbGender.Text = patient.Gender;
            txtPhone.Text = patient.Phone;
            txtEmail.Text = patient.Email;
            txtUsername.Clear();
            txtPassword.Clear();
        }
        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedPatientId == 0)
            {
                MessageBox.Show("Please select a patient first.");
                return;
            }

            if (!ValidateInputs())
                return;

            var request = new UpdatePatientRequest
            {
                FullName = txtFullName.Text.Trim(),
                Age = (int)numAge.Value,
                Gender = cmbGender.Text,
                Phone = txtPhone.Text.Trim(),
                Email = txtEmail.Text.Trim()
            };

            btnUpdate.Enabled = false;
            try
            {
                string? error = await _apiClient.UpdatePatientAsync(selectedPatientId, request);
                if (error != null)
                {
                    MessageBox.Show(error, "Update Failed");
                    return;
                }

                MessageBox.Show("Patient updated successfully!");

                ClearFields();
                await ReloadPatientsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("API Error: " + ex.Message);
            }
            finally
            {
                btnUpdate.Enabled = true;
            }
        }
        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedPatientId == 0)
            {
                MessageBox.Show("Please select a patient first.");
                return;
            }

            DialogResult result = MessageBox.Show( "Are you sure you want to delete this patient?","Confirm Delete", MessageBoxButtons.YesNo,MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;
            btnDelete.Enabled = false;
            try
            {
                string? error = await _apiClient.DeletePatientAsync(selectedPatientId);

                if (error != null)
                {
                    MessageBox.Show(error, "Delete Failed");
                    return;
                }
                MessageBox.Show("Patient deleted successfully!");
                ClearFields();
                await ReloadPatientsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("API Error: " + ex.Message);
            }
            finally
            {
                btnDelete.Enabled = true;
            }
        }
        private void btnSearch_Click(object? sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                DisplayPatients(patients);
                return;
            }
            var results = patients.Where(p =>
                p.FullName.Contains(keyword, StringComparison.OrdinalIgnoreCase) || p.Phone.Contains(keyword) || p.Email.Contains(keyword, StringComparison.OrdinalIgnoreCase)) .ToList();
            DisplayPatients(results);

            if (results.Count == 0)
            {
                MessageBox.Show("No matching patients found.");
            }
        }
        private bool ValidateInputs(bool isCreating = false)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Please enter the patient's full name.");
                txtFullName.Focus();
                return false;
            }

            if (numAge.Value < 1)
            {
                MessageBox.Show("Please enter a valid age.");
                numAge.Focus();
                return false;
            }

            if (cmbGender.SelectedIndex == -1)
            {
                MessageBox.Show("Please select gender.");
                cmbGender.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Please enter the phone number.");
                txtPhone.Focus();
                return false;
            }

            if (!System.Net.Mail.MailAddress.TryCreate(
                txtEmail.Text.Trim(), out _))
            {
                MessageBox.Show("Please enter a valid email address.");
                txtEmail.Focus();
                return false;
            }
            if (isCreating)
            {
                if (string.IsNullOrWhiteSpace(txtUsername.Text))
                {
                    MessageBox.Show("Please enter a username.");
                    txtUsername.Focus();
                    return false;
                }

                if (string.IsNullOrWhiteSpace(txtPassword.Text) ||
                    txtPassword.Text.Length < 8)
                {
                    MessageBox.Show( "Password must contain at least 8 characters.", "Invalid Password", MessageBoxButtons.OK,MessageBoxIcon.Warning);
                    txtPassword.Focus();
                    return false;
                }
            }

            return true;
        }
        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
            LoadPatients();
        }
        private void ClearFields()
        {
            selectedPatientId = 0;
            txtFullName.Clear();
            txtUsername.Clear();
            txtPassword.Clear();

            numAge.Value = 1;
            cmbGender.SelectedIndex = -1;

            txtPhone.Clear();
            txtEmail.Clear();
            txtSearch.Clear();

            dgvPatients.ClearSelection();
        }
        private async Task ReloadPatientsAsync()
        {
            patients = await _apiClient.GetPatientsAsync();
            DisplayPatients(patients);
        }
    }

}
