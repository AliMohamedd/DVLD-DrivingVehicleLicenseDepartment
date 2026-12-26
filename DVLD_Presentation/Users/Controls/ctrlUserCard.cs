using DVLD_Business;
using System.Windows.Forms;

namespace DVLD_Presentation.Users.Controls
{
    public partial class ctrlUserCard : UserControl
    {
        private int _UserID = -1;
        private clsUser _User;

        public int UserID
        {
            get { return _UserID; }
        }

        public ctrlUserCard()
        {
            InitializeComponent();
        }

        public void LoadUserInfo(int UserID)
        {
            _User = clsUser.FindByUserID(UserID);

            if (_User == null)
            {
                _ResetPersonInfo();
                ctrlPersonCard1.ResetPersonInfo();
                MessageBox.Show("No User with UserID = " + UserID.ToString(), "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillUserInfo();
        }

        private void _FillUserInfo()
        {
            ctrlPersonCard1.LoadPersonInfo(_User.PersonID);
            lblUserIdValue.Text = _User.Id.ToString();
            lblUserNameValue.Text = _User.UserName.ToString();

            if (_User.IsActive)
                lblActivityStatusValue.Text = "Active";
            else
                lblActivityStatusValue.Text = "Inactive";
        }

        private void _ResetPersonInfo()
        {
            string defaultValue = "[???]";
            ctrlPersonCard1.ResetPersonInfo();
            lblUserID.Text = defaultValue;
            lblUserName.Text = defaultValue;
            lblActivityStatusValue.Text = defaultValue;
        }
    }
}
