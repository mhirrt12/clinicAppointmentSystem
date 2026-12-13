
using System;
using System.Windows.Forms;
using ClinicAppointmentSystem3.Models;
using System.Drawing;

namespace ClinicAppointmentSystem3
{
    public partial class DashboardForm : Form
    {
        private readonly User currentUser;
        public DashboardForm(User user)
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;

            currentUser = user;

            ConfigureDashboard();
            ArrangeSidebarButtons();

            btnLogout.Click += btnLogout_Click;
            btnPatients.Click += btnPatients_Click;
            btnDoctors.Click += btnDoctors_Click;
            btnReports.Click += btnReports_Click;

            btnAppointments.Click += btnAppointments_Click;
            btnMyAppointments.Click += btnMyAppointments_Click;
            btnAssignedAppointments.Click += btnAppointments_Click;

            btnBookAppointment.Click += btnBookAppointment_Click;

            btnMySchedule.Click += btnMySchedule_Click;
        }
        private void ConfigureDashboard()
        {
            lblWelcome.Text = $"Welcome, {currentUser.FullName}!";
            lblRole.Text = $"Role: {currentUser.Role}";
            btnPatients.Visible = false;
            btnDoctors.Visible = false;
            btnAppointments.Visible = false;
            btnReports.Visible = false;

            btnBookAppointment.Visible = false;
            btnMyAppointments.Visible = false;

            btnMySchedule.Visible = false;
            btnAssignedAppointments.Visible = false;

            if (currentUser.Role == UserRole.Staff)
            {
                lblPageTitle.Text = "Staff Dashboard";

                btnPatients.Visible = true;
                btnDoctors.Visible = true;
                btnAppointments.Visible = true;
                btnReports.Visible = true;
            }
            else if (currentUser.Role == UserRole.Patient)
            {
                lblPageTitle.Text = "Patient Dashboard";
                btnBookAppointment.Visible = true;
                btnMyAppointments.Visible = true;
            }
            else if (currentUser.Role == UserRole.Doctor)
            {
                lblPageTitle.Text = "Doctor Dashboard";
                btnMySchedule.Visible = true;
                btnAssignedAppointments.Visible = true;
            }
        }
        private void btnPatients_Click(object? sender, EventArgs e)
        {
            if (currentUser.Role != UserRole.Staff)
            {
                MessageBox.Show("Access denied.");
                return;
            }

            using (PatientForm form = new PatientForm(currentUser))
            {
                form.ShowDialog(this);
            }
        }
        private void btnDoctors_Click(object? sender, EventArgs e)
        {
            if (currentUser.Role != UserRole.Staff)
            {
                MessageBox.Show("Access denied.");
                return;
            }

            DoctorForm form = new DoctorForm(currentUser);
            form.ShowDialog();
        }
       private void btnAppointments_Click(object? sender, EventArgs e)
{
    if (currentUser.Role != UserRole.Staff && currentUser.Role != UserRole.Doctor)
    {
        MessageBox.Show("Access denied.");
        return;
    }

    using (AppointmentForm form = new AppointmentForm(currentUser))
    {
        form.ShowDialog(this);
    }
}

        private void btnBookAppointment_Click(object? sender, EventArgs e)
        {
            using (AvailableDoctorsForm form =  new AvailableDoctorsForm(currentUser))
            {
                form.ShowDialog();
            }
        }
        private void btnMySchedule_Click(object? sender, EventArgs e)
        {
            if (currentUser.Role != UserRole.Doctor)
            {
                MessageBox.Show("Access denied.");
                return;
            }

            DoctorScheduleForm form = new DoctorScheduleForm(currentUser);
            form.ShowDialog();
        }
        private void btnReports_Click(object? sender, EventArgs e)
        {
            if (currentUser.Role != UserRole.Staff)
            {
                MessageBox.Show("Access denied.");
                return;
            }
            new ReportsForm(currentUser).ShowDialog();
        }
        private void btnLogout_Click(object? sender, EventArgs e)
        {
            Close();
        }
        private void ArrangeSidebarButtons()
        {
            int y = 25;
            int spacing = 12;

            Button[] buttons = { btnDashboard, btnPatients, btnDoctors, btnAppointments, btnReports, btnBookAppointment, btnMyAppointments, btnMySchedule, btnAssignedAppointments
    };

            foreach (Button button in buttons)
            {
                if (button.Visible)
                {
                    button.Location = new Point(15, y);
                    button.Size = new Size(210, 42);
                    y += 42 + spacing;
                }
            }

            btnLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLogout.Location = new Point(15, pnlSidebar.Height - 55);
        }
        private void btnMyAppointments_Click(object? sender, EventArgs e)
        {
            if (currentUser.Role != UserRole.Patient)
            {
                MessageBox.Show("Access denied.");
                return;
            }

            using (AppointmentForm form = new AppointmentForm(currentUser))
            {
                form.ShowDialog(this);
            }
        }
    }
}
