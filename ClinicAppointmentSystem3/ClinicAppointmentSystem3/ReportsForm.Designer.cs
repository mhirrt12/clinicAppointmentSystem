namespace ClinicAppointmentSystem3
{
    partial class ReportsForm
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
            pnlHeader = new Panel();
            lblSubtitle = new Label();
            lblTitle = new Label();
            pnlPatients = new Panel();
            lblPatientsCount = new Label();
            lblPatientsTitle = new Label();
            pnlPending = new Panel();
            lblPendingCount = new Label();
            lblPendingTitle = new Label();
            pnlAppointments = new Panel();
            lblAppointmentsCount = new Label();
            lblAppointmentsTitle = new Label();
            pnlDoctors = new Panel();
            lblDoctorsCount = new Label();
            lblDoctorsTitle = new Label();
            grpStatus = new GroupBox();
            lblApproved = new Label();
            lblRejected = new Label();
            lblCompleted = new Label();
            lblCancelled = new Label();
            grpAppointmentRecords = new GroupBox();
            txtSearch = new TextBox();
            cmbStatusFilter = new ComboBox();
            btnSearch = new Button();
            btnRefresh = new Button();
            dgvReports = new DataGridView();
            pnlHeader.SuspendLayout();
            pnlPatients.SuspendLayout();
            pnlPending.SuspendLayout();
            pnlAppointments.SuspendLayout();
            pnlDoctors.SuspendLayout();
            grpStatus.SuspendLayout();
            grpAppointmentRecords.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReports).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(20, 38, 65);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1084, 90);
            pnlHeader.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.ForeColor = Color.FromArgb(220, 230, 240);
            lblSubtitle.Location = new Point(33, 55);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(246, 28);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Overview of clinic activities";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(12, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(470, 54);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Clinic Reports Dashboard";
            // 
            // pnlPatients
            // 
            pnlPatients.BackColor = Color.FromArgb(230, 240, 250);
            pnlPatients.Controls.Add(lblPatientsCount);
            pnlPatients.Controls.Add(lblPatientsTitle);
            pnlPatients.Location = new Point(25, 115);
            pnlPatients.Name = "pnlPatients";
            pnlPatients.Size = new Size(240, 125);
            pnlPatients.TabIndex = 1;
            // 
            // lblPatientsCount
            // 
            lblPatientsCount.AutoSize = true;
            lblPatientsCount.ForeColor = Color.FromArgb(70, 80, 95);
            lblPatientsCount.Location = new Point(90, 73);
            lblPatientsCount.Name = "lblPatientsCount";
            lblPatientsCount.Size = new Size(23, 28);
            lblPatientsCount.TabIndex = 1;
            lblPatientsCount.Text = "0";
            // 
            // lblPatientsTitle
            // 
            lblPatientsTitle.AutoSize = true;
            lblPatientsTitle.ForeColor = Color.FromArgb(70, 80, 95);
            lblPatientsTitle.Location = new Point(42, 22);
            lblPatientsTitle.Name = "lblPatientsTitle";
            lblPatientsTitle.Size = new Size(127, 28);
            lblPatientsTitle.TabIndex = 0;
            lblPatientsTitle.Text = "Total Patients";
            // 
            // pnlPending
            // 
            pnlPending.BackColor = Color.FromArgb(250, 235, 235);
            pnlPending.Controls.Add(lblPendingCount);
            pnlPending.Controls.Add(lblPendingTitle);
            pnlPending.Location = new Point(820, 115);
            pnlPending.Name = "pnlPending";
            pnlPending.Size = new Size(240, 125);
            pnlPending.TabIndex = 2;
            // 
            // lblPendingCount
            // 
            lblPendingCount.AutoSize = true;
            lblPendingCount.ForeColor = Color.FromArgb(70, 80, 95);
            lblPendingCount.Location = new Point(110, 73);
            lblPendingCount.Name = "lblPendingCount";
            lblPendingCount.Size = new Size(23, 28);
            lblPendingCount.TabIndex = 2;
            lblPendingCount.Text = "0";
            // 
            // lblPendingTitle
            // 
            lblPendingTitle.AutoSize = true;
            lblPendingTitle.Location = new Point(14, 22);
            lblPendingTitle.Name = "lblPendingTitle";
            lblPendingTitle.Size = new Size(213, 28);
            lblPendingTitle.TabIndex = 1;
            lblPendingTitle.Text = "Pending Appointments";
            // 
            // pnlAppointments
            // 
            pnlAppointments.BackColor = Color.FromArgb(245, 240, 230);
            pnlAppointments.Controls.Add(lblAppointmentsCount);
            pnlAppointments.Controls.Add(lblAppointmentsTitle);
            pnlAppointments.Location = new Point(555, 115);
            pnlAppointments.Name = "pnlAppointments";
            pnlAppointments.Size = new Size(240, 125);
            pnlAppointments.TabIndex = 3;
            // 
            // lblAppointmentsCount
            // 
            lblAppointmentsCount.AutoSize = true;
            lblAppointmentsCount.ForeColor = Color.FromArgb(70, 80, 95);
            lblAppointmentsCount.Location = new Point(105, 76);
            lblAppointmentsCount.Name = "lblAppointmentsCount";
            lblAppointmentsCount.Size = new Size(23, 28);
            lblAppointmentsCount.TabIndex = 2;
            lblAppointmentsCount.Text = "0";
            // 
            // lblAppointmentsTitle
            // 
            lblAppointmentsTitle.AutoSize = true;
            lblAppointmentsTitle.ForeColor = Color.FromArgb(70, 80, 95);
            lblAppointmentsTitle.Location = new Point(31, 22);
            lblAppointmentsTitle.Name = "lblAppointmentsTitle";
            lblAppointmentsTitle.Size = new Size(184, 28);
            lblAppointmentsTitle.TabIndex = 1;
            lblAppointmentsTitle.Text = "Total Appointments";
            // 
            // pnlDoctors
            // 
            pnlDoctors.BackColor = Color.FromArgb(230, 245, 235);
            pnlDoctors.Controls.Add(lblDoctorsCount);
            pnlDoctors.Controls.Add(lblDoctorsTitle);
            pnlDoctors.Location = new Point(290, 115);
            pnlDoctors.Name = "pnlDoctors";
            pnlDoctors.Size = new Size(240, 125);
            pnlDoctors.TabIndex = 4;
            // 
            // lblDoctorsCount
            // 
            lblDoctorsCount.AutoSize = true;
            lblDoctorsCount.ForeColor = Color.FromArgb(70, 80, 95);
            lblDoctorsCount.Location = new Point(88, 76);
            lblDoctorsCount.Name = "lblDoctorsCount";
            lblDoctorsCount.Size = new Size(23, 28);
            lblDoctorsCount.TabIndex = 2;
            lblDoctorsCount.Text = "0";
            // 
            // lblDoctorsTitle
            // 
            lblDoctorsTitle.AutoSize = true;
            lblDoctorsTitle.ForeColor = Color.FromArgb(70, 80, 95);
            lblDoctorsTitle.Location = new Point(64, 22);
            lblDoctorsTitle.Name = "lblDoctorsTitle";
            lblDoctorsTitle.Size = new Size(128, 28);
            lblDoctorsTitle.TabIndex = 1;
            lblDoctorsTitle.Text = "Total Doctors";
            // 
            // grpStatus
            // 
            grpStatus.Controls.Add(lblCancelled);
            grpStatus.Controls.Add(lblCompleted);
            grpStatus.Controls.Add(lblRejected);
            grpStatus.Controls.Add(lblApproved);
            grpStatus.Location = new Point(25, 265);
            grpStatus.Name = "grpStatus";
            grpStatus.Size = new Size(1030, 145);
            grpStatus.TabIndex = 5;
            grpStatus.TabStop = false;
            grpStatus.Text = "Appointment Status Summary";
            // 
            // lblApproved
            // 
            lblApproved.AutoSize = true;
            lblApproved.Location = new Point(25, 55);
            lblApproved.Name = "lblApproved";
            lblApproved.Size = new Size(120, 28);
            lblApproved.TabIndex = 0;
            lblApproved.Text = "Approved: 0";
            // 
            // lblRejected
            // 
            lblRejected.AutoSize = true;
            lblRejected.Location = new Point(275, 55);
            lblRejected.Name = "lblRejected";
            lblRejected.Size = new Size(106, 28);
            lblRejected.TabIndex = 1;
            lblRejected.Text = "Rejected: 0";
            // 
            // lblCompleted
            // 
            lblCompleted.AutoSize = true;
            lblCompleted.Location = new Point(525, 55);
            lblCompleted.Name = "lblCompleted";
            lblCompleted.Size = new Size(129, 28);
            lblCompleted.TabIndex = 2;
            lblCompleted.Text = "Completed: 0";
            // 
            // lblCancelled
            // 
            lblCancelled.AutoSize = true;
            lblCancelled.Location = new Point(775, 55);
            lblCancelled.Name = "lblCancelled";
            lblCancelled.Size = new Size(116, 28);
            lblCancelled.TabIndex = 3;
            lblCancelled.Text = "Cancelled: 0";
            // 
            // grpAppointmentRecords
            // 
            grpAppointmentRecords.Controls.Add(dgvReports);
            grpAppointmentRecords.Controls.Add(btnRefresh);
            grpAppointmentRecords.Controls.Add(btnSearch);
            grpAppointmentRecords.Controls.Add(cmbStatusFilter);
            grpAppointmentRecords.Controls.Add(txtSearch);
            grpAppointmentRecords.Location = new Point(25, 425);
            grpAppointmentRecords.Name = "grpAppointmentRecords";
            grpAppointmentRecords.Size = new Size(1030, 260);
            grpAppointmentRecords.TabIndex = 6;
            grpAppointmentRecords.TabStop = false;
            grpAppointmentRecords.Text = "Appointment Records";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(20, 35);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search patient, doctor or reason...";
            txtSearch.Size = new Size(300, 34);
            txtSearch.TabIndex = 0;
            // 
            // cmbStatusFilter
            // 
            cmbStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatusFilter.FormattingEnabled = true;
            cmbStatusFilter.Location = new Point(340, 35);
            cmbStatusFilter.Name = "cmbStatusFilter";
            cmbStatusFilter.Size = new Size(200, 36);
            cmbStatusFilter.TabIndex = 1;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(560, 35);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(100, 35);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(680, 35);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(100, 35);
            btnRefresh.TabIndex = 3;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            // 
            // dgvReports
            // 
            dgvReports.AllowUserToAddRows = false;
            dgvReports.AllowUserToDeleteRows = false;
            dgvReports.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReports.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReports.Location = new Point(20, 85);
            dgvReports.MultiSelect = false;
            dgvReports.Name = "dgvReports";
            dgvReports.ReadOnly = true;
            dgvReports.RowHeadersVisible = false;
            dgvReports.RowHeadersWidth = 62;
            dgvReports.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReports.Size = new Size(985, 155);
            dgvReports.TabIndex = 4;
            // 
            // ReportsForm
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1186, 777);
            Controls.Add(grpAppointmentRecords);
            Controls.Add(grpStatus);
            Controls.Add(pnlDoctors);
            Controls.Add(pnlAppointments);
            Controls.Add(pnlPending);
            Controls.Add(pnlPatients);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(70, 80, 95);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ReportsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Clinic Reports Dashboard";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlPatients.ResumeLayout(false);
            pnlPatients.PerformLayout();
            pnlPending.ResumeLayout(false);
            pnlPending.PerformLayout();
            pnlAppointments.ResumeLayout(false);
            pnlAppointments.PerformLayout();
            pnlDoctors.ResumeLayout(false);
            pnlDoctors.PerformLayout();
            grpStatus.ResumeLayout(false);
            grpStatus.PerformLayout();
            grpAppointmentRecords.ResumeLayout(false);
            grpAppointmentRecords.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReports).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblSubtitle;
        private Label lblTitle;
        private Panel pnlPatients;
        private Panel pnlPending;
        private Panel pnlAppointments;
        private Panel pnlDoctors;
        private Label lblPatientsCount;
        private Label lblPatientsTitle;
        private Label lblAppointmentsTitle;
        private Label lblAppointmentsCount;
        private Label lblPendingTitle;
        private Label lblPendingCount;
        private Label lblDoctorsCount;
        private Label lblDoctorsTitle;
        private GroupBox grpStatus;
        private Label lblCancelled;
        private Label lblCompleted;
        private Label lblRejected;
        private Label lblApproved;
        private GroupBox grpAppointmentRecords;
        private Button btnRefresh;
        private Button btnSearch;
        private ComboBox cmbStatusFilter;
        private TextBox txtSearch;
        private DataGridView dgvReports;
    }
}