
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ClinicAppointmentSystem3.Models;
using ClinicAppointmentSystem3.Services;
using System.Threading.Tasks;

namespace ClinicAppointmentSystem3
{
    public partial class AppointmentForm : Form
    {
        private readonly User currentUser;
        private readonly ApiClient _apiClient = new();
        private List<AppointmentDto> appointments = new();
        private int selectedAppointmentId = 0;
        public AppointmentForm(User user)
        {
            InitializeComponent();

            currentUser = user;
            _apiClient.SetToken(currentUser.Token);

            ConfigureRole();
            ConfigureDataGridView();
            btnBook.Visible = false;

            btnApprove.Click += btnApprove_Click;
            btnReject.Click += btnReject_Click;
            btnCancel.Click += btnCancel_Click;
            btnComplete.Click += btnComplete_Click;
            btnClear.Click += btnClear_Click;
            btnSearch.Click += btnSearch_Click;

            btnReschedule.Visible =
            currentUser.Role == UserRole.Patient ||
            currentUser.Role == UserRole.Staff;

            btnReschedule.Click += btnReschedule_Click;

            dgvAppointments.CellClick += dgvAppointments_CellClick;

            LoadAppointments();

            if (currentUser.Role == UserRole.Staff)
            {
                _ = LoadStaffComboBoxesAsync();
            }
        }
        private void ConfigureRole()
        {
            btnApprove.Visible = currentUser.Role == UserRole.Staff;
            btnReject.Visible = currentUser.Role == UserRole.Staff;

            btnCancel.Visible = currentUser.Role == UserRole.Patient ||currentUser.Role == UserRole.Staff;

            btnComplete.Visible = currentUser.Role == UserRole.Doctor;

            lblPatient.Visible = currentUser.Role == UserRole.Staff;
            cmbPatient.Visible = currentUser.Role == UserRole.Staff;

            lblDoctor.Visible = currentUser.Role == UserRole.Staff;
            cmbDoctor.Visible = currentUser.Role == UserRole.Staff;

            if (currentUser.Role == UserRole.Patient)
            {
                lblTitle.Text = "My Appointments";
                txtReason.ReadOnly = true;
            }
            else if (currentUser.Role == UserRole.Staff)
            {
                lblTitle.Text = "Staff - Appointment Management";
            }
            else if (currentUser.Role == UserRole.Doctor)
            {
                lblTitle.Text = "Doctor - Assigned Appointments";
            }
        }

