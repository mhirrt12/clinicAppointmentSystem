namespace ClinicAppointmentSystem3
{
    partial class DoctorForm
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
            grpDoctorInfo = new GroupBox();
            cmbGender = new ComboBox();
            txtEmail = new TextBox();
            txtPhone = new TextBox();
            txtSpecialization = new TextBox();
            txtFullName = new TextBox();
            lblGender = new Label();
            lblEmail = new Label();
            lblPhone = new Label();
            lblSpecialization = new Label();
            lblFullName = new Label();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            grpSearch = new GroupBox();
            btnSearch = new Button();
            txtSearch = new TextBox();
            grpDoctorsList = new GroupBox();
            dgvDoctors = new DataGridView();
            btnCreateAccount = new Button();
            grpDoctorInfo.SuspendLayout();
            grpSearch.SuspendLayout();
            grpDoctorsList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDoctors).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F);
            lblTitle.Location = new Point(25, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(349, 48);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Doctor Management";
            // 
            // grpDoctorInfo
            // 
            grpDoctorInfo.Controls.Add(cmbGender);
            grpDoctorInfo.Controls.Add(txtEmail);
            grpDoctorInfo.Controls.Add(txtPhone);
            grpDoctorInfo.Controls.Add(txtSpecialization);
            grpDoctorInfo.Controls.Add(txtFullName);
            grpDoctorInfo.Controls.Add(lblGender);
            grpDoctorInfo.Controls.Add(lblEmail);
            grpDoctorInfo.Controls.Add(lblPhone);
            grpDoctorInfo.Controls.Add(lblSpecialization);
            grpDoctorInfo.Controls.Add(lblFullName);
            grpDoctorInfo.Location = new Point(25, 75);
            grpDoctorInfo.Name = "grpDoctorInfo";
            grpDoctorInfo.Size = new Size(550, 260);
            grpDoctorInfo.TabIndex = 1;
            grpDoctorInfo.TabStop = false;
            grpDoctorInfo.Text = "Doctor Information";
            // 
            // cmbGender
            // 
            cmbGender.FormattingEnabled = true;
            cmbGender.Items.AddRange(new object[] { "Male", "Female" });
            cmbGender.Location = new Point(261, 208);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(182, 33);
            cmbGender.TabIndex = 10;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(261, 155);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(150, 31);
            txtEmail.TabIndex = 9;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(261, 118);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(150, 31);
            txtPhone.TabIndex = 8;
            // 
            // txtSpecialization
            // 
            txtSpecialization.Location = new Point(261, 76);
            txtSpecialization.Name = "txtSpecialization";
            txtSpecialization.Size = new Size(150, 31);
            txtSpecialization.TabIndex = 7;
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(261, 34);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(150, 31);
            txtFullName.TabIndex = 6;
            // 
            // lblGender
            // 
            lblGender.AutoSize = true;
            lblGender.Location = new Point(126, 216);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(69, 25);
            lblGender.TabIndex = 4;
            lblGender.Text = "Gender";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(126, 161);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(54, 25);
            lblEmail.TabIndex = 3;
            lblEmail.Text = "Email";
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(126, 118);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(62, 25);
            lblPhone.TabIndex = 2;
            lblPhone.Text = "Phone";
            // 
            // lblSpecialization
            // 
            lblSpecialization.AutoSize = true;
            lblSpecialization.Location = new Point(126, 76);
            lblSpecialization.Name = "lblSpecialization";
            lblSpecialization.Size = new Size(119, 25);
            lblSpecialization.TabIndex = 1;
            lblSpecialization.Text = "Specialization";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(126, 37);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(91, 25);
            lblFullName.TabIndex = 0;
            lblFullName.Text = "Full Name";
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(665, 120);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(110, 40);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Add Doctor";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(882, 120);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(110, 40);
            btnUpdate.TabIndex = 3;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(665, 211);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(110, 40);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(882, 211);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(110, 40);
            btnClear.TabIndex = 5;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // grpSearch
            // 
            grpSearch.Controls.Add(btnSearch);
            grpSearch.Controls.Add(txtSearch);
            grpSearch.Location = new Point(634, 283);
            grpSearch.Name = "grpSearch";
            grpSearch.Size = new Size(500, 90);
            grpSearch.TabIndex = 6;
            grpSearch.TabStop = false;
            grpSearch.Text = "Search Doctors";
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(345, 41);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(100, 35);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(65, 41);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(250, 31);
            txtSearch.TabIndex = 0;
            // 
            // grpDoctorsList
            // 
            grpDoctorsList.Controls.Add(dgvDoctors);
            grpDoctorsList.Location = new Point(12, 388);
            grpDoctorsList.Name = "grpDoctorsList";
            grpDoctorsList.Size = new Size(1100, 300);
            grpDoctorsList.TabIndex = 7;
            grpDoctorsList.TabStop = false;
            grpDoctorsList.Text = "Doctors List";
            // 
            // dgvDoctors
            // 
            dgvDoctors.AllowUserToAddRows = false;
            dgvDoctors.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDoctors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDoctors.Location = new Point(13, 30);
            dgvDoctors.MultiSelect = false;
            dgvDoctors.Name = "dgvDoctors";
            dgvDoctors.ReadOnly = true;
            dgvDoctors.RowHeadersWidth = 62;
            dgvDoctors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDoctors.Size = new Size(1081, 264);
            dgvDoctors.TabIndex = 0;
            // 
            // btnCreateAccount
            // 
            btnCreateAccount.Location = new Point(1006, 169);
            btnCreateAccount.Name = "btnCreateAccount";
            btnCreateAccount.Size = new Size(160, 40);
            btnCreateAccount.TabIndex = 8;
            btnCreateAccount.Text = "Create Doctor Account";
            btnCreateAccount.UseVisualStyleBackColor = true;
            // 
            // DoctorForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1178, 694);
            Controls.Add(btnCreateAccount);
            Controls.Add(grpDoctorsList);
            Controls.Add(grpSearch);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(grpDoctorInfo);
            Controls.Add(lblTitle);
            Name = "DoctorForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Doctor Management";
            grpDoctorInfo.ResumeLayout(false);
            grpDoctorInfo.PerformLayout();
            grpSearch.ResumeLayout(false);
            grpSearch.PerformLayout();
            grpDoctorsList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDoctors).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private GroupBox grpDoctorInfo;
        private TextBox txtFullName;
        
        private Label lblPhone;
        private Label lblEmail;
        private Label lblGender;
        private Label lblSpecialization;
        private Label lblFullName;
        private ComboBox cmbGender;
        private TextBox txtEmail;
        private TextBox txtPhone;
        private TextBox txtSpecialization;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private GroupBox grpSearch;
        private Button btnSearch;
        private TextBox txtSearch;
        private GroupBox grpDoctorsList;
        private DataGridView dgvDoctors;
        private Button btnCreateAccount;
    }
}