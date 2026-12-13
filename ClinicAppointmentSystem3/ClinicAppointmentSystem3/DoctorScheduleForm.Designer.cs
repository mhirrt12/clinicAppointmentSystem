namespace ClinicAppointmentSystem3
{
    partial class DoctorScheduleForm
    {
        private void InitializeComponent()
        {
            lblTitle = new Label();
            pnlHeader = new Panel();
            lblSubtitle = new Label();
            grpScheduleInfo = new GroupBox();
            btnClear = new Button();
            btnSave = new Button();
            chkAvailable = new CheckBox();
            dtpEndTime = new DateTimePicker();
            lblEndTime = new Label();
            dtpStartTime = new DateTimePicker();
            cmbDay = new ComboBox();
            lblDay = new Label();
            lblStartTime = new Label();
            grpWeeklySchedule = new GroupBox();
            dgvSchedule = new DataGridView();
            btnDelete = new Button();
            grpScheduleInfo.SuspendLayout();
            grpWeeklySchedule.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSchedule).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(30, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(237, 28);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Doctor Working Schedule";
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(20, 38, 65);
            pnlHeader.Location = new Point(12, 12);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1084, 100);
            pnlHeader.TabIndex = 2;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.BackColor = Color.Transparent;
            lblSubtitle.Font = new Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = Color.FromArgb(220, 230, 240);
            lblSubtitle.Location = new Point(33, 58);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(416, 25);
            lblSubtitle.TabIndex = 3;
            lblSubtitle.Text = "Manage your weekly availability and working hours";
            // 
            // grpScheduleInfo
            // 
            grpScheduleInfo.BackColor = Color.White;
            grpScheduleInfo.Controls.Add(btnDelete);
            grpScheduleInfo.Controls.Add(btnClear);
            grpScheduleInfo.Controls.Add(btnSave);
            grpScheduleInfo.Controls.Add(chkAvailable);
            grpScheduleInfo.Controls.Add(dtpEndTime);
            grpScheduleInfo.Controls.Add(lblEndTime);
            grpScheduleInfo.Controls.Add(dtpStartTime);
            grpScheduleInfo.Controls.Add(cmbDay);
            grpScheduleInfo.Controls.Add(lblDay);
            grpScheduleInfo.Controls.Add(lblStartTime);
            grpScheduleInfo.Font = new Font("Segoe UI", 11F);
            grpScheduleInfo.ForeColor = Color.FromArgb(20, 38, 65);
            grpScheduleInfo.Location = new Point(25, 120);
            grpScheduleInfo.Name = "grpScheduleInfo";
            grpScheduleInfo.Size = new Size(1030, 200);
            grpScheduleInfo.TabIndex = 4;
            grpScheduleInfo.TabStop = false;
            grpScheduleInfo.Text = "Schedule Information";
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(230, 235, 242);
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 10F);
            btnClear.Location = new Point(530, 125);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(130, 40);
            btnClear.TabIndex = 8;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(35, 110, 75);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10F);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(330, 125);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(180, 40);
            btnSave.TabIndex = 7;
            btnSave.Text = "Save Schedule";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // chkAvailable
            // 
            chkAvailable.AutoSize = true;
            chkAvailable.Checked = true;
            chkAvailable.CheckState = CheckState.Checked;
            chkAvailable.Font = new Font("Segoe UI", 10F);
            chkAvailable.ForeColor = Color.FromArgb(35, 110, 75);
            chkAvailable.Location = new Point(25, 125);
            chkAvailable.Name = "chkAvailable";
            chkAvailable.Size = new Size(219, 32);
            chkAvailable.TabIndex = 6;
            chkAvailable.Text = "Available on this day";
            chkAvailable.UseVisualStyleBackColor = true;
            // 
            // dtpEndTime
            // 
            dtpEndTime.CustomFormat = "hh:mm tt";
            dtpEndTime.Font = new Font("Segoe UI", 10F);
            dtpEndTime.Format = DateTimePickerFormat.Time;
            dtpEndTime.Location = new Point(580, 70);
            dtpEndTime.Name = "dtpEndTime";
            dtpEndTime.ShowUpDown = true;
            dtpEndTime.Size = new Size(200, 34);
            dtpEndTime.TabIndex = 5;
            // 
            // lblEndTime
            // 
            lblEndTime.AutoSize = true;
            lblEndTime.Font = new Font("Segoe UI", 10F);
            lblEndTime.Location = new Point(580, 40);
            lblEndTime.Name = "lblEndTime";
            lblEndTime.Size = new Size(92, 28);
            lblEndTime.TabIndex = 4;
            lblEndTime.Text = "End Time";
            // 
            // dtpStartTime
            // 
            dtpStartTime.CustomFormat = "hh:mm tt";
            dtpStartTime.Font = new Font("Segoe UI", 10F);
            dtpStartTime.Format = DateTimePickerFormat.Time;
            dtpStartTime.Location = new Point(330, 70);
            dtpStartTime.Name = "dtpStartTime";
            dtpStartTime.ShowUpDown = true;
            dtpStartTime.Size = new Size(200, 34);
            dtpStartTime.TabIndex = 3;
            // 
            // cmbDay
            // 
            cmbDay.BackColor = Color.White;
            cmbDay.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDay.Font = new Font("Segoe UI", 10F);
            cmbDay.FormattingEnabled = true;
            cmbDay.Location = new Point(25, 70);
            cmbDay.Name = "cmbDay";
            cmbDay.Size = new Size(250, 36);
            cmbDay.TabIndex = 2;
            // 
            // lblDay
            // 
            lblDay.AutoSize = true;
            lblDay.Font = new Font("Segoe UI", 10F);
            lblDay.Location = new Point(25, 40);
            lblDay.Name = "lblDay";
            lblDay.Size = new Size(183, 28);
            lblDay.TabIndex = 1;
            lblDay.Text = "Select Working Day";
            // 
            // lblStartTime
            // 
            lblStartTime.AutoSize = true;
            lblStartTime.Font = new Font("Segoe UI", 10F);
            lblStartTime.Location = new Point(330, 40);
            lblStartTime.Name = "lblStartTime";
            lblStartTime.Size = new Size(100, 28);
            lblStartTime.TabIndex = 0;
            lblStartTime.Text = "Start Time";
            // 
            // grpWeeklySchedule
            // 
            grpWeeklySchedule.Controls.Add(dgvSchedule);
            grpWeeklySchedule.Font = new Font("Segoe UI", 11F);
            grpWeeklySchedule.ForeColor = Color.FromArgb(20, 38, 65);
            grpWeeklySchedule.Location = new Point(25, 340);
            grpWeeklySchedule.Name = "grpWeeklySchedule";
            grpWeeklySchedule.Size = new Size(1030, 330);
            grpWeeklySchedule.TabIndex = 5;
            grpWeeklySchedule.TabStop = false;
            grpWeeklySchedule.Text = "My Weekly Schedule";
            // 
            // dgvSchedule
            // 
            dgvSchedule.AllowUserToAddRows = false;
            dgvSchedule.AllowUserToDeleteRows = false;
            dgvSchedule.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSchedule.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvSchedule.BackgroundColor = Color.White;
            dgvSchedule.BorderStyle = BorderStyle.Fixed3D;
            dgvSchedule.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSchedule.Location = new Point(20, 40);
            dgvSchedule.MultiSelect = false;
            dgvSchedule.Name = "dgvSchedule";
            dgvSchedule.ReadOnly = true;
            dgvSchedule.RowHeadersVisible = false;
            dgvSchedule.RowHeadersWidth = 62;
            dgvSchedule.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSchedule.Size = new Size(985, 260);
            dgvSchedule.TabIndex = 0;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(695, 125);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(130, 40);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "Delete Schedule";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // DoctorScheduleForm
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1186, 777);
            Controls.Add(grpWeeklySchedule);
            Controls.Add(grpScheduleInfo);
            Controls.Add(lblSubtitle);
            Controls.Add(pnlHeader);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "DoctorScheduleForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Doctor Working Schedule";
            grpScheduleInfo.ResumeLayout(false);
            grpScheduleInfo.PerformLayout();
            grpWeeklySchedule.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSchedule).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private Panel pnlHeader;
        private Label lblSubtitle;
        private GroupBox grpScheduleInfo;
        private Label lblDay;
        private Label lblStartTime;
        private DateTimePicker dtpStartTime;
        private ComboBox cmbDay;
        private DateTimePicker dtpEndTime;
        private Label lblEndTime;
        private Button btnClear;
        private Button btnSave;
        private CheckBox chkAvailable;
        private GroupBox grpWeeklySchedule;
        private DataGridView dgvSchedule;
        private Button btnDelete;
    }
}
