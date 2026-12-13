namespace ClinicAppointmentSystem3
{
    partial class AppointmentForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            lblTitle = new Label();
            grpAppointmentInfo = new GroupBox();
            txtReason = new TextBox();
            dtpAppointmentDate = new DateTimePicker();
            cmbDoctor = new ComboBox();
            cmbPatient = new ComboBox();
            lblReason = new Label();
            lblDate = new Label();
            lblDoctor = new Label();
            lblPatient = new Label();
            grpActions = new GroupBox();
            btnReschedule = new Button();
            btnClear = new Button();
            btnComplete = new Button();
            btnCancel = new Button();
            btnReject = new Button();
            btnApprove = new Button();
            btnBook = new Button();
            grpSearch = new GroupBox();
            btnSearch = new Button();
            txtSearch = new TextBox();
            grpAppointmentsList = new GroupBox();
            dgvAppointments = new DataGridView();
            grpAppointmentInfo.SuspendLayout();
            grpActions.SuspendLayout();
            grpSearch.SuspendLayout();
            grpAppointmentsList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(15, 24);
            lblTitle.Margin = new Padding(6, 0, 6, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(449, 48);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Appointment Management";
            // 
            // grpAppointmentInfo
            // 
            grpAppointmentInfo.Controls.Add(txtReason);
            grpAppointmentInfo.Controls.Add(dtpAppointmentDate);
            grpAppointmentInfo.Controls.Add(cmbDoctor);
            grpAppointmentInfo.Controls.Add(cmbPatient);
            grpAppointmentInfo.Controls.Add(lblReason);
            grpAppointmentInfo.Controls.Add(lblDate);
            grpAppointmentInfo.Controls.Add(lblDoctor);
            grpAppointmentInfo.Controls.Add(lblPatient);
            grpAppointmentInfo.Font = new Font("Segoe UI", 9F);
            grpAppointmentInfo.Location = new Point(25, 75);
            grpAppointmentInfo.Name = "grpAppointmentInfo";
            grpAppointmentInfo.Size = new Size(550, 260);
            grpAppointmentInfo.TabIndex = 1;
            grpAppointmentInfo.TabStop = false;
            grpAppointmentInfo.Text = "Appointment Information";
            // 
            // txtReason
            // 
            txtReason.Location = new Point(254, 194);
            txtReason.Multiline = true;
            txtReason.Name = "txtReason";
            txtReason.Size = new Size(150, 46);
            txtReason.TabIndex = 7;
            // 
            // dtpAppointmentDate
            // 
            dtpAppointmentDate.CustomFormat = "dd/MM/yyyy hh:mm tt";
            dtpAppointmentDate.Format = DateTimePickerFormat.Custom;
            dtpAppointmentDate.Location = new Point(249, 148);
            dtpAppointmentDate.Name = "dtpAppointmentDate";
            dtpAppointmentDate.ShowUpDown = true;
            dtpAppointmentDate.Size = new Size(182, 31);
            dtpAppointmentDate.TabIndex = 6;
            // 
            // cmbDoctor
            // 
            cmbDoctor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDoctor.FormattingEnabled = true;
            cmbDoctor.Location = new Point(249, 104);
            cmbDoctor.Name = "cmbDoctor";
            cmbDoctor.Size = new Size(182, 33);
            cmbDoctor.TabIndex = 5;
            // 
            // cmbPatient
            // 
            cmbPatient.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPatient.FormattingEnabled = true;
            cmbPatient.Location = new Point(249, 45);
            cmbPatient.Name = "cmbPatient";
            cmbPatient.Size = new Size(182, 33);
            cmbPatient.TabIndex = 4;
            // 
            // lblReason
            // 
            lblReason.AutoSize = true;
            lblReason.Location = new Point(24, 189);
            lblReason.Name = "lblReason";
            lblReason.Size = new Size(69, 25);
            lblReason.TabIndex = 3;
            lblReason.Text = "Reason";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(24, 148);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(160, 25);
            lblDate.TabIndex = 2;
            lblDate.Text = "Appointment Date";
            // 
            // lblDoctor
            // 
            lblDoctor.AutoSize = true;
            lblDoctor.Location = new Point(24, 97);
            lblDoctor.Name = "lblDoctor";
            lblDoctor.Size = new Size(67, 25);
            lblDoctor.TabIndex = 1;
            lblDoctor.Text = "Doctor";
            // 
            // lblPatient
            // 
            lblPatient.AutoSize = true;
            lblPatient.Location = new Point(24, 53);
            lblPatient.Name = "lblPatient";
            lblPatient.Size = new Size(65, 25);
            lblPatient.TabIndex = 0;
            lblPatient.Text = "Patient";
            // 
            // grpActions
            // 
            grpActions.Controls.Add(btnReschedule);
            grpActions.Controls.Add(btnClear);
            grpActions.Controls.Add(btnComplete);
            grpActions.Controls.Add(btnCancel);
            grpActions.Controls.Add(btnReject);
            grpActions.Controls.Add(btnApprove);
            grpActions.Controls.Add(btnBook);
            grpActions.Font = new Font("Segoe UI", 9F);
            grpActions.Location = new Point(600, 75);
            grpActions.Name = "grpActions";
            grpActions.Size = new Size(560, 180);
            grpActions.TabIndex = 2;
            grpActions.TabStop = false;
            grpActions.Text = "Appointment Actions";
            // 
            // btnReschedule
            // 
            btnReschedule.Location = new Point(190, 24);
            btnReschedule.Name = "btnReschedule";
            btnReschedule.Size = new Size(197, 40);
            btnReschedule.TabIndex = 6;
            btnReschedule.Text = "Request Reschedule";
            btnReschedule.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(413, 30);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 34);
            btnClear.TabIndex = 5;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // btnComplete
            // 
            btnComplete.Location = new Point(389, 88);
            btnComplete.Name = "btnComplete";
            btnComplete.Size = new Size(165, 34);
            btnComplete.TabIndex = 4;
            btnComplete.Text = "Mark Completed";
            btnComplete.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(0, 30);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(184, 34);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "Cancel Appointment";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnReject
            // 
            btnReject.Location = new Point(228, 92);
            btnReject.Name = "btnReject";
            btnReject.Size = new Size(112, 34);
            btnReject.TabIndex = 2;
            btnReject.Text = "Reject";
            btnReject.UseVisualStyleBackColor = true;
            // 
            // btnApprove
            // 
            btnApprove.Location = new Point(30, 88);
            btnApprove.Name = "btnApprove";
            btnApprove.Size = new Size(112, 34);
            btnApprove.TabIndex = 1;
            btnApprove.Text = "Approve";
            btnApprove.UseVisualStyleBackColor = true;
            // 
            // btnBook
            // 
            btnBook.Location = new Point(19, 137);
            btnBook.Name = "btnBook";
            btnBook.Size = new Size(184, 34);
            btnBook.TabIndex = 0;
            btnBook.Text = "Book Appointment";
            btnBook.UseVisualStyleBackColor = true;
            // 
            // grpSearch
            // 
            grpSearch.Controls.Add(btnSearch);
            grpSearch.Controls.Add(txtSearch);
            grpSearch.Font = new Font("Segoe UI", 9F);
            grpSearch.Location = new Point(600, 270);
            grpSearch.Name = "grpSearch";
            grpSearch.Size = new Size(560, 80);
            grpSearch.TabIndex = 3;
            grpSearch.TabStop = false;
            grpSearch.Text = "Search Appointments";
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(383, 30);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(112, 34);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(59, 34);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(281, 31);
            txtSearch.TabIndex = 0;
            // 
            // grpAppointmentsList
            // 
            grpAppointmentsList.Controls.Add(dgvAppointments);
            grpAppointmentsList.Font = new Font("Segoe UI", 9F);
            grpAppointmentsList.Location = new Point(25, 365);
            grpAppointmentsList.Name = "grpAppointmentsList";
            grpAppointmentsList.Size = new Size(1135, 315);
            grpAppointmentsList.TabIndex = 4;
            grpAppointmentsList.TabStop = false;
            grpAppointmentsList.Text = "Appointments List";
            // 
            // dgvAppointments
            // 
            dgvAppointments.AllowUserToAddRows = false;
            dgvAppointments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvAppointments.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvAppointments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvAppointments.DefaultCellStyle = dataGridViewCellStyle2;
            dgvAppointments.Location = new Point(18, 53);
            dgvAppointments.MultiSelect = false;
            dgvAppointments.Name = "dgvAppointments";
            dgvAppointments.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvAppointments.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvAppointments.RowHeadersWidth = 62;
            dgvAppointments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAppointments.Size = new Size(1094, 225);
            dgvAppointments.TabIndex = 0;
            // 
            // AppointmentForm
            // 
            AutoScaleDimensions = new SizeF(20F, 48F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1186, 777);
            Controls.Add(grpAppointmentsList);
            Controls.Add(grpSearch);
            Controls.Add(grpActions);
            Controls.Add(grpAppointmentInfo);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 18F);
            Margin = new Padding(6);
            Name = "AppointmentForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Appointment Management";
            grpAppointmentInfo.ResumeLayout(false);
            grpAppointmentInfo.PerformLayout();
            grpActions.ResumeLayout(false);
            grpSearch.ResumeLayout(false);
            grpSearch.PerformLayout();
            grpAppointmentsList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private GroupBox grpAppointmentInfo;
        private ComboBox cmbDoctor;
        private ComboBox cmbPatient;
        private Label lblReason;
        private Label lblDate;
        private Label lblDoctor;
        private Label lblPatient;
        private TextBox txtReason;
        private DateTimePicker dtpAppointmentDate;
        private GroupBox grpActions;
        private Button btnClear;
        private Button btnComplete;
        private Button btnCancel;
        private Button btnReject;
        private Button btnApprove;
        private Button btnBook;
        private GroupBox grpSearch;
        private Button btnSearch;
        private TextBox txtSearch;
        private GroupBox grpAppointmentsList;
        private DataGridView dgvAppointments;
        private Button btnReschedule;
    }
}