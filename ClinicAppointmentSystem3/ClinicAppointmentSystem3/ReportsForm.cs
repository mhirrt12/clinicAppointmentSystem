
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClinicAppointmentSystem3.Models;
using ClinicAppointmentSystem3.Services;

namespace ClinicAppointmentSystem3
{
    public partial class ReportsForm : Form
    {
        private readonly ApiClient _apiClient;
        private List<AppointmentDto> _appointments = new();
        public ReportsForm(User currentUser)
        {
            InitializeComponent();

            _apiClient = new ApiClient();
            _apiClient.SetToken(currentUser.Token);

            ConfigureGrid();
            LoadStatusFilter();

            btnSearch.Click += btnSearch_Click;
            btnRefresh.Click += btnRefresh_Click;

            LoadReportDataAsync();
        }

        private void ConfigureGrid()
        {
            dgvReports.AutoGenerateColumns = true;
            dgvReports.ReadOnly = true;
            dgvReports.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReports.MultiSelect = false;
            dgvReports.AllowUserToAddRows = false;
            dgvReports.AllowUserToDeleteRows = false;
            dgvReports.RowHeadersVisible = false;
            dgvReports.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadStatusFilter()
        {
            cmbStatusFilter.Items.Clear();
            cmbStatusFilter.Items.Add("All");
            cmbStatusFilter.Items.AddRange( Enum.GetNames(typeof(AppointmentStatus)) );
            cmbStatusFilter.SelectedIndex = 0;
        }

        private async void LoadReportDataAsync()
        {
            try
            {
                btnRefresh.Enabled = false;
                btnSearch.Enabled = false;
                var patientsTask = _apiClient.GetPatientsAsync();
                var doctorsTask = _apiClient.GetDoctorsAsync();
                var appointmentsTask = _apiClient.GetAllAppointmentsAsync();

                await Task.WhenAll(patientsTask, doctorsTask,appointmentsTask );
                var patients = await patientsTask;
                var doctors = await doctorsTask;

                _appointments = await appointmentsTask;
                lblPatientsCount.Text = patients.Count.ToString();

                lblDoctorsCount.Text = (doctors?.Count ?? 0).ToString();

                lblAppointmentsCount.Text = _appointments.Count.ToString();

                lblPendingCount.Text = CountByStatus("Pending").ToString();

                lblApproved.Text = "Approved: " + CountByStatus("Approved");

                lblRejected.Text = "Rejected: " + CountByStatus("Rejected");

                lblCompleted.Text = "Completed: " + CountByStatus("Completed");

                lblCancelled.Text ="Cancelled: " + CountByStatus("Cancelled");

                DisplayAppointments(_appointments);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load reports.\n\n" + ex.Message,"Reports Error", MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
            finally
            {
                btnRefresh.Enabled = true;
                btnSearch.Enabled = true;
            }
        }

        private int CountByStatus(string status)
        {
            return _appointments.Count(a => string.Equals( a.Status, status, StringComparison.OrdinalIgnoreCase));
        }

        private void DisplayAppointments(
            List<AppointmentDto> appointments)
        {
            var reportData = appointments
                .Select(a => new { a.Id, Patient = a.PatientName, Doctor = a.DoctorName, Date = a.AppointmentDate.ToString( "dd/MM/yyyy hh:mm tt"),
                    a.Reason, Status = a.Status}).ToList();

            dgvReports.DataSource = null;
            dgvReports.DataSource = reportData;
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
            string selectedStatus = cmbStatusFilter.SelectedItem?.ToString() ?? "All";

            var filteredAppointments = _appointments .Where(a =>  ( selectedStatus == "All" || string.Equals( a.Status, selectedStatus, StringComparison.OrdinalIgnoreCase)
                    ) && ( a.PatientName.Contains( keyword, StringComparison.OrdinalIgnoreCase ) ||a.DoctorName.Contains(  keyword, StringComparison.OrdinalIgnoreCase )
                    || a.Reason.Contains( keyword, StringComparison.OrdinalIgnoreCase)) ).ToList();
            DisplayAppointments(filteredAppointments);
        }
        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbStatusFilter.SelectedIndex = 0;
            LoadReportDataAsync();
        }
    }
}
