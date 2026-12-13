
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ClinicAppointmentSystem3.Models;
using ClinicAppointmentSystem3.Services;

namespace ClinicAppointmentSystem3
{
    public partial class AvailableDoctorsForm : Form
    {
        private readonly User currentUser;
        private readonly ApiClient _apiClient = new();
        private List<DoctorDto> availableDoctors = new();
        public AvailableDoctorsForm(User user)
        {
            InitializeComponent();

            currentUser = user;
            _apiClient.SetToken(currentUser.Token);

            WindowState = FormWindowState.Maximized;
            dtpAppointmentDate.Format = DateTimePickerFormat.Custom;
            dtpAppointmentDate.CustomFormat = "dd/MM/yyyy hh:mm tt";
            dtpAppointmentDate.ShowUpDown = true;
            dtpAppointmentDate.MinDate = DateTime.Now;
            dtpAppointmentDate.Value = DateTime.Now.AddDays(1)
                .Date.AddHours(9);

            dgvDoctors.ReadOnly = true;
            dgvDoctors.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;
            dgvDoctors.MultiSelect = false;
            dgvDoctors.AutoGenerateColumns = true;
            dgvDoctors.AllowUserToAddRows = false;

            btnSearch.Click += btnSearch_Click;
            btnBook.Click += btnBook_Click;
            btnClose.Click += btnClose_Click;
        }
        private async void btnSearch_Click(object? sender, EventArgs e)
        {
            DateTime selectedDate = dtpAppointmentDate.Value;

            if (selectedDate <= DateTime.Now)
            {
                MessageBox.Show("Please select a future date and time.");
                return;
            }
            try
            {
                btnSearch.Enabled = false;
                availableDoctors = await _apiClient.GetAvailableDoctorsAsync(selectedDate);

                dgvDoctors.DataSource = null;
                dgvDoctors.DataSource = availableDoctors;

                if (dgvDoctors.Columns["Id"] != null)
                    dgvDoctors.Columns["Id"].Visible = false;

                if (dgvDoctors.Columns["UserId"] != null)
                    dgvDoctors.Columns["UserId"].Visible = false;

                MessageBox.Show( availableDoctors.Count == 0 ? "No doctors are available at this date and time.": $"{availableDoctors.Count} available doctor(s) found.");
            }
            catch (Exception ex)
            {
                MessageBox.Show( "Could not search available doctors.\n\n" + ex.Message, "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSearch.Enabled = true;
            }
        }
        private async void btnBook_Click(object? sender, EventArgs e)
        {
            if (currentUser.Role != UserRole.Patient)
            {
                MessageBox.Show("Only patients can book appointments.");
                return;
            }
            if (dgvDoctors.CurrentRow == null)
            {
                MessageBox.Show("Please select an available doctor.");
                return;
            }
            int doctorUserId = Convert.ToInt32(
                dgvDoctors.CurrentRow.Cells["UserId"].Value);

            DoctorDto? doctor = availableDoctors.FirstOrDefault(
                d => d.UserId == doctorUserId );

            if (doctor == null)
            {
                MessageBox.Show("Please search and select a doctor first.");
                return;
            }
            DateTime appointmentDate = dtpAppointmentDate.Value;
            if (appointmentDate <= DateTime.Now)
            {
                MessageBox.Show("Please select a future date and time.");
                return;
            }

            string reason = Microsoft.VisualBasic.Interaction.InputBox( "Please enter the reason for your appointment:", "Appointment Reason","").Trim();

            if (string.IsNullOrWhiteSpace(reason))
            {
                MessageBox.Show("Appointment reason is required.");
                return;
            }

            try
            {
                btnBook.Enabled = false;
                string? error = await _apiClient.CreateAppointmentAsync( doctor.UserId, appointmentDate, reason );
                if (error != null)
                {
                    MessageBox.Show( "Appointment booking failed.\n\n" + error, "Booking Failed",MessageBoxButtons.OK,  MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show($"Appointment booked successfully!\n\n" +$"Doctor: {doctor.FullName}\n" + $"Date: {appointmentDate:dd/MM/yyyy}\n" +$"Time: {appointmentDate:hh:mm tt}\n" + $"Status: Pending approval.", "Booking Successful", MessageBoxButtons.OK,  MessageBoxIcon.Information);
                availableDoctors.Clear();
                dgvDoctors.DataSource = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show( "Could not book appointment.\n\n" + ex.Message, "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error );
            }
            finally
            {
                btnBook.Enabled = true;
            }
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
