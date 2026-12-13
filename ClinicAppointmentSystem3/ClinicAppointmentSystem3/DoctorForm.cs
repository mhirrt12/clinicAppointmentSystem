
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ClinicAppointmentSystem3.Models;
using ClinicAppointmentSystem3.Services;

namespace ClinicAppointmentSystem3
{
    public partial class DoctorForm : Form
    {
        private readonly User currentUser;
        private readonly ApiClient _apiClient = new();
        private DoctorDto? selectedDoctor;
        private List<DoctorDto> doctors = new();
        public DoctorForm(User user)
        {
            InitializeComponent();

            currentUser = user;
            _apiClient.SetToken(currentUser.Token);

            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            btnSearch.Click += btnSearch_Click;

            btnCreateAccount.Enabled = false;
            btnCreateAccount.Visible = false;
            dgvDoctors.CellClick += dgvDoctors_CellClick;

            ConfigureForm();
            LoadDoctors();
        }

        private void ConfigureForm()
        {
            cmbGender.Items.Clear();
            cmbGender.Items.Add("Male");
            cmbGender.Items.Add("Female");
            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;

            dgvDoctors.ReadOnly = true;
            dgvDoctors.AllowUserToAddRows = false;
            dgvDoctors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDoctors.MultiSelect = false;
            dgvDoctors.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private async void LoadDoctors()
        {
            try
            {
                doctors = await _apiClient.GetDoctorsAsync() ?? new List<DoctorDto>();
                DisplayDoctors(doctors);
            }
            catch (Exception ex)
            {
                MessageBox.Show( "Unable to load doctors: " + ex.Message, "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayDoctors(List<DoctorDto> list)
        {
            dgvDoctors.DataSource = null;
            dgvDoctors.DataSource = list.Select(d => new  { d.Id, d.UserId,d.FullName,d.Specialization, d.Gender, d.Phone,d.Email }).ToList();

            if (dgvDoctors.Columns["UserId"] != null)
                dgvDoctors.Columns["UserId"].Visible = false;
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtSpecialization.Text) || string.IsNullOrWhiteSpace(txtPhone.Text) ||string.IsNullOrWhiteSpace(txtEmail.Text) ||
                cmbGender.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill in all doctor information.","Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!System.Net.Mail.MailAddress.TryCreate( txtEmail.Text.Trim(), out _))
            {
                MessageBox.Show("Please enter a valid email address.");
                return false;
            }
            return true;
        }
        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;
            using var credentials = new DoctorCredentialsForm();
            if (credentials.ShowDialog(this) != DialogResult.OK)
                return;

            var request = new CreateDoctorRequest
            {
                FullName = txtFullName.Text.Trim(),
                Username = credentials.DoctorUsername,
                Password = credentials.DoctorPassword,
                Specialization = txtSpecialization.Text.Trim(),
                Gender = cmbGender.Text,
                Phone = txtPhone.Text.Trim(),
                Email = txtEmail.Text.Trim()
            };

            btnAdd.Enabled = false;

            try
            {
                string? error =
                    await _apiClient.CreateDoctorAsync(request);

                if (error != null)
                { 
                    MessageBox.Show( error, "Doctor Creation Failed",  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show( "Doctor and login account created successfully!","Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                await ReloadDoctorsAsync();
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

        private void dgvDoctors_CellClick( object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            int id = Convert.ToInt32( dgvDoctors.Rows[e.RowIndex].Cells["Id"].Value);
            selectedDoctor = doctors.FirstOrDefault(d => d.Id == id);
            if (selectedDoctor == null)
                return;
            txtFullName.Text = selectedDoctor.FullName;
            txtSpecialization.Text = selectedDoctor.Specialization;
            txtPhone.Text = selectedDoctor.Phone;
            txtEmail.Text = selectedDoctor.Email;
            cmbGender.Text = selectedDoctor.Gender;
        }
        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedDoctor == null)
            {
                MessageBox.Show("Please select a doctor first.");
                return;
            }

            if (!ValidateInputs())
                return;

            var request = new UpdateDoctorRequest  { FullName = txtFullName.Text.Trim(), Specialization = txtSpecialization.Text.Trim(),  Phone = txtPhone.Text.Trim(),Email = txtEmail.Text.Trim(),Gender = cmbGender.Text  };

            btnUpdate.Enabled = false;
            try
            {
                string? error = await _apiClient.UpdateDoctorAsync(selectedDoctor.Id, request);
                if (error != null)
                {
                    MessageBox.Show(error, "Update Failed");
                    return;
                }

                MessageBox.Show("Doctor updated successfully!");
                ClearFields();
                await ReloadDoctorsAsync();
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
            if (selectedDoctor == null)
            {
                MessageBox.Show("Please select a doctor first.");
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this doctor?", "Confirm Delete", MessageBoxButtons.YesNo,  MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;
            btnDelete.Enabled = false;
            try
            {
                string? error = await _apiClient.DeleteDoctorAsync(selectedDoctor.Id);

                if (error != null)
                {
                    MessageBox.Show(error, "Delete Failed");
                    return;
                }

                MessageBox.Show("Doctor deleted successfully!");

                ClearFields();
                await ReloadDoctorsAsync();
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

            var results = doctors.Where(d => d.FullName.Contains( keyword, StringComparison.OrdinalIgnoreCase) ||
                d.Specialization.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                d.Email.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();

            DisplayDoctors(results);
        }
        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
            DisplayDoctors(doctors);
        }

        private async Task ReloadDoctorsAsync()
        {
            doctors = await _apiClient.GetDoctorsAsync() ?? new List<DoctorDto>();
            DisplayDoctors(doctors);
        }

        private void ClearFields()
        {
            txtFullName.Clear();
            txtSpecialization.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtSearch.Clear();

            cmbGender.SelectedIndex = -1;
            selectedDoctor = null;

            dgvDoctors.ClearSelection();
        }
    }
}
