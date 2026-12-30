using DVLD_Business;
using DVLD_Presentation.General;
using DVLD_Presentation.Properties;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace DVLD_Presentation.Users
{
    public partial class frmListUsers : Form
    {
        private DataTable _dtUsers = clsUser.GetAllUsers();

        private clsUser _DeletedUser;

        private string _LastFilter;
        private bool _IsColumnsHeadersInitiated;

        public frmListUsers()
        {
            InitializeComponent();
        }

        private void _SavePrevFilter()
        {
            if (_dtUsers != null)
                _LastFilter = _dtUsers.DefaultView.RowFilter;
        }

        private void _LoadPrevFilter()
        {
            if (_dtUsers != null)
                _dtUsers.DefaultView.RowFilter = _LastFilter;
        }

        private void _RefreshDataGridView()
        {
            _SavePrevFilter();

            _dtUsers = clsUser.GetAllUsers();

            dgvUsers.DataSource = _dtUsers;
            lblRecordsValue.Text = dgvUsers.Rows.Count.ToString();
            dgvUsers.CurrentCell = null;

            clsUtil.IsDataGridViewEmpty(dgvUsers, "No users to show");
            _BuildColumnsHeaders();

            _LoadPrevFilter();

            dgvUsers.ClearSelection();
            dgvUsers.CurrentCell = null;

            if (_dtUsers == null)
                cbSearchFilter.Enabled = false;
            else
                cbSearchFilter.Enabled = true;
        }

        private void frmListUsers_Shown(object sender, EventArgs e)
        {
            _RefreshDataGridView();
        }

        private void _PrepareContextMenueOptions()
        {
            cmsUserOptions.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            cmsUserOptions.ImageScalingSize = new Size(32, 32);

            ToolStripMenuItem tsmiShowUserDetails = new ToolStripMenuItem("Show Details",
                Resources.PersonDetails_32);
            ToolStripMenuItem tsmiAddNewUser = new ToolStripMenuItem("Add New User",
                Resources.Add_New_User_32);
            ToolStripMenuItem tsmiEdit = new ToolStripMenuItem("Edit",
                Resources.edit_32);
            ToolStripMenuItem tsmiDelete = new ToolStripMenuItem("Delete",
                Resources.Delete_32);

            cmsUserOptions.Items.Add(tsmiShowUserDetails);
            cmsUserOptions.Items.Add(new ToolStripSeparator());
            cmsUserOptions.Items.Add(tsmiAddNewUser);
            cmsUserOptions.Items.Add(tsmiEdit);
            cmsUserOptions.Items.Add(tsmiDelete);
            cmsUserOptions.Items.Add(new ToolStripSeparator());

            tsmiShowUserDetails.Click += tsmiShowUserDetails_Click;
            tsmiAddNewUser.Click += tsmiAddNewUser_Click;
            tsmiEdit.Click += tsmiEdit_Click;
            tsmiDelete.Click += tsmiDelete_Click;
        }

        private void _BuildColumnsHeaders()
        {
            if (_IsColumnsHeadersInitiated)
                return;

            if (dgvUsers.Rows.Count > 0)
            {
                dgvUsers.Columns[0].HeaderText = "User ID";
                dgvUsers.Columns[0].Width = 120;

                dgvUsers.Columns[1].HeaderText = "Person ID";
                dgvUsers.Columns[1].Width = 120;

                dgvUsers.Columns[2].HeaderText = "Full Name";
                dgvUsers.Columns[2].Width = 380;

                dgvUsers.Columns[3].HeaderText = "UserName";
                dgvUsers.Columns[3].Width = 160;

                dgvUsers.Columns[4].HeaderText = "Is Active";
                dgvUsers.Columns[4].Width = 103;

                _IsColumnsHeadersInitiated = true;
            }
        }

        private void _OnLoad()
        {
            _PrepareContextMenueOptions();

            cbSearchFilter.SelectedIndex = 0;
            lblRecordsValue.Text = dgvUsers.Rows.Count.ToString();

            dgvUsers.DataSource = _dtUsers;
            dgvUsers.ReadOnly = true;
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.ClearSelection();
            dgvUsers.Paint += clsUtil.DataGridView_Paint;
            clsUtil.IsDataGridViewEmpty(dgvUsers, "No users to show");

            _BuildColumnsHeaders();

            if (_dtUsers == null)
                cbSearchFilter.Enabled = false;
            else
                cbSearchFilter.Enabled = true;
        }

        private void frmListUsers_Load(object sender, EventArgs e)
        {
            _OnLoad();
        }

        private void cbSearchFilter_TextChanged(object sender, EventArgs e)
        {
            tbFilterValue.Text = string.Empty;

            // to reset error provider.
            epFilterValue.Clear();

            tbFilterValue.Visible = (cbSearchFilter.Text != "None");
            rbActive.Visible = (cbSearchFilter.Text == "Activity Status");
            rbInactive.Visible = (cbSearchFilter.Text == "Activity Status");

            if (cbSearchFilter.Text == "Activity Status")
                tbFilterValue.Visible = false;

            if (_dtUsers != null)
                _dtUsers.DefaultView.RowFilter = "";
            lblRecordsValue.Text = dgvUsers.Rows.Count.ToString();
        }

        private void tbFilterValue_TextChanged(object sender, EventArgs e)
        {
            string filterColumns = "";

            switch (cbSearchFilter.Text)
            {
                case "User ID":
                    filterColumns = "UserID";
                    break;

                case "Person ID":
                    filterColumns = "PersonID";
                    break;

                case "Full Name":
                    filterColumns = "FullName";
                    break;

                case "UserName":
                    filterColumns = "UserName";
                    break;

                case "Is Active":
                    filterColumns = "IsActive";
                    break;
                default:
                    filterColumns = "None";
                    break;
            }

            if (tbFilterValue.Text.Trim() == "" || filterColumns == "None")
            {
                _dtUsers.DefaultView.RowFilter = "";
                lblRecordsValue.Text = dgvUsers.Rows.Count.ToString();
                rbActive.Checked = false;
                rbInactive.Checked = false;
                return;
            }

            if (filterColumns == "UserID" || filterColumns == "PersonID")
                _dtUsers.DefaultView.RowFilter = string.Format("[{0}] = {1}", filterColumns, tbFilterValue.Text.Trim());
            else
                _dtUsers.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", filterColumns, tbFilterValue.Text.Trim());

            lblRecordsValue.Text = dgvUsers.Rows.Count.ToString();
        }

        private void tbFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbSearchFilter.Text == "User ID" || cbSearchFilter.Text == "Person ID")
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                    epFilterValue.SetError(tbFilterValue,
                    "ID is only numbers");
                }
                else
                {
                    e.Handled = false;
                    epFilterValue.SetError(tbFilterValue,
                    "");
                }
            }
        }

        private void rbActive_CheckedChanged(object sender, EventArgs e)
        {
            _dtUsers.DefaultView.RowFilter = string.Format("[{0}] = {1}", "IsActive", true);
            lblRecordsValue.Text = dgvUsers.Rows.Count.ToString();
        }

        private void rbInactive_CheckedChanged(object sender, EventArgs e)
        {
            _dtUsers.DefaultView.RowFilter = string.Format("[{0}] = {1}", "IsActive", false);
            lblRecordsValue.Text = dgvUsers.Rows.Count.ToString();
        }

        private void rbActivity_VisibleChanged(object sender, EventArgs e)
        {
            rbActive.Checked = false;
            rbInactive.Checked = false;
        }

        private void tsmiShowUserDetails_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null)
            {
                MessageBox.Show("Please select a cell to show info.",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            frmUserInfo frm = new frmUserInfo((int)dgvUsers.CurrentRow.Cells["UserID"].Value);
            frm.ShowDialog();
        }

        private void tsmiAddNewUser_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser frm = new frmAddUpdateUser();
            frm.ShowDialog();
            _RefreshDataGridView();
        }

        private void tsmiEdit_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null)
            {
                MessageBox.Show("Please select a cell to edit user.",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            frmAddUpdateUser frm =
                new frmAddUpdateUser((int)dgvUsers.CurrentRow.Cells["UserID"].Value);
            frm.ShowDialog();
            _RefreshDataGridView();
        }

        private void tsmiDelete_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null)
            {
                MessageBox.Show("Please select a cell to delete it.",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this user ?",
                "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.No)
                return;

            _DeletedUser = 
                clsUser.FindByUserId((int)dgvUsers.CurrentRow.Cells["UserID"].Value);
            if (_DeletedUser != null)
            {
                if (_DeletedUser.Delete())
                {
                    MessageBox.Show("The user deleted successfully.", "Deleted",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _RefreshDataGridView();
                }
                else
                {
                    MessageBox.Show("Failed to delete the user.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("The user not found.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            _DeletedUser = null;
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser frm = new frmAddUpdateUser();
            frm.ShowDialog();
            _RefreshDataGridView();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