        private async Task LoadStaffComboBoxesAsync()
        {
            if (currentUser.Role != UserRole.Staff)
                return;

            try
            {
                var patients = await _apiClient.GetAllPatientsAsync();
                var doctors = await _apiClient.GetAllDoctorsAsync();

                cmbPatient.DataSource = patients;
                cmbPatient.DisplayMember = "FullName";
                cmbPatient.ValueMember = "Id";
                cmbPatient.SelectedIndex = -1;

                cmbDoctor.DataSource = doctors;
                cmbDoctor.DisplayMember = "FullName";
                cmbDoctor.ValueMember = "UserId";
                cmbDoctor.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load patients and doctors.\n\n" + ex.Message,
                    "API Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void LoadAppointments()
        {
            try
            {
                dgvAppointments.DataSource = null;

                if (currentUser.Role == UserRole.Patient)
                {
                    appointments =
                        await _apiClient.GetMyAppointmentsAsync();
                }
                else if (currentUser.Role == UserRole.Doctor)
                {
                    appointments =
                        await _apiClient.GetDoctorAppointmentsAsync();
                }
                else if (currentUser.Role == UserRole.Staff)
                {
                    appointments =
                        await _apiClient.GetAllAppointmentsAsync();
                }

                DisplayAppointments(appointments);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load appointments from API.\n\n" + ex.Message,
                    "API Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void DisplayAppointments(List<AppointmentDto> data)
        {
            dgvAppointments.DataSource = null;

            dgvAppointments.DataSource = data.Select(a => new{ a.Id, a.PatientId,  a.PatientName, a.DoctorUserId,a.DoctorName, a.AppointmentDate,a.Reason, a.Status
            }).ToList();

            ConfigureDataGridView();
        }
        private void ConfigureDataGridView()
        {
            dgvAppointments.ReadOnly = true;
            dgvAppointments.AllowUserToAddRows = false;
            dgvAppointments.AllowUserToDeleteRows = false;
            dgvAppointments.MultiSelect = false;

            dgvAppointments.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvAppointments.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvAppointments.RowHeadersVisible = false;
            dgvAppointments.AllowUserToResizeRows = false;
        }

        private void dgvAppointments_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            selectedAppointmentId = Convert.ToInt32( dgvAppointments.Rows[e.RowIndex].Cells["Id"].Value );

            var appointment = appointments.FirstOrDefault(  a => a.Id == selectedAppointmentId );

            if (appointment == null)
                return;

            dtpAppointmentDate.Value = appointment.AppointmentDate;
            txtReason.Text = appointment.Reason;

            if (currentUser.Role == UserRole.Staff)
            {
                cmbPatient.SelectedValue = appointment.PatientId;
                cmbDoctor.SelectedValue = appointment.DoctorUserId;
            }
        }
        private AppointmentDto? GetSelectedAppointment()
        {
            if (selectedAppointmentId == 0)
            {
                MessageBox.Show("Please select an appointment first.");
                return null;
            }

            var appointment = appointments.FirstOrDefault( a => a.Id == selectedAppointmentId );

            if (appointment == null)
            {
                MessageBox.Show("Appointment not found.");
                return null;
            }

            return appointment;
        }
        private async void btnApprove_Click(object? sender, EventArgs e)
        {
            if (currentUser.Role != UserRole.Staff)
                return;

            var appointment = GetSelectedAppointment();
            if (appointment == null) return;

            if (appointment.Status != "Pending")
            {
                MessageBox.Show("Only pending appointments can be approved.");
                return;
            }

            await UpdateStatus("Approved");
        }

        private async void btnReject_Click(object? sender, EventArgs e)
        {
            if (currentUser.Role != UserRole.Staff)
                return;

            var appointment = GetSelectedAppointment();
            if (appointment == null) return;

            if (appointment.Status != "Pending")
            {
                MessageBox.Show("Only pending appointments can be rejected.");
                return;
            }

            await UpdateStatus("Rejected");
        }
        private async void btnComplete_Click(object? sender, EventArgs e)
        {
            if (currentUser.Role != UserRole.Doctor)
                return;

            var appointment = GetSelectedAppointment();
            if (appointment == null) return;

            if (appointment.Status != "Approved")
            {
                MessageBox.Show("Only approved appointments can be completed.");
                return;
            }

            await UpdateStatus("Completed");
        }

        private async Task UpdateStatus(string status)
        {
            try
            {
                string? error = await _apiClient.UpdateAppointmentStatusAsync(selectedAppointmentId, status );

                if (error != null)
                {
                    MessageBox.Show(error, "Update Failed");
                    return;
                }

                MessageBox.Show(
                    $"Appointment {status.ToLower()} successfully!"
                );

                ClearFields();
                await ReloadAppointments();
            }
            catch (Exception ex)
            {
                MessageBox.Show("API Error: " + ex.Message);
            }
        }
        private async void btnCancel_Click(object? sender, EventArgs e)
        {
            if (currentUser.Role != UserRole.Patient && currentUser.Role != UserRole.Staff)
                return;

            var appointment = GetSelectedAppointment();
            if (appointment == null) return;

            if (appointment.Status == "Cancelled" || appointment.Status == "Completed" || appointment.Status == "Rejected")
            {
                MessageBox.Show("This appointment cannot be cancelled.");
                return;
            }

            if (currentUser.Role == UserRole.Patient &&
                appointment.Status != "Pending")
            {
                MessageBox.Show("You can only cancel pending appointments.");
                return;
            }

            var result = MessageBox.Show( "Are you sure you want to cancel this appointment?", "Confirm Cancellation",MessageBoxButtons.YesNo, MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
                return;

            try
            {
                string? error;

                if (currentUser.Role == UserRole.Staff)
                {
                    error = await _apiClient.CancelAppointmentByStaffAsync(
                        selectedAppointmentId
                    );
                }
                else
                {
                    error = await _apiClient.CancelAppointmentAsync(
                        selectedAppointmentId
                    );
                }

                if (error != null)
                {
                    MessageBox.Show(error, "Cancellation Failed");
                    return;
                }

                MessageBox.Show("Appointment cancelled successfully!");

                ClearFields();
                await ReloadAppointments();
            }
            catch (Exception ex)
            {
                MessageBox.Show("API Error: " + ex.Message);
            }
        }
        private async void btnReschedule_Click(object? sender, EventArgs e)
        {
            if (currentUser.Role != UserRole.Patient &&  currentUser.Role != UserRole.Staff)
                return;

            var appointment = GetSelectedAppointment();
            if (appointment == null)
                return;

            if (appointment.Status != "Pending" && appointment.Status != "Approved")
            {
                MessageBox.Show( "Only pending or approved appointments can be rescheduled.", "Rescheduling Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning
                );
                return;
            }

            DateTime newDate = dtpAppointmentDate.Value;

            if (newDate <= DateTime.Now)
            {
                MessageBox.Show("Please select a future date and time.");
                return;
            }

            if (newDate == appointment.AppointmentDate)
            {
                MessageBox.Show("Please select a different appointment date and time.");
                return;
            }

            var confirmation = MessageBox.Show( $"Reschedule appointment #{appointment.Id} to:\n\n" + $"{newDate:dddd, dd MMMM yyyy hh:mm tt}?","Confirm Rescheduling", MessageBoxButtons.YesNo,MessageBoxIcon.Question
            );

            if (confirmation != DialogResult.Yes)
                return;

            try
            {
                string? error;

                if (currentUser.Role == UserRole.Staff)
                {
                    error = await _apiClient.RescheduleAppointmentByStaffAsync( selectedAppointmentId, newDate);
                }
                else
                {
                    error = await _apiClient.RescheduleAppointmentByPatientAsync( selectedAppointmentId, newDate);
                }

                if (error != null)
                {
                    MessageBox.Show(  error,"Rescheduling Failed",MessageBoxButtons.OK, MessageBoxIcon.Warning );
                    return;
                }

                MessageBox.Show( "Appointment rescheduled successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearFields();
                await ReloadAppointments();
            }
            catch (Exception ex)
            {
                MessageBox.Show("API Error: " + ex.Message, "Error",MessageBoxButtons.OK, MessageBoxIcon.Error );
            }
        }
        private void btnSearch_Click(object? sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();

            var results = appointments.Where(a =>
                a.PatientName.Contains( keyword, StringComparison.OrdinalIgnoreCase ) ||
                a.DoctorName.Contains(keyword, StringComparison.OrdinalIgnoreCase ) ||
                a.Reason.Contains(keyword, StringComparison.OrdinalIgnoreCase ) ||
                a.Status.Contains( keyword, StringComparison.OrdinalIgnoreCase ) ).ToList();

            DisplayAppointments(results);

            if (results.Count == 0)
                MessageBox.Show("No matching appointments found.");
        }

        private async Task ReloadAppointments()
        {
            if (currentUser.Role == UserRole.Patient)
                appointments = await _apiClient.GetMyAppointmentsAsync();

            else if (currentUser.Role == UserRole.Doctor)
                appointments = await _apiClient.GetDoctorAppointmentsAsync();

            else if (currentUser.Role == UserRole.Staff)
                appointments = await _apiClient.GetAllAppointmentsAsync();

            DisplayAppointments(appointments);
        }
        private async void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
            await ReloadAppointments();
        }
        private void ClearFields()
        {
            selectedAppointmentId = 0;
            txtReason.Clear();
            dgvAppointments.ClearSelection();

            if (currentUser.Role != UserRole.Patient)
                dtpAppointmentDate.Value = DateTime.Now.AddDays(1);
        }
    }
}
