using DVLD_Presentation.Applications.Application_Types;
using DVLD_Presentation.General;
using DVLD_Presentation.Login;
using DVLD_Presentation.People;
using DVLD_Presentation.Properties;
using DVLD_Presentation.Tests.Test_Types;
using DVLD_Presentation.Users;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace DVLD_Presentation
{
    public partial class frmMain : Form
    {
        private frmLogin _frmLogin;

        private short _MenuSize;
        private short _Sup1MenuSize;
        private short _Sup2MenuSize;
        
        private ToolStripMenuItem _tsmiApplications;
        private ToolStripMenuItem _tsmiPeople;
        private ToolStripMenuItem _tsmiDrivers;
        private ToolStripMenuItem _tsmiUsers;
        private ToolStripMenuItem _tsmiAccountSettings;

        public frmMain(frmLogin frm)
        {
            InitializeComponent();

            _frmLogin = frm;
        }

        // Applicatoins Menu section.
        private void _PrepareNewDrivingLicenseMenuOptions(ToolStripMenuItem ParentMenu)
        {
            //------//Local License.
            ToolStripMenuItem tsmiLocalLicense = new ToolStripMenuItem("Local License",
               Resources.Local_16);

            tsmiLocalLicense.Font = new Font("Segoe UI", _Sup2MenuSize, FontStyle.Bold);
            tsmiLocalLicense.ImageScaling = ToolStripItemImageScaling.None;

            ParentMenu.DropDownItems.Add(tsmiLocalLicense);

            tsmiLocalLicense.Click += tsmiLocalLicense_Click;

            //------//International License.
            ToolStripMenuItem tsmiInternationalLicense = new ToolStripMenuItem("International License",
               Resources.International__16);

            tsmiInternationalLicense.Font = new Font("Segoe UI", _Sup2MenuSize, FontStyle.Bold);
            tsmiInternationalLicense.ImageScaling = ToolStripItemImageScaling.None;

            ParentMenu.DropDownItems.Add(tsmiInternationalLicense);

            tsmiInternationalLicense.Click += tsmiInternationalLicense_Click;
        }

        private void _PrepareDrivingLicensesServicesMenuOptions(ToolStripMenuItem ParentMenu)
        {
            ////Driving Licenses Services Menu Items.
            ToolStripMenuItem tsmiDrivingLicensesServices = new ToolStripMenuItem("Driving Licenses Services",
               Resources.Driver_License_48);

            tsmiDrivingLicensesServices.Font = new Font("Segoe UI", _MenuSize, FontStyle.Bold);
            tsmiDrivingLicensesServices.ImageScaling = ToolStripItemImageScaling.None;

            ParentMenu.DropDownItems.Add(tsmiDrivingLicensesServices);

            //----//New Driving License.
            ToolStripMenuItem tsmiNewDrivingLicense = new ToolStripMenuItem("New Driving License",
               Resources.New_Driving_License_32);

            tsmiNewDrivingLicense.Font = new Font("Segoe UI", _Sup1MenuSize, FontStyle.Bold);
            tsmiNewDrivingLicense.ImageScaling = ToolStripItemImageScaling.None;

            tsmiDrivingLicensesServices.DropDownItems.Add(tsmiNewDrivingLicense);

            _PrepareNewDrivingLicenseMenuOptions(tsmiNewDrivingLicense);

            //----//Renew Driving License.
            ToolStripMenuItem tsmiRenewDrivingLicense = new ToolStripMenuItem("Renew Driving License",
               Resources.Renew_Driving_License_32);

            tsmiRenewDrivingLicense.Font = new Font("Segoe UI", _Sup1MenuSize, FontStyle.Bold);
            tsmiRenewDrivingLicense.ImageScaling = ToolStripItemImageScaling.None;

            tsmiDrivingLicensesServices.DropDownItems.Add(tsmiRenewDrivingLicense);
            tsmiDrivingLicensesServices.DropDownItems.Add(new ToolStripSeparator());

            tsmiRenewDrivingLicense.Click += tsmiRenewDrivingLicense_Click;

            //----//Replacement For Lost Or Damaged License.
            ToolStripMenuItem tsmiReplacementForLostOrDamagedLicense = new ToolStripMenuItem("Replacement For Lost Or Damaged License",
               Resources.Damaged_Driving_License_32);

            tsmiReplacementForLostOrDamagedLicense.Font = new Font("Segoe UI", _Sup1MenuSize, FontStyle.Bold);
            tsmiReplacementForLostOrDamagedLicense.ImageScaling = ToolStripItemImageScaling.None;

            tsmiDrivingLicensesServices.DropDownItems.Add(tsmiReplacementForLostOrDamagedLicense);
            tsmiDrivingLicensesServices.DropDownItems.Add(new ToolStripSeparator());

            tsmiReplacementForLostOrDamagedLicense.Click +=
                tsmiReplacementForLostOrDamagedLicense_Click;

            //----//Release Detained Driving License.
            ToolStripMenuItem tsmiReleaseDetainedDrivingLicense = new ToolStripMenuItem("Release Detained Driving License",
               Resources.Detained_Driving_License_32);

            tsmiReleaseDetainedDrivingLicense.Font = new Font("Segoe UI", _Sup1MenuSize, FontStyle.Bold);
            tsmiReleaseDetainedDrivingLicense.ImageScaling = ToolStripItemImageScaling.None;

            tsmiDrivingLicensesServices.DropDownItems.Add(tsmiReleaseDetainedDrivingLicense);

            tsmiReleaseDetainedDrivingLicense.Click +=
                tsmiReleaseDetainedDrivingLicense_Click;

            //----//Retake Test.
            ToolStripMenuItem tsmiRetakeTest = new ToolStripMenuItem("Retake Test",
               Resources.Retake_Test_32);

            tsmiRetakeTest.Font = new Font("Segoe UI", _Sup1MenuSize, FontStyle.Bold);
            tsmiRetakeTest.ImageScaling = ToolStripItemImageScaling.None;

            tsmiDrivingLicensesServices.DropDownItems.Add(tsmiRetakeTest);

            tsmiRetakeTest.Click += tsmiRetakeTest_Click;
        }

        private void _PrepareManageApplicationsMenuOptions(ToolStripMenuItem ParentMenu)
        {
            ////Manage Applications Menu Items.
            ToolStripMenuItem tsmiManageApplications = new ToolStripMenuItem("Manage Applications",
               Resources.Manage_Applications_64);

            tsmiManageApplications.Font = new Font("Segoe UI", _MenuSize, FontStyle.Bold);
            tsmiManageApplications.ImageScaling = ToolStripItemImageScaling.None;

            ParentMenu.DropDownItems.Add(tsmiManageApplications);

            //----//Local Driving License Applications.
            ToolStripMenuItem tsmiLocalDrivingLicenseApplications = new ToolStripMenuItem("Local Driving License Applications",
               Resources.Driver_License_32);

            tsmiLocalDrivingLicenseApplications.Font = new Font("Segoe UI", _Sup1MenuSize, FontStyle.Bold);
            tsmiLocalDrivingLicenseApplications.ImageScaling = ToolStripItemImageScaling.None;

            tsmiManageApplications.DropDownItems.Add(tsmiLocalDrivingLicenseApplications);

            tsmiLocalDrivingLicenseApplications.Click += tsmiLocalDrivingLicenseApplications_Click;

            //----//International License Applications.
            ToolStripMenuItem tsmiInternationalLicenseApplications = new ToolStripMenuItem("International License Applications",
               Resources.International_32);

            tsmiInternationalLicenseApplications.Font = new Font("Segoe UI", _Sup1MenuSize, FontStyle.Bold);
            tsmiInternationalLicenseApplications.ImageScaling = ToolStripItemImageScaling.None;

            tsmiManageApplications.DropDownItems.Add(tsmiInternationalLicenseApplications);

            tsmiInternationalLicenseApplications.Click +=
                tsmiInternationalDrivingLicenseApplications_Click;
        }

        private void _PrepareDetainLicensesMenuOptions(ToolStripMenuItem ParentMenu)
        {
            //Detain Licenses Menu Items.
            ToolStripMenuItem tsmiDetainLicenses = new ToolStripMenuItem("Detain Licenses",
               Resources.Detain_64);

            tsmiDetainLicenses.Font = new Font("Segoe UI", _MenuSize, FontStyle.Bold);
            tsmiDetainLicenses.ImageScaling = ToolStripItemImageScaling.None;

            ParentMenu.DropDownItems.Add(tsmiDetainLicenses);

            //----//Manage Detained Licenses.
            ToolStripMenuItem tsmiManageDetainedLicenses = new ToolStripMenuItem("Manage Detained Licenses",
               Resources.Detain_32);

            tsmiManageDetainedLicenses.Font = new Font("Segoe UI", _Sup1MenuSize, FontStyle.Bold);
            tsmiManageDetainedLicenses.ImageScaling = ToolStripItemImageScaling.None;

            tsmiDetainLicenses.DropDownItems.Add(tsmiManageDetainedLicenses);

            tsmiManageDetainedLicenses.Click += tsmiManageDetainedLicenses_Click;

            //----//Detain License.
            ToolStripMenuItem tsmiDetainLicense = new ToolStripMenuItem("Detain License",
               Resources.Detain_32);

            tsmiDetainLicense.Font = new Font("Segoe UI", _Sup1MenuSize, FontStyle.Bold);
            tsmiDetainLicense.ImageScaling = ToolStripItemImageScaling.None;

            tsmiDetainLicenses.DropDownItems.Add(tsmiDetainLicense);

            tsmiDetainLicense.Click += tsmiDetainLicense_Click;

            //----//Release Detained License.
            ToolStripMenuItem tsmiReleaseDetainedLicense = new ToolStripMenuItem("Release Detained License",
               Resources.Release_Detained_License_32);

            tsmiReleaseDetainedLicense.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            tsmiReleaseDetainedLicense.ImageScaling = ToolStripItemImageScaling.None;

            tsmiDetainLicenses.DropDownItems.Add(tsmiReleaseDetainedLicense);

            tsmiReleaseDetainedLicense.Click += tsmiReleaseDetainedLicense_Click;
        }

        private void _PrepareManageApplicationTypesMenuOption(ToolStripMenuItem ParentMenu)
        {
            ToolStripMenuItem tsmiManageApplicationTypes = new ToolStripMenuItem("Manage Application Types",
               Resources.Application_Types_64);

            tsmiManageApplicationTypes.Font = new Font("Segoe UI", _MenuSize, FontStyle.Bold);
            tsmiManageApplicationTypes.ImageScaling = ToolStripItemImageScaling.None;

            ParentMenu.DropDownItems.Add(tsmiManageApplicationTypes);

            tsmiManageApplicationTypes.Click += tsmiManageApplicationTypes_Click;
        }

        private void _PrepareManageTestTypesMenuOption(ToolStripMenuItem ParentMenu)
        {
            ToolStripMenuItem tsmiManageTestTypes = new ToolStripMenuItem("Manage Test Types",
               Resources.Test_Type_64);

            tsmiManageTestTypes.Font = new Font("Segoe UI", _MenuSize, FontStyle.Bold);
            tsmiManageTestTypes.ImageScaling = ToolStripItemImageScaling.None;

            ParentMenu.DropDownItems.Add(tsmiManageTestTypes);

            tsmiManageTestTypes.Click += tsmiManageTestTypes_Click;
        }

        private void _PrepareApplicationsMenuOptions()
        {
            _PrepareDrivingLicensesServicesMenuOptions(_tsmiApplications);

            _tsmiApplications.DropDownItems.Add(new ToolStripSeparator());

            _PrepareManageApplicationsMenuOptions(_tsmiApplications);

            _tsmiApplications.DropDownItems.Add(new ToolStripSeparator());

            _PrepareDetainLicensesMenuOptions(_tsmiApplications);

            _tsmiApplications.DropDownItems.Add(new ToolStripSeparator());

            _PrepareManageApplicationTypesMenuOption(_tsmiApplications);

            _PrepareManageTestTypesMenuOption(_tsmiApplications);
        }

        // Account Menu section.
        private void _PrepareCurrentUserInfoMenuOption(ToolStripMenuItem ParentMenu)
        {
            ToolStripMenuItem tsmiCurrentUserInfo = new ToolStripMenuItem("Current User Info",
                Resources.PersonDetails_32);

            tsmiCurrentUserInfo.Font = new Font("Segoe UI", _MenuSize, FontStyle.Bold);
            tsmiCurrentUserInfo.ImageScaling = ToolStripItemImageScaling.None;

            ParentMenu.DropDownItems.Add(tsmiCurrentUserInfo);

            tsmiCurrentUserInfo.Click += tsmiCurrentUserInfo_Click;
        }

        private void _PrepareChangePasswordMenuOption(ToolStripMenuItem ParentMenu)
        {
            ToolStripMenuItem tsmiChangePassword = new ToolStripMenuItem("Change Password",
                Resources.Password_32);

            tsmiChangePassword.Font = new Font("Segoe UI", _MenuSize, FontStyle.Bold);
            tsmiChangePassword.ImageScaling = ToolStripItemImageScaling.None;

            ParentMenu.DropDownItems.Add(tsmiChangePassword);

            tsmiChangePassword.Click += tsmiChangePassword_Click;
        }

        private void _PrepareSignOutMenuOption(ToolStripMenuItem ParentMenu)
        {
            ToolStripMenuItem tsmiSignOut = new ToolStripMenuItem("Sign Out",
                Resources.sign_out_32__2);

            tsmiSignOut.Font = new Font("Segoe UI", _MenuSize, FontStyle.Bold);
            tsmiSignOut.ImageScaling = ToolStripItemImageScaling.None;

            ParentMenu.DropDownItems.Add(tsmiSignOut);

            tsmiSignOut.Click += tsmiSignOut_Click;
        }

        private void _PrepareAccountSettingsMenuOptions()
        {
            _PrepareCurrentUserInfoMenuOption(_tsmiAccountSettings);

            _PrepareChangePasswordMenuOption(_tsmiAccountSettings);

            _tsmiAccountSettings.DropDownItems.Add(new ToolStripSeparator());

            _PrepareSignOutMenuOption(_tsmiAccountSettings);
        }

        //////////////////////////////////
        private void _PrepareMainOptions()
        {
            _tsmiApplications = new ToolStripMenuItem("Applications",
                Resources.Applications_64);
            _tsmiApplications.Font = new Font("Segoe UI", _MenuSize, FontStyle.Bold);
            _tsmiApplications.ImageScaling = ToolStripItemImageScaling.None;

            _tsmiPeople = new ToolStripMenuItem("People",
                Resources.People_64);
            _tsmiPeople.Font = new Font("Segoe UI", _MenuSize, FontStyle.Bold);
            _tsmiPeople.ImageScaling = ToolStripItemImageScaling.None;
            _tsmiPeople.Click += tsmiPeople_Click;

            _tsmiDrivers = new ToolStripMenuItem("Drivers",
                Resources.Drivers_64);
            _tsmiDrivers.Font = new Font("Segoe UI", _MenuSize, FontStyle.Bold);
            _tsmiDrivers.ImageScaling = ToolStripItemImageScaling.None;
            _tsmiDrivers.Click += tsmiDrivers_Click;

            _tsmiUsers = new ToolStripMenuItem("Users",
                Resources.users_64);
            _tsmiUsers.Font = new Font("Segoe UI", _MenuSize, FontStyle.Bold);
            _tsmiUsers.ImageScaling = ToolStripItemImageScaling.None;
            _tsmiUsers.Click += tsmiUsers_Click;

            _tsmiAccountSettings = new ToolStripMenuItem("Account Settings",
                Resources.account_settings_64);
            _tsmiAccountSettings.Font = new Font("Segoe UI", _MenuSize, FontStyle.Bold);
            _tsmiAccountSettings.ImageScaling = ToolStripItemImageScaling.None;

            msMainMenu.Items.Add(_tsmiApplications);
            msMainMenu.Items.Add(_tsmiPeople);
            msMainMenu.Items.Add(_tsmiDrivers);
            msMainMenu.Items.Add(_tsmiUsers);
            msMainMenu.Items.Add(_tsmiAccountSettings);
        }

        private void _PrepareContextMenueOptions()
        {
            _PrepareMainOptions();

            _PrepareAccountSettingsMenuOptions();

            _PrepareApplicationsMenuOptions();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            _MenuSize = 12;
            _Sup1MenuSize = 12;
            _Sup2MenuSize = 12;

            this.Icon = Resources.DVLD_Icon;

            _PrepareContextMenueOptions();
        }

        //TSMI
        // Applications section.
        //--------------------------
        //------------
        //------
        private void tsmiLocalLicense_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }
        private void tsmiInternationalLicense_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }
        //------------
        private void tsmiRenewDrivingLicense_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }
        //------------
        private void tsmiReplacementForLostOrDamagedLicense_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }
        //------------
        private void tsmiReleaseDetainedDrivingLicense_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }
        //------------
        private void tsmiRetakeTest_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }
        //--------------------------
        //------------
        private void tsmiLocalDrivingLicenseApplications_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }
        //------------
        private void tsmiInternationalDrivingLicenseApplications_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }
        //--------------------------
        //------------
        private void tsmiManageDetainedLicenses_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }
        //------------
        private void tsmiDetainLicense_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }
        //------------
        private void tsmiReleaseDetainedLicense_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }
        //--------------------------
        private void tsmiManageApplicationTypes_Click(object sender, EventArgs e)
        {
            frmListApplicationTypes frm = new frmListApplicationTypes();
            frm.ShowDialog();
        }
        //--------------------------
        private void tsmiManageTestTypes_Click(object sender, EventArgs e)
        {
            frmListTestTypes frm = new frmListTestTypes();
            frm.ShowDialog();
        }

        // People section.
        private void tsmiPeople_Click(object sender, EventArgs e)
        {
            frmListPeople frm = new frmListPeople();
            frm.ShowDialog();
        }

        // Drivers section.
        private void tsmiDrivers_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        // Users section.
        private void tsmiUsers_Click(object sender, EventArgs e)
        {
            frmListUsers frm = new frmListUsers();
            frm.ShowDialog();
        }

        // Account Settings section.
        private void tsmiCurrentUserInfo_Click(object sender, EventArgs e)
        {
            frmUserInfo frm = new frmUserInfo(clsGlobal.CurrentUser.Id);
            frm.ShowDialog();
        }

        private void tsmiChangePassword_Click(object sender, EventArgs e)
        {
            frmChangePassword frm = new frmChangePassword(clsGlobal.CurrentUser.Id);
            frm.ShowDialog();
        }

        private void tsmiSignOut_Click(object sender, EventArgs e)
        {
            clsGlobal.CurrentUser = null;
            _frmLogin.Show();
            this.Close();
        }

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
