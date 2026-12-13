namespace ClinicAppointmentSystem3
{
    partial class DashboardForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlSidebar = new Panel();
            btnDoctors = new Button();
            btnLogout = new Button();
            btnAssignedAppointments = new Button();
            btnMySchedule = new Button();
            btnMyAppointments = new Button();
            btnBookAppointment = new Button();
            btnReports = new Button();
            btnAppointments = new Button();
            btnPatients = new Button();
            btnDashboard = new Button();
            lblWelcome = new Label();
            lblRole = new Label();
            lblPageTitle = new Label();
            pnlMain = new Panel();
            pnlSidebar.SuspendLayout();
            pnlMain.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(20, 38, 65);
            pnlSidebar.Controls.Add(btnDoctors);
            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Controls.Add(btnAssignedAppointments);
            pnlSidebar.Controls.Add(btnMySchedule);
            pnlSidebar.Controls.Add(btnMyAppointments);
            pnlSidebar.Controls.Add(btnBookAppointment);
            pnlSidebar.Controls.Add(btnReports);
            pnlSidebar.Controls.Add(btnAppointments);
            pnlSidebar.Controls.Add(btnPatients);
            pnlSidebar.Controls.Add(btnDashboard);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(240, 694);
            pnlSidebar.TabIndex = 0;
            // 
            // btnDoctors
            // 
            btnDoctors.BackColor = Color.SlateBlue;
            btnDoctors.ForeColor = Color.White;
            btnDoctors.Location = new Point(31, 174);
            btnDoctors.Name = "btnDoctors";
            btnDoctors.Size = new Size(143, 34);
            btnDoctors.TabIndex = 9;
            btnDoctors.Text = "Doctors";
            btnDoctors.UseVisualStyleBackColor = false;
            btnDoctors.Click += btnDoctors_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.Maroon;
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(0, 648);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(112, 34);
            btnLogout.TabIndex = 8;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            // 
            // btnAssignedAppointments
            // 
            btnAssignedAppointments.BackColor = Color.SlateBlue;
            btnAssignedAppointments.ForeColor = Color.White;
            btnAssignedAppointments.Location = new Point(3, 565);
            btnAssignedAppointments.Name = "btnAssignedAppointments";
            btnAssignedAppointments.Size = new Size(231, 34);
            btnAssignedAppointments.TabIndex = 7;
            btnAssignedAppointments.Text = "Assigned Appointments";
            btnAssignedAppointments.UseVisualStyleBackColor = false;
            // 
            // btnMySchedule
            // 
            btnMySchedule.BackColor = Color.SlateBlue;
            btnMySchedule.ForeColor = Color.White;
            btnMySchedule.Location = new Point(31, 502);
            btnMySchedule.Name = "btnMySchedule";
            btnMySchedule.Size = new Size(143, 34);
            btnMySchedule.TabIndex = 6;
            btnMySchedule.Text = "My Schedule";
            btnMySchedule.UseVisualStyleBackColor = false;
            btnMySchedule.Click += btnMySchedule_Click;
            // 
            // btnMyAppointments
            // 
            btnMyAppointments.BackColor = Color.SlateBlue;
            btnMyAppointments.ForeColor = Color.White;
            btnMyAppointments.Location = new Point(12, 438);
            btnMyAppointments.Name = "btnMyAppointments";
            btnMyAppointments.Size = new Size(169, 34);
            btnMyAppointments.TabIndex = 5;
            btnMyAppointments.Text = "My Appointments";
            btnMyAppointments.UseVisualStyleBackColor = false;
            // 
            // btnBookAppointment
            // 
            btnBookAppointment.BackColor = Color.SlateBlue;
            btnBookAppointment.ForeColor = Color.White;
            btnBookAppointment.Location = new Point(3, 374);
            btnBookAppointment.Name = "btnBookAppointment";
            btnBookAppointment.Size = new Size(202, 34);
            btnBookAppointment.TabIndex = 4;
            btnBookAppointment.Text = "Book Appointment";
            btnBookAppointment.UseVisualStyleBackColor = false;
            btnBookAppointment.Click += btnBookAppointment_Click;
            // 
            // btnReports
            // 
            btnReports.BackColor = Color.SlateBlue;
            btnReports.ForeColor = Color.White;
            btnReports.Location = new Point(31, 308);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(143, 34);
            btnReports.TabIndex = 3;
            btnReports.Text = "Reports";
            btnReports.UseVisualStyleBackColor = false;
            // 
            // btnAppointments
            // 
            btnAppointments.BackColor = Color.SlateBlue;
            btnAppointments.ForeColor = Color.White;
            btnAppointments.Location = new Point(31, 239);
            btnAppointments.Name = "btnAppointments";
            btnAppointments.Size = new Size(143, 34);
            btnAppointments.TabIndex = 2;
            btnAppointments.Text = "Appointments";
            btnAppointments.UseVisualStyleBackColor = false;
            // 
            // btnPatients
            // 
            btnPatients.BackColor = Color.SlateBlue;
            btnPatients.ForeColor = Color.White;
            btnPatients.Location = new Point(31, 110);
            btnPatients.Name = "btnPatients";
            btnPatients.Size = new Size(143, 34);
            btnPatients.TabIndex = 1;
            btnPatients.Text = "Patients";
            btnPatients.UseVisualStyleBackColor = false;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.SlateBlue;
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(31, 38);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(143, 34);
            btnDashboard.TabIndex = 0;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = false;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.FlatStyle = FlatStyle.Popup;
            lblWelcome.Font = new Font("Segoe UI", 35F);
            lblWelcome.Location = new Point(258, 214);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(346, 93);
            lblWelcome.TabIndex = 1;
            lblWelcome.Text = "Welcome!";
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Font = new Font("Segoe UI", 25F);
            lblRole.Location = new Point(330, 341);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(225, 67);
            lblRole.TabIndex = 2;
            lblRole.Text = "Your role";
            // 
            // lblPageTitle
            // 
            lblPageTitle.AutoSize = true;
            lblPageTitle.Location = new Point(363, 428);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(178, 25);
            lblPageTitle.TabIndex = 3;
            lblPageTitle.Text = "Dashboard Overview";
            // 
            // pnlMain
            // 
            pnlMain.Controls.Add(lblWelcome);
            pnlMain.Controls.Add(lblPageTitle);
            pnlMain.Controls.Add(lblRole);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(240, 0);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(938, 694);
            pnlMain.TabIndex = 4;
            // 
            // DashboardForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1178, 694);
            Controls.Add(pnlMain);
            Controls.Add(pnlSidebar);
            Name = "DashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Clinic Appointment System - Dashboard";
            WindowState = FormWindowState.Maximized;
            pnlSidebar.ResumeLayout(false);
            pnlMain.ResumeLayout(false);
            pnlMain.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Button btnLogout;
        private Button btnAssignedAppointments;
        private Button btnMySchedule;
        private Button btnMyAppointments;
        private Button btnBookAppointment;
        private Button btnReports;
        private Button btnAppointments;
        private Button btnPatients;
        private Button btnDashboard;
        private Label lblWelcome;
        private Label lblRole;
        private Label lblPageTitle;
        private Panel pnlMain;
        private Button btnDoctors;
    }
}