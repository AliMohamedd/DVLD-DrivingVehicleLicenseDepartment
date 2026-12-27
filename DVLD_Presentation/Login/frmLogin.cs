using DVLD_Business;
using DVLD_Presentation.General;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace DVLD_Presentation.Login
{
    public partial class frmLogin : Form
    {
        private clsUser _User;

        private byte _TriesCounter;

        public frmLogin()
        {
            InitializeComponent();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            this.AutoValidate = AutoValidate.Disable;

            _TriesCounter = 0;

            string UserName = "", Password = "";

            if (clsGlobal.GetStoredCredential(ref UserName, ref Password))
            {
                tbUserName.Text = UserName;
                tbPassword.Text = Password;
                cbRememberMe.Checked = true;
            }
            else
                cbRememberMe.Checked = false;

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
            else if (tbNewPassword.Text == tbPassword.Text)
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

        private void btnLogin_Click(object sender, EventArgs e)
        {
            clsUser user = clsUser.FindByUsernameAndPassword(tbUserName.Text.Trim(), tbPassword.Text);
            _User = user;

            string User = null;

            if (_User != null)
            {
                if (cbRememberMe.Checked)
                    //store username and password
                    clsGlobal.RememberUsernameAndPassword(tbUserName.Text.Trim(), tbPassword.Text);
                else
                    //store empty username and password
                    clsGlobal.RememberUsernameAndPassword("", "");

                //incase the user is not active
                if (!_User.IsActive)
                {
                    tbUserName.Focus();
                    MessageBox.Show("Your account is not Active, Contact Admin.", "Inactive Account", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if(_User.IsInitiatedPass)
                {
                    gbFirstLogin.Visible = true;
                    tbNewPassword.Focus();
                    return;
                }

                clsGlobal.CurrentUser = _User;
                this.Hide();
                frmMain frm = new frmMain(this);
                frm.ShowDialog();
            }
            else
            {
                tbUserName.Focus();

                if (User == tbUserName.Text || User == null)
                    _TriesCounter++;
                else
                    _TriesCounter = 0;
                
                User = tbUserName.Text;

                if(_TriesCounter == 6)
                {
                    if(clsUser.DeActivateUser(tbUserName.Text.Trim()))
                        MessageBox.Show("Your account is locked due to multiple attempts," +
                            " Contact Admin.", "In Active Account",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);

                    return;
                }

                MessageBox.Show("Invalid Username/Password.", "Wrong Credintials", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                //Here we dont continue becuase the form is not valid
                MessageBox.Show("Some fields are not valid!, put the mouse over the red icon(s) to see the error(s)",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_User.ChangePassword(tbPassword.Text,
                tbNewPassword.Text))
            {
                if (cbRememberMe.Checked)
                {
                    //store username and password
                    clsGlobal.RememberUsernameAndPassword(tbUserName.Text.Trim(), tbNewPassword.Text);

                    string UserName = "", Password = "";

                    if (clsGlobal.GetStoredCredential(ref UserName, ref Password))
                    {
                        tbUserName.Text = UserName;
                        tbPassword.Text = Password;
                        cbRememberMe.Checked = true;
                    }
                    else
                        cbRememberMe.Checked = false;
                }
                else
                    //store empty username and password
                    clsGlobal.RememberUsernameAndPassword("", "");

                MessageBox.Show("Password Changed Successfully.",
                   "Saved.", MessageBoxButtons.OK, MessageBoxIcon.Information);

                clsGlobal.CurrentUser = _User;
                gbFirstLogin.Visible = false;
                this.Hide();
                frmMain frm = new frmMain(this);
                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Password did not change. Check current password.",
                   "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cbShowNewPassword_CheckedChanged(object sender, EventArgs e)
        {
            tbNewPassword.UseSystemPasswordChar = !tbNewPassword.UseSystemPasswordChar;
            tbConfirmPassword.UseSystemPasswordChar = !tbConfirmPassword.UseSystemPasswordChar;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
