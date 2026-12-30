using DVLD_Business;
using DVLD_Presentation.General;
using DVLD_Presentation.Properties;
using System;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Windows.Forms;

namespace DVLD_Presentation.People
{
    public partial class frmAddUpdatePerson : Form
    {
        private enum enMode { AddNew = 0, Update = 1 };
        public enum enGendor { Male = 0, Female = 1 };

        //Event for returning PersonId.
        public delegate void DataBackEventHandler(object sender, int PersonID);
        public event DataBackEventHandler DataBack;

        //Event for indicating that the person added or updated.
        public event Action OnPersonAddedOrEdited;


        private enMode _Mode;
        private int _PersonID;
        private string _LoadedNationalNo;
        private string _LoadedImagePath;
        private string _NewImageFileName;
        clsPerson _Person;

        public frmAddUpdatePerson()
        {
            InitializeComponent();

            _Mode = enMode.AddNew;
            _PersonID = -1;
        }

        public frmAddUpdatePerson(int personId)
        {
            InitializeComponent();

            _Mode = enMode.Update;
            _PersonID = personId;
        }

        private void _FillCountriesInComboBox()
        {
            DataTable dtCountries = clsCountry.GetAllCountries();

            foreach (DataRow row in dtCountries.Rows)
            {
                cbCountry.Items.Add(row["CountryName"]);
            }
        }

        private void _ResetDefaultValues()
        {
            //Fill all countries in the combo box.
            _FillCountriesInComboBox();

            if (_Mode == enMode.AddNew)
            {
                clsUtil.SetLabelTextCentered(lblTitle, "Add New Person");
                this.Text = "Add New Person";
                _Person = new clsPerson();
            }
            else
            {
                clsUtil.SetLabelTextCentered(lblTitle, "Update Person");
                this.Text = "Update Person";
            }
                

            //Load default image for the person.
            pbPersonImage.Image = Resources.Male_512;

            //Set visibility of clear link label image.
            lnklblClearImage.Visible = (pbPersonImage.ImageLocation != null);

            //Set allowed date range.
            dtpDateOfBirth.MaxDate = DateTime.Now.AddYears(-18);
            dtpDateOfBirth.Value = dtpDateOfBirth.MaxDate;
            dtpDateOfBirth.MinDate = DateTime.Now.AddYears(-100);

            //Set default country.
            cbCountry.SelectedIndex = cbCountry.FindString("Egypt");

            string defaultValue = "";
            tbFirstName.Text = defaultValue;
            tbSecondName.Text = defaultValue;
            tbThirdName.Text = defaultValue;
            tbLastName.Text = defaultValue;
            tbNationalNo.Text = defaultValue;
            rbMale.Checked = true;
            tbPhone.Text = defaultValue;
            tbEmail.Text = defaultValue;
            tbAddress.Text = defaultValue;
        }

