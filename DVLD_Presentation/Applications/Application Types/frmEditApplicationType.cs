using DVLD_Business;
using DVLD_Presentation.General;
using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace DVLD_Presentation.Applications.Application_Types
{
    public partial class frmEditApplicationType : Form
    {
        private clsApplicationType _applicationType;
        private int _Id;

        public frmEditApplicationType(int iD)
        {
            InitializeComponent();

            this._Id = iD;
        }

        private void _OnLoad()
        {
            _applicationType = clsApplicationType.Find(_Id);

            if (_applicationType == null)
            {
                MessageBox.Show("This application type is not exist.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                this.Close();
            }

            lblIdValue.Text = _applicationType.ID.ToString();
            tbTitle.Text = _applicationType.Title;
            tbFees.Text = _applicationType.Fees.ToString();
        }

        private void frmUpdateApplicationType_Load(object sender, EventArgs e)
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
            return (_applicationType.Title == tbTitle.Text.Trim() &&
                _applicationType.Fees == fees);
        }

        private void _FillApplicationTypeData()
        {
            _applicationType.Title = tbTitle.Text;
            _applicationType.Fees = Convert.ToDecimal(tbFees.Text.Trim());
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

            _FillApplicationTypeData();

            if (_applicationType.Save())
            {
                MessageBox.Show("The application type updated successfully.", "Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("The application type didn't update.", "Save Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
