using DVLD_Business;
using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace DVLD_Presentation.People.Controls
{
    public partial class ctrlPersonCardWithSearch : UserControl
    {
        public event Action<int> OnPersonSelected;

        public int PersonID
        {
            get { return ctrlPersonCard1.PersonID; }
        }

        public clsPerson SelectedPersonInfo
        {
            get { return ctrlPersonCard1.SelectedPersonInfo; }
        }

        private bool _ShowAddPerson = true;
        public bool ShowAddPerson
        {
            get
            {
                return _ShowAddPerson;
            }
            set
            {
                _ShowAddPerson = value;
                btnAddNewPerson.Visible = _ShowAddPerson;
            }
        }

        private bool _FilterEnabled;
        public bool FilterEnabled
        {
            get
            {
                return _FilterEnabled;
            }
            set
            {
                _FilterEnabled = value;
                gbFilters.Enabled = _FilterEnabled;
            }
        }

        public ctrlPersonCardWithSearch()
        {
            InitializeComponent();

            ShowAddPerson = true;
            FilterEnabled = true;
        }

        private void ctrlPersonCardWithSearch_Load(object sender, EventArgs e)
        {
            cbSearchFilter.SelectedIndex = 0;
            tbFilterValue.Focus();
            ctrlPersonCard1.ResetPersonInfo();
        }

        public void LoadPersonInfo(int PersonID)
        {
            cbSearchFilter.SelectedIndex = 0;
            tbFilterValue.Text = PersonID.ToString();
            SearchOnPerson();
        }

        public void ResetFilter()
        {
            tbFilterValue.Clear();
            ctrlPersonCard1.ResetPersonInfo();
        }

        private void SearchOnPerson()
        {
            switch (cbSearchFilter.Text)
            {
                case "Person ID":
                    ctrlPersonCard1.LoadPersonInfo(int.Parse(tbFilterValue.Text));
                    break;

                case "National No.":
                    ctrlPersonCard1.LoadPersonInfo(tbFilterValue.Text);
                    break;

                default:
                    break;
            }

            if (OnPersonSelected != null && FilterEnabled)
                // Raise the event with a parameter
                OnPersonSelected?.Invoke(ctrlPersonCard1.PersonID);
        }

        private void btnSearchPerson_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                //Here we dont continue becuase the form is not valid
                MessageBox.Show("Some fields are not valid!, put the mouse over the red icon(s) to see the error",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            SearchOnPerson();
        }

        private void btnAddNewPerson_Click(object sender, EventArgs e)
        {
            frmAddUpdatePerson frm1 = new frmAddUpdatePerson();
            frm1.DataBack += DataBackEvent;
            frm1.ShowDialog();
        }

        private void DataBackEvent(object sender, int PersonID)
        {
            cbSearchFilter.SelectedIndex = 0;
            tbFilterValue.Text = PersonID.ToString();
            ctrlPersonCard1.LoadPersonInfo(PersonID);
        }

        private void cbSearchFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            tbFilterValue.Text = "";
            tbFilterValue.Focus();
        }

        private void tbFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Check if the pressed key is Enter (character code 13)
            if (e.KeyChar == (char)13)
                btnSearchPerson.PerformClick();

            //this will allow only digits if person id is selected
            if (cbSearchFilter.Text == "Person ID")
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                    epValidateInput.SetError(tbFilterValue,
                    "ID is only numbers");
                }
                else
                {
                    e.Handled = false;
                    epValidateInput.SetError(tbFilterValue,
                    "");
                }
            }
        }

        private void tbFilterValue_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(tbFilterValue.Text.Trim()))
            {
                e.Cancel = true;
                epValidateInput.SetError(tbFilterValue, "This field is required!");
            }
            else
                epValidateInput.SetError(tbFilterValue, null);
        }

        public void FilterFocus()
        {
            tbFilterValue.Focus();
        }
    }
}