        private void _LoadData()
        {
            _Person = clsPerson.Find(_PersonID);

            if (_Person == null)
            {
                MessageBox.Show("No person with ID = " + _PersonID, "Person Not Found",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
                return;
            }

            _LoadedNationalNo = _Person.NationalNumber;
            _NewImageFileName = _Person.ImagePath;

            lblPersonIdValue.Text = _PersonID.ToString();
            tbFirstName.Text = _Person.FirstName;
            tbSecondName.Text = _Person.SecondName;
            tbThirdName.Text = _Person.ThirdName;
            tbLastName.Text = _Person.LastName;
            tbNationalNo.Text = _Person.NationalNumber;
            dtpDateOfBirth.Value = _Person.DateOfBirth;

            if (_Person.Gendor == (byte)enGendor.Male)
                rbMale.Select();
            else
                rbFemale.Select();

            tbPhone.Text = _Person.Phone;
            tbEmail.Text = _Person.Email;
            cbCountry.SelectedIndex = cbCountry.FindString(_Person.CountryInfo.CountryName);
            tbAddress.Text = _Person.Address;
            pbPersonImage.ImageLocation = _Person.ImagePath;

            //load person image incase it was set.
            if (_Person.ImagePath != "")
            {
                pbPersonImage.ImageLocation = clsUtil.LoadImagePath(_Person.ImagePath);
                clsUtil.ApplyCircularDarkOverlay(pbPersonImage, false, 100);
                _LoadedImagePath = clsUtil.LoadImagePath(_Person.ImagePath);
            }       

            //hide/show the remove linke incase there is no image for the person.
            lnklblClearImage.Visible = (_Person.ImagePath != "");
        }

        private void frmAddUpdatePerson_Load(object sender, EventArgs e)
        {
            this.AutoValidate = AutoValidate.Disable;

            _ResetDefaultValues();

            if (_Mode == enMode.Update)
                _LoadData();
        }

        private void tbGeneralName_Validating(object sender, CancelEventArgs e)
        {
            TextBox temp = ((TextBox)sender);

            if (string.IsNullOrEmpty(temp.Text))
            {
                e.Cancel = true;
                epValidateInput.SetError(temp, "This field is required.");
            }

            if (!clsValidation.IsValidName(temp.Text))
            {
                e.Cancel = true;
                epValidateInput.SetError(temp, "Invalid format (allowed: A to Z and \'-\')");
            }
            else if (temp.Text.Length < 3)
            {
                e.Cancel = true;
                epValidateInput.SetError(temp, "Name must be at least 3 chars.");
            }
            else
                epValidateInput.SetError(temp, null);
        }

        private void tbThirdName_Validating(object sender, CancelEventArgs e)
        {
            if (tbThirdName.Text.Trim() == "")
                return;

            if (!clsValidation.IsValidName(tbThirdName.Text))
            {
                e.Cancel = true;
                epValidateInput.SetError(tbThirdName, "Ivalid fromat (allowed: A to Z and \'-\')");
            }
            else if (tbThirdName.Text.Length < 3)
            {
                e.Cancel = true;
                epValidateInput.SetError(tbThirdName, "Name must be at least 3 chars.");
            }
            else
                epValidateInput.SetError(tbThirdName, null);
        }

        private bool _CheckNationalNumberUpdateMode()
        {
            return tbNationalNo.Text == _LoadedNationalNo;
        }

        private void tbNationalNo_Validating(object sender, CancelEventArgs e)
        {
            if (_CheckNationalNumberUpdateMode())
                return;

            if (string.IsNullOrEmpty(tbNationalNo.Text))
            {
                e.Cancel = true;
                epValidateInput.SetError(tbNationalNo, "This field is required.");
            }

            if (!clsValidation.IsValidNationalNumber(tbNationalNo.Text))
            {
                e.Cancel = true;
                epValidateInput.SetError(tbNationalNo, "Invalid format (allowed : A to Z and 0 to 9");
            }
            else
            {
                if (clsPerson.IsPersonExist(tbNationalNo.Text) && _Mode == enMode.AddNew)
                {
                    e.Cancel = true;
                    epValidateInput.SetError(tbNationalNo, "This national number is already exist.");
                }
                epValidateInput.SetError(tbNationalNo, null);
            }
        }

        private void tbPhone_Validating(object sender, CancelEventArgs e)
        {
            if (!clsValidation.IsValidPhoneNumber(tbPhone.Text))
            {
                e.Cancel = true;
                epValidateInput.SetError(tbPhone, "Invalid format (ex: 1xxxxxxx");
            }
            else if (tbPhone.Text.Length != 10)
            {
                e.Cancel = true;
                epValidateInput.SetError(tbPhone, "Number must be 10 digits");
            }
            else
                epValidateInput.SetError(tbPhone, null);
        }

        private void tbEmail_Validating(object sender, CancelEventArgs e)
        {
            if (tbEmail.Text.Trim() == "")
            {
                return;
            }      

            if (!clsValidation.IsValidEmail(tbEmail.Text))
            {
                e.Cancel = true;
                epValidateInput.SetError(tbEmail, "Invalid format " +
                "(allowed: [a-zA-Z0-9.!#$%&'*+-/=?^_`{|}~]@example.com)");
            }
            else
                epValidateInput.SetError(tbEmail, null);
        }

        private void tbAddress_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(tbAddress.Text))
            {
                e.Cancel = true;
                epValidateInput.SetError(tbAddress, "This field is required.");
            }

            if (!clsValidation.IsValidAddress(tbAddress.Text))
            {
                e.Cancel = true;
                epValidateInput.SetError(tbAddress, "Invalid format (allowed: \"a-z\", \"A-Z\" \"0-9\" \"-,\"");
            }
            else if (tbAddress.Text.Length < 15)
            {
                e.Cancel = true;
                epValidateInput.SetError(tbAddress, "Address must be at least 15 chars.");
            }
            else
                epValidateInput.SetError(tbAddress, null);
        }

        private void rbMale_CheckedChanged(object sender, EventArgs e)
        {
            if (pbPersonImage.ImageLocation == null)
                pbPersonImage.Image = Resources.Male_512;
        }

        private void rbFemale_CheckedChanged(object sender, EventArgs e)
        {
            if (pbPersonImage.ImageLocation == null)
                pbPersonImage.Image = Resources.Female_512;
        }

        private void lnklblSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ofdSetPersonImage.Multiselect = false;
            ofdSetPersonImage.Title = "Choose Image";
            ofdSetPersonImage.FileName = "";
            ofdSetPersonImage.Filter = "Image Files | *.jpeg; *.jpg; *.png";

            ofdSetPersonImage.InitialDirectory = clsGlobal.InitialChooseImagePath;

