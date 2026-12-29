using DVLD_Business;
using DVLD_Presentation.General;
using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace DVLD_Presentation.Tests.Test_Types
{
    public partial class frmEditTestType : Form
    {
        private clsTestType _testType;
        private int _ID;

        public frmEditTestType(int iD)
        {
            InitializeComponent();

            this._ID = iD;
        }

        private void _OnLoad()
        {
            _testType = clsTestType.Find(_ID);

            if (_testType == null)
            {
                MessageBox.Show("This test type is not exist.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                this.Close();
            }

            lblIdValue.Text = _testType.ID.ToString();
            tbTitle.Text = _testType.Title;
            tbDescription.Text = _testType.Description;
            tbFees.Text = _testType.Fees.ToString();
        }

        private void frmUpdateTestType_Load(object sender, EventArgs e)
        {
            this.AutoValidate = AutoValidate.Disable;

            _OnLoad();
        }       

        private void tbTitle_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(tbTitle.Text))
            {
                e.Cancel = true;
                epValidateInput.SetError(tbTitle, "This field is required.");
            }
            else if (!clsValidation.IsValidTitle(tbTitle.Text))
            {
                e.Cancel = true;
                epValidateInput.SetError(tbTitle, "Invalid format (allowed: \"a-z\", \"A-Z\" \")(\" \"Space\"");
            }
            else if (tbTitle.Text.Length < 7)
            {
                e.Cancel = true;
                epValidateInput.SetError(tbTitle, "Title must be at least 7 chars.");
            }
            else
                epValidateInput.SetError(tbTitle, null);
        }

        private void tbDescription_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(tbDescription.Text))
            {
                e.Cancel = true;
                epValidateInput.SetError(tbDescription, "This field is required.");
            }
            else if (!clsValidation.IsValidDescription(tbDescription.Text))
            {
                e.Cancel = true;
                epValidateInput.SetError(tbDescription, "Invalid format (allowed: \"a-z\", \"A-Z\" \")(\" \"Space\"");
            }
            else if (tbDescription.Text.Length < 50)
            {
                e.Cancel = true;
                epValidateInput.SetError(tbDescription, "Description must be at least 50 chars.");
            }
            else
                epValidateInput.SetError(tbDescription, null);
        }

        private void tbFees_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(tbFees.Text))
            {
                e.Cancel = true;
                epValidateInput.SetError(tbFees, "This field is required.");
            }
            else if (!clsValidation.IsValidFloat(tbFees.Text))
            {
                e.Cancel = true;
                epValidateInput.SetError(tbFees, "Invalid format (allowed: \"0-9\", \".\"");
            }
            else
                epValidateInput.SetError(tbFees, null);
        }

        private bool _IsTheSameData()
        {
            decimal.TryParse(tbFees.Text, out decimal fees);
            return (_testType.Title == tbTitle.Text.Trim() &&
                _testType.Description == tbDescription.Text.Trim() &&
                _testType.Fees == fees);
        }

        private void _FillTestTypeData()
        {
            _testType.Title = tbTitle.Text;
            _testType.Description = tbDescription.Text;
            _testType.Fees = Convert.ToDecimal(tbFees.Text.Trim());
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_IsTheSameData())
            {
                MessageBox.Show("No changes to save.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid!, put the mouse over the red icon(s) to see the error(s).",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillTestTypeData();

            if (_testType.Save())
            {
                MessageBox.Show("The test type updated successfully.", "Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("The test type didn't update.", "Save Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
