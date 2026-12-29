using DVLD_Business;
using DVLD_Presentation.General;
using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace DVLD_Presentation.Users
{
    public partial class frmChangePassword : Form
    {
        private int _UserID;
        private clsUser _User;

        public frmChangePassword(int UserID)
        {
            InitializeComponent();

            _UserID = UserID;
        }

        private void _ResetDefualtValues()
        {
            tbCurrentPassword.Text = "";
            tbNewPassword.Text = "";
            tbConfirmPassword.Text = "";
            tbCurrentPassword.Focus();
        }

        private void frmChangePassword_Load(object sender, EventArgs e)
        {
            this.AutoValidate = AutoValidate.Disable;

            _ResetDefualtValues();

            _User = clsUser.FindByUserID(_UserID);

            if (_User == null)
            {
                //Here we dont continue becuase the form is not valid
                MessageBox.Show("Could not Find User with id = " + _UserID,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();

                return;

            }
            ctrlUserCard1.LoadUserInfo(_UserID);
        }

        private void tbCurrentPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(tbCurrentPassword.Text))
            {
                e.Cancel = true;
                epValidateInput.SetError(tbCurrentPassword, "This field is required.");
            }
            else if (tbCurrentPassword.Text.Length < 8)
            {
                e.Cancel = true;
                epValidateInput.SetError(tbCurrentPassword, "Password must be at least 8 chars.");
            }
            else
                epValidateInput.SetError(tbCurrentPassword, null);
        }

        private void tbNewPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(tbNewPassword.Text))
            {
                e.Cancel = true;
                epValidateInput.SetError(tbNewPassword, "This field is required.");
            }
            else if (!clsValidation.IsValidPassword(tbNewPassword.Text))
            {
                e.Cancel = true;
                epValidateInput.SetError(tbNewPassword, @"Invalid format (at least one lowercase letter,
                                        one uppercase letter, one number, 
                                        one special character, 
                                        and a minimum length is 8");
            }
            else if (tbNewPassword.Text.Length < 8)
            {
                e.Cancel = true;
                epValidateInput.SetError(tbNewPassword, "Password must be at least 8 chars.");
            }
            else if (tbNewPassword.Text == tbCurrentPassword.Text)
            {
                e.Cancel = true;
                epValidateInput.SetError(tbNewPassword, "Password is similar to current one.");
            }
            else
                epValidateInput.SetError(tbNewPassword, null);
        }

        private void tbConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(tbConfirmPassword.Text))
            {
                e.Cancel = true;
                epValidateInput.SetError(tbConfirmPassword, "This field is required.");
            }
            else if (tbConfirmPassword.Text != tbNewPassword.Text)
            {
                e.Cancel = true;
                epValidateInput.SetError(tbConfirmPassword, "Passwords isn't match.");
            }
            else
                epValidateInput.SetError(tbConfirmPassword, null);
        }

        private void cbShowCurrentPassword_CheckedChanged(object sender, EventArgs e)
        {
            tbCurrentPassword.UseSystemPasswordChar =
                !tbCurrentPassword.UseSystemPasswordChar;
        }

        private void cbShowNewPassword_CheckedChanged(object sender, EventArgs e)
        {
            tbNewPassword.UseSystemPasswordChar = !tbNewPassword.UseSystemPasswordChar;
            tbConfirmPassword.UseSystemPasswordChar = !tbConfirmPassword.UseSystemPasswordChar;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                //Here we dont continue becuase the form is not valid
                MessageBox.Show("Some fields are not valid!, put the mouse over the red icon(s) to see the error(s).",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_User.ChangePassword(tbCurrentPassword.Text.Trim(),
                tbNewPassword.Text.Trim()))
            {
                MessageBox.Show("Password Changed Successfully.",
                   "Saved.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _ResetDefualtValues();
            }
            else
            {
                MessageBox.Show("Password did not change. Check current password.",
                   "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