            if (ofdSetPersonImage.ShowDialog() == DialogResult.OK)
            {
                lnklblSetImage.Left -= 51;
                lnklblClearImage.Visible = true;

                pbPersonImage.ImageLocation = ofdSetPersonImage.FileName;
                //_IsImageChanged = true;

                clsUtil.ApplyCircularDarkOverlay(pbPersonImage, false, 100);
            }
        }

        private void lnklblClearImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            lnklblSetImage.Left += 51;
            lnklblClearImage.Visible = false;
            pbPersonImage.ImageLocation = null;

            if (rbMale.Checked)
                pbPersonImage.Image = Resources.Male_512;
            else
                pbPersonImage.Image = Resources.Female_512;

            clsUtil.ApplyCircularDarkOverlay(pbPersonImage, true);
        }

        private bool _IsTheSameData()
        {
            byte gendorHolder = (rbMale.Checked) ? (byte)enGendor.Male : (byte)enGendor.Female;
            bool isSameGendor = (_Person.Gendor == gendorHolder);
            bool isSameImage = (_LoadedImagePath == pbPersonImage.ImageLocation);
            return (_Person.FirstName == tbFirstName.Text &&
            _Person.SecondName == tbSecondName.Text &&
            _Person.ThirdName == tbThirdName.Text &&
            _Person.LastName == tbLastName.Text &&
            _Person.NationalNumber == tbNationalNo.Text &&
            _Person.DateOfBirth == dtpDateOfBirth.Value &&
            _Person.Phone == tbPhone.Text &&
            _Person.Email == tbEmail.Text &&
            _Person.NationalityCountryID == cbCountry.SelectedIndex + 1 &&
            _Person.Address == tbAddress.Text &&
            isSameGendor &&
            isSameImage);
        }

        private bool _HandlePersonImage()
        {
            //this procedure will handle the person image,
            //it will take care of deleting the old image from the folder
            //in case the image changed. and it will rename the new image with guid and 
            // place it in the images folder.


            //_Person.ImagePath contains the old Image, we check if it changed then we copy the new image
            string imagePath = clsUtil.LoadImagePath(_Person.ImagePath);
            if (imagePath != pbPersonImage.ImageLocation)
            {
                if (_Person.ImagePath != "")
                {
                    //first we delete the old image from the folder in case there is any.

                    try
                    {
                        
                        File.Delete(imagePath);
                    }
                    catch (IOException)
                    {
                        // We could not delete the file.
                        //log it later   
                    }
                }

                if (pbPersonImage.ImageLocation != null)
                {
                    //then we copy the new image to the image folder after we rename it
                    string SourceImageFile = pbPersonImage.ImageLocation.ToString();

                    if (clsUtil.CopyImageToProjectImagesFolder(ref SourceImageFile))
                    {
                        pbPersonImage.ImageLocation = clsUtil.LoadImagePath(SourceImageFile);
                        _NewImageFileName = SourceImageFile;
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Error Copying Image File", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
                else
                    _NewImageFileName = "";

            }
            return true;
        }

        private void _FillPersonData()
        {
            int NationalityCountryID = clsCountry.Find(cbCountry.Text.Trim()).Id;

            _Person.FirstName = tbFirstName.Text.Trim();
            _Person.SecondName = tbSecondName.Text.Trim();
            _Person.ThirdName = tbThirdName.Text.Trim();
            _Person.LastName = tbLastName.Text.Trim();
            _Person.NationalNumber = tbNationalNo.Text.Trim();
            _Person.Email = tbEmail.Text.Trim();
            _Person.Phone = tbPhone.Text.Trim();
            _Person.Address = tbAddress.Text.Trim();
            _Person.DateOfBirth = dtpDateOfBirth.Value;

            if (rbMale.Checked)
                _Person.Gendor = (byte)enGendor.Male;
            else
                _Person.Gendor = (byte)enGendor.Female;

            _Person.NationalityCountryID = NationalityCountryID;

            if (pbPersonImage.ImageLocation != null)
                _Person.ImagePath = _NewImageFileName;
            else
                _Person.ImagePath = "";
        }

        private void _Save()
        {
            if(!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid!, put the mouse over the red icon(s) to see the error(s).",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!_HandlePersonImage())
                return;

            _FillPersonData();

            if (_Person.Save())
            {
                lblPersonIdValue.Text = _Person.Id.ToString();
                //change form mode to update.
                _Mode = enMode.Update;
                clsUtil.SetLabelTextCentered(lblTitle, "Update Person");
                this.Text = "Update Person";

                if (pbPersonImage.ImageLocation != null)
                    _LoadedImagePath = clsUtil.LoadImagePath(_Person.ImagePath);
                else
                    _LoadedImagePath = null;

                MessageBox.Show("Data Saved Successfully.", "Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);


                //Trigger the events to the caller form.
                if (DataBack != null)
                    DataBack?.Invoke(this, (int)_Person.Id);

                if (OnPersonAddedOrEdited != null)
                    OnPersonAddedOrEdited?.Invoke();
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_Mode == enMode.Update && _IsTheSameData())
            {
                lblSaveFailed.Text = "No changes to save.";
                lblSaveFailed.Visible = true;
                return;
            }
            else
                lblSaveFailed.Visible = false;

            _Save();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
