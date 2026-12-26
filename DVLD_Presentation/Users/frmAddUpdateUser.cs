using DVLD_Business;
using DVLD_Presentation.General;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Presentation.Users
{
    public partial class frmAddUpdateUser : Form
    {
        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;
        private int _UserID = -1;
        clsUser _User;
        private bool _AllowTabNavigation = false;

        public frmAddUpdateUser()
        {
            InitializeComponent();

            _Mode = enMode.AddNew;
        }

        public frmAddUpdateUser(int UserID)
        {
            InitializeComponent();

            _Mode = enMode.Update;
            _UserID = UserID;
        }

        private void _ResetDefualtValues()
        {
            if (_Mode == enMode.AddNew)
            {
                clsUtil.SetLabelTextCentered(lblTitle, "Add New User");
                this.Text = "Add New User";
                _User = new clsUser();

                ctrlPersonCardWithSearch1.OnPersonSelected += ctrlPersonCardWithSearch1_OnPersonSelected;
                ctrlPersonCardWithSearch1.FilterFocus();
            }
            else
            {
                clsUtil.SetLabelTextCentered(lblTitle, "Update User");
                this.Text = "Update User";

                _SelectTab(1);
            }

            tbUserName.Text = "";
            tbPassword.Text = "";
            tbConfirmPassword.Text = "";
            cbIsActive.Checked = true;
        }

        private void _LoadData()
        {
            _User = clsUser.FindByUserID(_UserID);
            ctrlPersonCardWithSearch1.FilterEnabled = false;

            if (_User == null)
            {
                MessageBox.Show("No User with ID = " + _User, "User Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();

                return;
            }

            //the following code will not be executed if the user was not found
            lblUserID.Text = _User.Id.ToString();
            tbUserName.Text = _User.UserName;
            cbIsActive.Checked = _User.IsActive;
            ctrlPersonCardWithSearch1.LoadPersonInfo(_User.PersonID);
        }

        private void frmAddUpdateUser_Load(object sender, EventArgs e)
        {
            this.AutoValidate = AutoValidate.Disable;

            _ResetDefualtValues();

            if (_Mode == enMode.Update)
                _LoadData();
        }

        private void frmAddUpdateUser_Activated(object sender, EventArgs e)
        {
            ctrlPersonCardWithSearch1.FilterFocus();
        }

        private void ctrlPersonCardWithSearch1_OnPersonSelected(int personId)
        {
            if (clsUser.IsUserExistForPersonID(personId))
            {
                MessageBox.Show("This person already exist as a user, Please choose or add new person.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                ctrlPersonCardWithSearch1.ResetFilter();
                ctrlPersonCardWithSearch1.FilterFocus();
            }
        }

        private bool _ValidatePersonID()
        {
            if (ctrlPersonCardWithSearch1.PersonID == -1)
            {
                MessageBox.Show("Please choose or add new person to be linked with that user.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                ctrlPersonCardWithSearch1.FilterFocus();

                return false;
            }
            else 
                return true;
        }

        private void tbUserName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(tbUserName.Text))
            {
                e.Cancel = true;
                epValidateInput.SetError(tbUserName, "This field is required.");
            }
            else if (!clsValidation.IsValidUserName(tbUserName.Text))
            {
                e.Cancel = true;
                epValidateInput.SetError(tbUserName, "Invalid format (allowed: \"a-z\", \"A-Z\" \"0-9\" \"_\"");
            }
            else if (tbUserName.Text.Length < 7)
            {
                e.Cancel = true;
                epValidateInput.SetError(tbUserName, "Username must be at least 7 chars.");
            }
            else if (clsUser.IsUserExist(tbUserName.Text.Trim()))
            {
                e.Cancel = true;
                epValidateInput.SetError(tbUserName, "Username is already taken.");
            }
            else
                epValidateInput.SetError(tbUserName, null);

        }

        private void tbPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(tbPassword.Text))
            {
                e.Cancel = true;
                epValidateInput.SetError(tbPassword, "This field is required.");
            }
            else if (!clsValidation.IsValidPassword(tbPassword.Text))
            {
                e.Cancel = true;
                epValidateInput.SetError(tbPassword, @"Invalid format (at least one lowercase letter,
                                        one uppercase letter, one number, 
                                        one special character, 
                                        and a minimum length is 8");
            }
            else if (tbPassword.Text.Length < 8)
            {
                e.Cancel = true;
                epValidateInput.SetError(tbPassword, "Password must be at least 8 chars.");
            }
            else
                epValidateInput.SetError(tbPassword, null);
        }

        private void tbConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(tbConfirmPassword.Text))
            {
                e.Cancel = true;
                epValidateInput.SetError(tbConfirmPassword, "This field is required.");
            }
            else if (tbConfirmPassword.Text != tbPassword.Text)
            {
                e.Cancel = true;
                epValidateInput.SetError(tbConfirmPassword, "Passwords isn't match.");
            }
            else
                epValidateInput.SetError(tbConfirmPassword, null);
        }

        private void cbShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            tbPassword.UseSystemPasswordChar = !tbPassword.UseSystemPasswordChar;
        }

        private void tcAddEditUser_Selecting(object sender, TabControlCancelEventArgs e)
        {
            // Prevent navigation through clicking tab headers.
            if (!_AllowTabNavigation)
                e.Cancel = true;
        }

        private void _FillUserData()
        {
            _User.PersonID = ctrlPersonCardWithSearch1.PersonID;
            _User.UserName = tbUserName.Text;
            _User.Password = tbPassword.Text;
            _User.IsActive = cbIsActive.Checked;
        }

        private bool _IsTheSameData()
        {
            return (_User.UserName == tbUserName.Text.Trim() &&
                _User.Password == tbPassword.Text.Trim());
        }

        private void _SelectTab(int index)
        {
            try
            {
                _AllowTabNavigation = true;
                tcAddEditUser.SelectedIndex = index;
            }
            finally
            {
                _AllowTabNavigation = false;
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (_Mode == enMode.AddNew && !_ValidatePersonID())
                return;

            _SelectTab(1);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            _SelectTab(0);
        }

        private void btnGeneratePassword_Click(object sender, EventArgs e)
        {
            string password = clsUtil.GeneratePassword();
            tbPassword.Text = password;
            tbConfirmPassword.Text = password;
            cbShowPassword.Checked = true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_Mode == enMode.Update && _IsTheSameData())
            {
                //Here we dont continue becuase the form is not valid
                MessageBox.Show(@"No changes to save.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!this.ValidateChildren())
            {
                //Here we dont continue becuase the form is not valid
                MessageBox.Show(@"Some fields are not valid!, put the mouse over the red icon(s) to see the error(s)",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillUserData();

            if (_User.Save())
            {
                lblUserIdValue.Text = _User.Id.ToString();
                //change form mode to update.
                _Mode = enMode.Update;
                clsUtil.SetLabelTextCentered(lblTitle, "Update User");
                this.Text = "Update User";

                if (tcAddEditUser.SelectedIndex == 0)
                    _SelectTab(1);

                ctrlPersonCardWithSearch1.FilterEnabled = false;

                MessageBox.Show("Data Saved Successfully.", "Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
                MessageBox.Show("Data Is not Saved Successfully.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
