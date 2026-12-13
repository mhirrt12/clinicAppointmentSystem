
using System;
using System.Linq;
using System.Windows.Forms;
using ClinicAppointmentSystem3.Models;
using ClinicAppointmentSystem3.Services;
using System.Threading.Tasks;

namespace ClinicAppointmentSystem3
{
    public partial class DoctorScheduleForm : Form
    {
        private readonly User currentUser;
        private readonly ApiClient _apiClient = new();
        private int selectedScheduleId = 0;
        public DoctorScheduleForm(User user)
        {
            InitializeComponent();

            currentUser = user;
            _apiClient.SetToken(currentUser.Token);

            ConfigureForm();
            LoadDays();
            ConfigureGrid();

            btnSave.Click += btnSave_Click;
            btnClear.Click += btnClear_Click;
            dgvSchedule.CellClick += dgvSchedule_CellClick;
            btnDelete.Click += btnDelete_Click;
            LoadSchedule();
        }

        private void ConfigureForm()
        {
            dtpStartTime.Format = DateTimePickerFormat.Custom;
            dtpStartTime.CustomFormat = "hh:mm tt";
            dtpStartTime.ShowUpDown = true;

            dtpEndTime.Format = DateTimePickerFormat.Custom;
            dtpEndTime.CustomFormat = "hh:mm tt";
            dtpEndTime.ShowUpDown = true;

            chkAvailable.Checked = true;
        }
        private void LoadDays()
        {
            cmbDay.DataSource = Enum.GetValues(typeof(DayOfWeek));
        }
        private void ConfigureGrid()
        {
            dgvSchedule.AutoGenerateColumns = true;
            dgvSchedule.ReadOnly = true;
            dgvSchedule.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSchedule.MultiSelect = false;
            dgvSchedule.AllowUserToAddRows = false;
            dgvSchedule.AllowUserToDeleteRows = false;
        }

        private async void LoadSchedule()
        {
            try
            {
                var schedules = await _apiClient.GetMyScheduleAsync();
                var displaySchedules = schedules.OrderBy(s => s.Day).Select(s => new
                    {
                        s.Id, Day = s.Day.ToString(), StartTime = DateTime.Today.Add(s.StartTime) .ToString("hh:mm tt"),
                        EndTime = DateTime.Today.Add(s.EndTime) .ToString("hh:mm tt"),
                        Status = s.IsAvailable? "Available" : "Unavailable"
                    }).ToList();

                dgvSchedule.DataSource = null;
                dgvSchedule.DataSource = displaySchedules;

                if (dgvSchedule.Columns["Id"] != null)
                    dgvSchedule.Columns["Id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load your schedule.\n" + ex.Message, "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private async void btnSave_Click(object? sender, EventArgs e)
        {
            if (cmbDay.SelectedItem == null)
                return;

            DayOfWeek selectedDay = (DayOfWeek)cmbDay.SelectedItem;
            TimeSpan startTime = dtpStartTime.Value.TimeOfDay;
            TimeSpan endTime = dtpEndTime.Value.TimeOfDay;

            if (chkAvailable.Checked && endTime <= startTime)
            {
                MessageBox.Show( "End time must be later than start time.", "Invalid Time", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            btnSave.Enabled = false;
            try
            {
                var request = new SaveDoctorScheduleRequest{ Day = selectedDay, StartTime = startTime, EndTime = endTime, IsAvailable = chkAvailable.Checked };
                string? error = await _apiClient.SaveScheduleAsync(request);

                if (error != null)
                {
                    MessageBox.Show(error, "Save Failed");
                    return;
                }

                await ReloadScheduleAsync();
                ClearFields();

                MessageBox.Show( "Doctor schedule saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "API Error");
            }
            finally
            {
                btnSave.Enabled = true;
            }
        }
        private void dgvSchedule_CellClick( object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            var row = dgvSchedule.Rows[e.RowIndex];
            if (row.Cells["Id"].Value == null)
                return;

            selectedScheduleId = Convert.ToInt32(row.Cells["Id"].Value);

            cmbDay.SelectedItem = Enum.Parse<DayOfWeek>( row.Cells["Day"].Value?.ToString() ?? "Sunday");

            dtpStartTime.Value = DateTime.Today.Add( DateTime.Parse(row.Cells["StartTime"].Value.ToString()!).TimeOfDay);

            dtpEndTime.Value = DateTime.Today.Add( DateTime.Parse(row.Cells["EndTime"].Value.ToString()!).TimeOfDay);

            chkAvailable.Checked = row.Cells["Status"].Value?.ToString() == "Available";
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            selectedScheduleId = 0;

            if (cmbDay.Items.Count > 0)
                cmbDay.SelectedIndex = 0;

            dtpStartTime.Value = DateTime.Today.AddHours(9);
            dtpEndTime.Value = DateTime.Today.AddHours(17);

            chkAvailable.Checked = true;
            dgvSchedule.ClearSelection();
        }

        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedScheduleId == 0)
            {
                MessageBox.Show("Please select a schedule from the table first.");
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this availability?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            btnDelete.Enabled = false;
            try
            {
                string? error = await _apiClient.DeleteScheduleAsync(selectedScheduleId);

                if (error != null)
                {
                    MessageBox.Show(error, "Delete Failed");
                    return;
                }
                selectedScheduleId = 0;
                await ReloadScheduleAsync();
                ClearFields();
                MessageBox.Show("Schedule deleted successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "API Error");
            }
            finally
            {
                btnDelete.Enabled = true;
            }
        }

        private async Task ReloadScheduleAsync()
        {
            var schedules = await _apiClient.GetMyScheduleAsync();

            var displaySchedules = schedules.OrderBy(s => s.Day).Select(s => new
                {
                    s.Id,
                    Day = s.Day.ToString(),
                    StartTime = DateTime.Today.Add(s.StartTime).ToString("hh:mm tt"),
                    EndTime = DateTime.Today.Add(s.EndTime).ToString("hh:mm tt"),
                    Status = s.IsAvailable ? "Available" : "Unavailable"
                }) .ToList();

            dgvSchedule.DataSource = null;
            dgvSchedule.DataSource = displaySchedules;

            if (dgvSchedule.Columns["Id"] != null)
                dgvSchedule.Columns["Id"].Visible = false;
        }
    }
}
