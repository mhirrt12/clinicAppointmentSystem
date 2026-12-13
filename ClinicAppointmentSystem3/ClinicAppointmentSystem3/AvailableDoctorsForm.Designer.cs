namespace ClinicAppointmentSystem3
{
    partial class AvailableDoctorsForm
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
            lblTitle = new Label();
            lblDate = new Label();
            dtpAppointmentDate = new DateTimePicker();
            btnSearch = new Button();
            dgvDoctors = new DataGridView();
            btnBook = new Button();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDoctors).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(30, 31);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(190, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Find Available Doctors";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(338, 86);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(208, 25);
            lblDate.TabIndex = 1;
            lblDate.Text = "Appointment Date & Time";
            // 
            // dtpAppointmentDate
            // 
            dtpAppointmentDate.CustomFormat = "dd/MM/yyyy hh:mm tt";
            dtpAppointmentDate.Format = DateTimePickerFormat.Custom;
            dtpAppointmentDate.Location = new Point(278, 148);
            dtpAppointmentDate.Name = "dtpAppointmentDate";
            dtpAppointmentDate.Size = new Size(300, 31);
            dtpAppointmentDate.TabIndex = 2;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(626, 145);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(112, 34);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "Search Available Doctors";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // dgvDoctors
            // 
            dgvDoctors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDoctors.Location = new Point(296, 225);
            dgvDoctors.MultiSelect = false;
            dgvDoctors.Name = "dgvDoctors";
            dgvDoctors.ReadOnly = true;
            dgvDoctors.RowHeadersWidth = 62;
            dgvDoctors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDoctors.Size = new Size(360, 145);
            dgvDoctors.TabIndex = 4;
            // 
            // btnBook
            // 
            btnBook.Location = new Point(296, 404);
            btnBook.Name = "btnBook";
            btnBook.Size = new Size(112, 34);
            btnBook.TabIndex = 5;
            btnBook.Text = "Book Appointment";
            btnBook.UseVisualStyleBackColor = true;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(559, 414);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(112, 34);
            btnClose.TabIndex = 6;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // AvailableDoctorsForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1186, 777);
            Controls.Add(btnClose);
            Controls.Add(btnBook);
            Controls.Add(dgvDoctors);
            Controls.Add(btnSearch);
            Controls.Add(dtpAppointmentDate);
            Controls.Add(lblDate);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MinimizeBox = false;
            Name = "AvailableDoctorsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AvailableDoctorsForm";
            ((System.ComponentModel.ISupportInitialize)dgvDoctors).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblDate;
        private DateTimePicker dtpAppointmentDate;
        private Button btnSearch;
        private DataGridView dgvDoctors;
        private Button btnBook;
        private Button btnClose;
    }
}