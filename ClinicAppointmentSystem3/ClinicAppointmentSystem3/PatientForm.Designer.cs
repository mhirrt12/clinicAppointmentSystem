namespace ClinicAppointmentSystem3
{
    partial class PatientForm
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
            lblFullName = new Label();
            lblAge = new Label();
            lblGender = new Label();
            lblPhone = new Label();
            lblEmail = new Label();
            txtFullName = new TextBox();
            txtEmail = new TextBox();
            txtPhone = new TextBox();
            numAge = new NumericUpDown();
            cmbGender = new ComboBox();
            btnUpdate = new Button();
            btnAdd = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            grpPatientInfo = new GroupBox();
            txtPassword = new TextBox();
            txtUsername = new TextBox();
            label2 = new Label();
            label1 = new Label();
            grpActions = new GroupBox();
            grpSearch = new GroupBox();
            btnSearch = new Button();
            txtSearch = new TextBox();
            grpPatientsList = new GroupBox();
            dgvPatients = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colFullName = new DataGridViewTextBoxColumn();
            colAge = new DataGridViewTextBoxColumn();
            colGender = new DataGridViewTextBoxColumn();
            colPhone = new DataGridViewTextBoxColumn();
            colEmail = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)numAge).BeginInit();
            grpPatientInfo.SuspendLayout();
            grpActions.SuspendLayout();
            grpSearch.SuspendLayout();
            grpPatientsList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPatients).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(25, 23);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(175, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Patient Management";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(20, 40);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(95, 25);
            lblFullName.TabIndex = 1;
            lblFullName.Text = "Full Name:";
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Location = new Point(20, 85);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(48, 25);
            lblAge.TabIndex = 2;
            lblAge.Text = "Age:";
            // 
            // lblGender
            // 
            lblGender.AutoSize = true;
            lblGender.Location = new Point(20, 130);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(73, 25);
            lblGender.TabIndex = 3;
            lblGender.Text = "Gender:";
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(20, 175);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(66, 25);
            lblPhone.TabIndex = 4;
            lblPhone.Text = "Phone:";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(20, 215);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(58, 25);
            lblEmail.TabIndex = 5;
            lblEmail.Text = "Email:";
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(130, 38);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(350, 31);
            txtFullName.TabIndex = 6;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(130, 213);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(350, 31);
            txtEmail.TabIndex = 7;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(130, 173);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(350, 31);
            txtPhone.TabIndex = 8;
            // 
            // numAge
            // 
            numAge.Location = new Point(130, 83);
            numAge.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
            numAge.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numAge.Name = "numAge";
            numAge.Size = new Size(150, 31);
            numAge.TabIndex = 9;
            numAge.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // cmbGender
            // 
            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGender.FormattingEnabled = true;
            cmbGender.Items.AddRange(new object[] { "Male", "Female" });
            cmbGender.Location = new Point(130, 128);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(200, 33);
            cmbGender.TabIndex = 10;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(285, 40);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(220, 40);
            btnUpdate.TabIndex = 11;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(25, 40);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(220, 40);
            btnAdd.TabIndex = 12;
            btnAdd.Text = "Add Patient";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(25, 90);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(220, 40);
            btnDelete.TabIndex = 13;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(285, 90);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(220, 40);
            btnClear.TabIndex = 14;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // grpPatientInfo
            // 
            grpPatientInfo.Controls.Add(txtPassword);
            grpPatientInfo.Controls.Add(txtUsername);
            grpPatientInfo.Controls.Add(label2);
            grpPatientInfo.Controls.Add(label1);
            grpPatientInfo.Controls.Add(lblFullName);
            grpPatientInfo.Controls.Add(txtFullName);
            grpPatientInfo.Controls.Add(lblAge);
            grpPatientInfo.Controls.Add(numAge);
            grpPatientInfo.Controls.Add(lblGender);
            grpPatientInfo.Controls.Add(txtEmail);
            grpPatientInfo.Controls.Add(txtPhone);
            grpPatientInfo.Controls.Add(lblEmail);
            grpPatientInfo.Controls.Add(cmbGender);
            grpPatientInfo.Controls.Add(lblPhone);
            grpPatientInfo.Location = new Point(25, 51);
            grpPatientInfo.Name = "grpPatientInfo";
            grpPatientInfo.Size = new Size(550, 356);
            grpPatientInfo.TabIndex = 15;
            grpPatientInfo.TabStop = false;
            grpPatientInfo.Text = "Patient Information";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(130, 310);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(150, 31);
            txtPassword.TabIndex = 14;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(130, 261);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(150, 31);
            txtUsername.TabIndex = 13;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(27, 305);
            label2.Name = "label2";
            label2.Size = new Size(87, 25);
            label2.TabIndex = 12;
            label2.Text = "Password";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 264);
            label1.Name = "label1";
            label1.Size = new Size(91, 25);
            label1.TabIndex = 11;
            label1.Text = "Username";
            // 
            // grpActions
            // 
            grpActions.Controls.Add(btnAdd);
            grpActions.Controls.Add(btnUpdate);
            grpActions.Controls.Add(btnClear);
            grpActions.Controls.Add(btnDelete);
            grpActions.Location = new Point(600, 75);
            grpActions.Name = "grpActions";
            grpActions.Size = new Size(560, 150);
            grpActions.TabIndex = 16;
            grpActions.TabStop = false;
            grpActions.Text = "Patient Actions";
            // 
            // grpSearch
            // 
            grpSearch.Controls.Add(btnSearch);
            grpSearch.Controls.Add(txtSearch);
            grpSearch.Location = new Point(600, 240);
            grpSearch.Name = "grpSearch";
            grpSearch.Size = new Size(560, 100);
            grpSearch.TabIndex = 17;
            grpSearch.TabStop = false;
            grpSearch.Text = "Search Patients";
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(390, 33);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(120, 35);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(20, 35);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(350, 31);
            txtSearch.TabIndex = 0;
            // 
            // grpPatientsList
            // 
            grpPatientsList.Controls.Add(dgvPatients);
            grpPatientsList.Location = new Point(25, 398);
            grpPatientsList.Name = "grpPatientsList";
            grpPatientsList.Size = new Size(1135, 282);
            grpPatientsList.TabIndex = 18;
            grpPatientsList.TabStop = false;
            grpPatientsList.Text = "Patients List";
            // 
            // dgvPatients
            // 
            dgvPatients.AllowUserToAddRows = false;
            dgvPatients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPatients.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPatients.Columns.AddRange(new DataGridViewColumn[] { colId, colFullName, colAge, colGender, colPhone, colEmail });
            dgvPatients.Location = new Point(15, 73);
            dgvPatients.MultiSelect = false;
            dgvPatients.Name = "dgvPatients";
            dgvPatients.ReadOnly = true;
            dgvPatients.RowHeadersWidth = 62;
            dgvPatients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPatients.Size = new Size(1095, 237);
            dgvPatients.TabIndex = 0;
            // 
            // colId
            // 
            colId.DataPropertyName = "Id";
            colId.HeaderText = "Patient ID";
            colId.MinimumWidth = 8;
            colId.Name = "colId";
            colId.ReadOnly = true;
            // 
            // colFullName
            // 
            colFullName.DataPropertyName = "FullName";
            colFullName.HeaderText = "Full Name";
            colFullName.MinimumWidth = 8;
            colFullName.Name = "colFullName";
            colFullName.ReadOnly = true;
            // 
            // colAge
            // 
            colAge.DataPropertyName = "Age";
            colAge.HeaderText = "Age";
            colAge.MinimumWidth = 8;
            colAge.Name = "colAge";
            colAge.ReadOnly = true;
            // 
            // colGender
            // 
            colGender.DataPropertyName = "Gender";
            colGender.HeaderText = "Gender";
            colGender.MinimumWidth = 8;
            colGender.Name = "colGender";
            colGender.ReadOnly = true;
            // 
            // colPhone
            // 
            colPhone.DataPropertyName = "Phone";
            colPhone.HeaderText = "Phone";
            colPhone.MinimumWidth = 8;
            colPhone.Name = "colPhone";
            colPhone.ReadOnly = true;
            // 
            // colEmail
            // 
            colEmail.DataPropertyName = "Email";
            colEmail.HeaderText = "Email";
            colEmail.MinimumWidth = 8;
            colEmail.Name = "colEmail";
            colEmail.ReadOnly = true;
            // 
            // PatientForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1178, 694);
            Controls.Add(grpPatientsList);
            Controls.Add(grpSearch);
            Controls.Add(grpActions);
            Controls.Add(grpPatientInfo);
            Controls.Add(lblTitle);
            Name = "PatientForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Patient Management";
            ((System.ComponentModel.ISupportInitialize)numAge).EndInit();
            grpPatientInfo.ResumeLayout(false);
            grpPatientInfo.PerformLayout();
            grpActions.ResumeLayout(false);
            grpSearch.ResumeLayout(false);
            grpSearch.PerformLayout();
            grpPatientsList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPatients).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblFullName;
        private Label lblAge;
        private Label lblGender;
        private Label lblPhone;
        private Label lblEmail;
        private TextBox txtFullName;
        private TextBox txtEmail;
        private TextBox txtPhone;
        private NumericUpDown numAge;
        private ComboBox cmbGender;
        private Button btnUpdate;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnClear;
        private GroupBox grpPatientInfo;
        private GroupBox grpActions;
        private GroupBox grpSearch;
        private TextBox txtSearch;
        private Button btnSearch;
        private GroupBox grpPatientsList;
        private DataGridView dgvPatients;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colFullName;
        private DataGridViewTextBoxColumn colAge;
        private DataGridViewTextBoxColumn colGender;
        private DataGridViewTextBoxColumn colPhone;
        private DataGridViewTextBoxColumn colEmail;
        private TextBox txtPassword;
        private TextBox txtUsername;
        private Label label2;
        private Label label1;
    }
}