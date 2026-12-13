
using System;
using System.Windows.Forms;

namespace ClinicAppointmentSystem3
{
    public partial class DoctorCredentialsForm : Form
    {
        private readonly TextBox txtUsername = new();
        private readonly TextBox txtPassword = new();
        private readonly Button btnCreate = new();
        private readonly Button btnCancel = new();
        public string DoctorUsername => txtUsername.Text.Trim();
        public string DoctorPassword => txtPassword.Text;
        public DoctorCredentialsForm()
        {
            Text = "Doctor Login Credentials";
            Width = 380;
            Height = 240;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var lblUsername = new Label { Text = "Username:",  Left = 20, Top = 25, Width = 100 };
            txtUsername.SetBounds(130, 22, 200, 25);

            var lblPassword = new Label { Text = "Password:", Left = 20, Top = 70,Width = 100 }; 
            txtPassword.SetBounds(130, 67, 200, 25);
            txtPassword.UseSystemPasswordChar = true;

            btnCreate.Text = "Create Account";
            btnCreate.SetBounds(130, 120, 110, 32);
            btnCreate.DialogResult = DialogResult.None;
            btnCreate.Click += BtnCreate_Click;

            btnCancel.Text = "Cancel";
            btnCancel.SetBounds(250, 120, 80, 32);
            btnCancel.DialogResult = DialogResult.Cancel;

            Controls.AddRange(new Control[] {  lblUsername, txtUsername, lblPassword, txtPassword,btnCreate, btnCancel  });
            AcceptButton = btnCreate;
            CancelButton = btnCancel;
        }
        private void BtnCreate_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(DoctorUsername) ||string.IsNullOrWhiteSpace(DoctorPassword))
            {
                MessageBox.Show("Enter a username and password.");
                return;
            }

            if (DoctorUsername.Length < 3)
            {
                MessageBox.Show("Username must have at least 3 characters.");
                return;
            }

            if (DoctorPassword.Length < 8)
            {
                MessageBox.Show("Password must have at least 8 characters.");
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
