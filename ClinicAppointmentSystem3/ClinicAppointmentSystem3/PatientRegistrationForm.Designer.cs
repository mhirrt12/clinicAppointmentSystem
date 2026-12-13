namespace ClinicAppointmentSystem3
{
    partial class PatientRegistrationForm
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
            lblSubtitle = new Label();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblAge = new Label();
            lblGender = new Label();
            numAge = new NumericUpDown();
            cmbGender = new ComboBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            txtConfirmPassword = new TextBox();
            lblConfirmPassword = new Label();
            btnRegister = new Button();
            btnClear = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numAge).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(1, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(182, 28);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Patient Registration";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Location = new Point(276, 65);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(236, 28);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Create your clinic account";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(221, 131);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(100, 28);
            lblFullName.TabIndex = 2;
            lblFullName.Text = "Full Name";
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(421, 148);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(150, 34);
            txtFullName.TabIndex = 3;
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Location = new Point(233, 193);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(47, 28);
            lblAge.TabIndex = 4;
            lblAge.Text = "Age";
            // 
            // lblGender
            // 
            lblGender.AutoSize = true;
            lblGender.Location = new Point(221, 267);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(76, 28);
            lblGender.TabIndex = 5;
            lblGender.Text = "Gender";
            // 
            // numAge
            // 
            numAge.Location = new Point(421, 193);
            numAge.Name = "numAge";
            numAge.Size = new Size(150, 34);
            numAge.TabIndex = 6;
            // 
            // cmbGender
            // 
            cmbGender.FormattingEnabled = true;
            cmbGender.Items.AddRange(new object[] { "Male", "Female" });
            cmbGender.Location = new Point(421, 267);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(150, 36);
            cmbGender.TabIndex = 7;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(221, 335);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(144, 28);
            lblPhone.TabIndex = 8;
            lblPhone.Text = "Phone Number";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(421, 335);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(150, 34);
            txtPhone.TabIndex = 9;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(221, 409);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(59, 28);
            lblEmail.TabIndex = 10;
            lblEmail.Text = "Email";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(421, 403);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(150, 34);
            txtEmail.TabIndex = 11;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(221, 487);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(99, 28);
            lblUsername.TabIndex = 13;
            lblUsername.Text = "Username";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(421, 487);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(150, 34);
            txtUsername.TabIndex = 15;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(221, 557);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(93, 28);
            lblPassword.TabIndex = 16;
            lblPassword.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(421, 554);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(150, 34);
            txtPassword.TabIndex = 17;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Location = new Point(421, 613);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(150, 34);
            txtConfirmPassword.TabIndex = 18;
            // 
            // lblConfirmPassword
            // 
            lblConfirmPassword.AutoSize = true;
            lblConfirmPassword.Location = new Point(221, 613);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Size = new Size(168, 28);
            lblConfirmPassword.TabIndex = 19;
            lblConfirmPassword.Text = "Confirm Password";
            // 
            // btnRegister
            // 
            btnRegister.Location = new Point(221, 683);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(130, 40);
            btnRegister.TabIndex = 20;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(421, 683);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(100, 40);
            btnClear.TabIndex = 21;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(577, 683);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 40);
            btnCancel.TabIndex = 22;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // PatientRegistrationForm
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(911, 770);
            Controls.Add(btnCancel);
            Controls.Add(btnClear);
            Controls.Add(btnRegister);
            Controls.Add(lblConfirmPassword);
            Controls.Add(txtConfirmPassword);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtUsername);
            Controls.Add(lblUsername);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(txtPhone);
            Controls.Add(lblPhone);
            Controls.Add(cmbGender);
            Controls.Add(numAge);
            Controls.Add(lblGender);
            Controls.Add(lblAge);
            Controls.Add(txtFullName);
            Controls.Add(lblFullName);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "PatientRegistrationForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Patient Registration";
            ((System.ComponentModel.ISupportInitialize)numAge).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblAge;
        private Label lblGender;
        private NumericUpDown numAge;
        private ComboBox cmbGender;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private TextBox txtConfirmPassword;
        private Label lblConfirmPassword;
        private Button btnRegister;
        private Button btnClear;
        private Button btnCancel;
    }
}