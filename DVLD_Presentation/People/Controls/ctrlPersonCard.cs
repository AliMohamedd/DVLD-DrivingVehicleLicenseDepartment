using DVLD_Business;
using DVLD_Presentation.General;
using DVLD_Presentation.Properties;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace DVLD_Presentation.People.Controls
{
    public partial class ctrlPersonCard : UserControl
    {
        private clsPerson _Person;

        private int _PersonID = -1;

        public int PersonID
        {
            get { return _PersonID; }
        }

        public clsPerson SelectedPersonInfo
        {
            get { return _Person; }
        }

        public ctrlPersonCard()
        {
            InitializeComponent();
        }

        private void ctrlPersonCard_Load(object sender, EventArgs e)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(0, 0, pbPersonImage.Width, pbPersonImage.Height);
            pbPersonImage.Region = new Region(path);

            lnklblEditPersonInfo.Visible = false;
        }

        public void LoadPersonInfo(int PersonID)
        {
            _Person = clsPerson.Find(PersonID);
            if (_Person == null)
            {
                ResetPersonInfo();
                MessageBox.Show("No Person with PersonID = " + PersonID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillPersonInfo();
        }

        public void LoadPersonInfo(string NationalNo)
        {
            _Person = clsPerson.Find(NationalNo);
            if (_Person == null)
            {
                ResetPersonInfo();
                MessageBox.Show("No Person with National No. = " + NationalNo.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillPersonInfo();
        }

        private void _LoadPersonImage()
        {
            if (_Person.ImagePath != "")
                pbPersonImage.ImageLocation = clsUtil.LoadImagePath(_Person.ImagePath);

            if (pbPersonImage.ImageLocation == null)
            {
                pbPersonImage.Image =
                    clsUtil.CropImageToSquare(
                    (_Person.Gendor == 0) ? Resources.Male_512 : Resources.Female_512,
                    pbPersonImage.Width);
            }

            pbIconGendor.Image =
                (_Person.Gendor == 0) ? Resources.Man_32 : Resources.Woman_32;
        }

        private void _FillPersonInfo()
        {
            lnklblEditPersonInfo.Visible = true;

            _PersonID = (int)_Person.Id;
            lblPersonIdValue.Text = _Person.Id.ToString();
            lblNameValue.Text = _Person.FullName;
            lblNationalNoValue.Text = _Person.NationalNumber;
            lblGendorValue.Text = (_Person.Gendor == 0) ? "Male" : "Female";
            lblEmailValue.Text = _Person.Email;
            lblAddressValue.Text = _Person.Address;
            lblDateOfBirthValue.Text = clsFormat.StringDate((DateTime)_Person.DateOfBirth);
            lblPhoneValue.Text = _Person.Phone;
            lblCountryValue.Text = _Person.countryInfo.CountryName;

            _LoadPersonImage();

            //OnPersonChanged?.Invoke(_Person.ID);
        }

        public void ResetPersonInfo()
        {
            string defaultValue = "[????]";

            _PersonID = -1;

            lnklblEditPersonInfo.Visible = false;

            lblPersonIdValue.Text = "N/A";
            lblNameValue.Text = defaultValue;
            lblNationalNoValue.Text = defaultValue;
            lblGendorValue.Text = defaultValue;
            lblEmailValue.Text = defaultValue;
            lblAddressValue.Text = defaultValue;
            lblDateOfBirthValue.Text = defaultValue;
            lblPhoneValue.Text = defaultValue;
            lblCountryValue.Text = defaultValue;
            pbIconGendor.Image = Resources.Man_32;
            pbPersonImage.Image =
                    clsUtil.CropImageToSquare(Resources.Male_512,
                    pbPersonImage.Width);
        }

        private void lnklblEditPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmAddUpdatePerson frm = new frmAddUpdatePerson(_PersonID);
            frm.ShowDialog();

            LoadPersonInfo(_PersonID);
        }
    }
}
