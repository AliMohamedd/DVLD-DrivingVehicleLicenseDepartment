using DVLD_Business;
using DVLD_Presentation.General;
using DVLD_Presentation.Properties;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace DVLD_Presentation.People
{
    public partial class frmListPeople : Form
    {
        private static DataTable _dtAllPeople = clsPerson.GetAllPeople();

        private DataTable _dtPeople = _dtAllPeople.DefaultView.ToTable(false, "PersonID", "NationalNo", "FirstName",
                                                     "SecondName", "ThirdName", "LastName", "GendorCaption",
                                                     "DateOfBirth", "CountryName", "Phone", "Email");

        private DataTable _dtCountries = clsCountry.GetAllCountries();

        private string _LastFilter;

        private clsPerson _DeletedPerson;
        private bool _IsColumnsHeadersInitiated;

        public frmListPeople()
        {
            InitializeComponent();
        }

        private void _SavePrevFilter()
        {
            _LastFilter = _dtPeople.DefaultView.RowFilter;
        }

        private void _LoadPrevFilter()
        {
            _dtPeople.DefaultView.RowFilter = _LastFilter;
        }

        private void _RefreshDataGridView()
        {
            _SavePrevFilter();

            _dtAllPeople = clsPerson.GetAllPeople();
            _dtPeople = _dtAllPeople.DefaultView.ToTable(false, "PersonID", "NationalNo", "FirstName",
                                                     "SecondName", "ThirdName", "LastName", "GendorCaption",
                                                     "DateOfBirth", "CountryName", "Phone", "Email");

            dgvPeople.DataSource = _dtPeople;
            lblRecordsValue.Text = dgvPeople.Rows.Count.ToString();
            dgvPeople.CurrentCell = null;

            clsUtil.IsDataGridViewEmpty(dgvPeople, "No people to show");
            _BuildColumnsHeaders();

            _LoadPrevFilter();

            dgvPeople.ClearSelection();
            dgvPeople.CurrentCell = null;

            if (_dtPeople == null)
                cbSearchFilter.Enabled = false;
            else
                cbSearchFilter.Enabled = true;
        }

        private void frmListPeople_Shown(object sender, EventArgs e)
        {
            _RefreshDataGridView();
        }

        private void _LoadCountriesToComboBox()
        {
            foreach (DataRow row in _dtCountries.Rows)
            {
                cbNationalityValues.Items.Add(row["CountryName"]);
            }
        }

        private void _PrepareContextMenueOptions()
        {
            cmsPersonOptions.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            cmsPersonOptions.ImageScalingSize = new Size(32, 32);

            ToolStripMenuItem tsmiShowDetails = new ToolStripMenuItem("Show Details",
                Resources.PersonDetails_32);
            ToolStripMenuItem tsmiAddNewPerson = new ToolStripMenuItem("Add New Person",
                Resources.AddPerson_32);
            ToolStripMenuItem tsmiEdit = new ToolStripMenuItem("Edit",
                Resources.edit_32);
            ToolStripMenuItem tsmiDelete = new ToolStripMenuItem("Delete",
                Resources.Delete_32);

            cmsPersonOptions.Items.Add(tsmiShowDetails);
            cmsPersonOptions.Items.Add(new ToolStripSeparator());
            cmsPersonOptions.Items.Add(tsmiAddNewPerson);
            cmsPersonOptions.Items.Add(tsmiEdit);
            cmsPersonOptions.Items.Add(tsmiDelete);
            cmsPersonOptions.Items.Add(new ToolStripSeparator());

            tsmiShowDetails.Click += tsmiShowDetails_Click;
            tsmiAddNewPerson.Click += tsmiAddNewPerson_Click;
            tsmiEdit.Click += tsmiEdit_Click;
            tsmiDelete.Click += tsmiDelete_Click;
        }

        private void _BuildColumnsHeaders()
        {
            if (_IsColumnsHeadersInitiated)
                return;

            if (dgvPeople.Rows.Count > 0)
            {
                dgvPeople.Columns[0].HeaderText = "Person ID";
                dgvPeople.Columns[0].Width = 115;

                dgvPeople.Columns[1].HeaderText = "National No.";
                dgvPeople.Columns[1].Width = 132;

                dgvPeople.Columns[2].HeaderText = "First Name";
                dgvPeople.Columns[2].Width = 125;

                dgvPeople.Columns[3].HeaderText = "Second Name";
                dgvPeople.Columns[3].Width = 150;

                dgvPeople.Columns[4].HeaderText = "Third Name";
                dgvPeople.Columns[4].Width = 125;

                dgvPeople.Columns[5].HeaderText = "Last Name";
                dgvPeople.Columns[5].Width = 125;

                dgvPeople.Columns[6].HeaderText = "Gendor";
                dgvPeople.Columns[6].Width = 90;

                dgvPeople.Columns[7].HeaderText = "Date Of Birth";
                dgvPeople.Columns[7].Width = 140;
                dgvPeople.Columns[7].DefaultCellStyle.Format = clsFormat.DateFormat();

                dgvPeople.Columns[8].HeaderText = "Nationality";
                dgvPeople.Columns[8].Width = 120;

                dgvPeople.Columns[9].HeaderText = "Phone";
                dgvPeople.Columns[9].Width = 110;

                dgvPeople.Columns[10].HeaderText = "Email";
                dgvPeople.Columns[10].Width = 187;

                _IsColumnsHeadersInitiated = true;
            }
        }

        private void _OnLoad()
        {
            _LoadCountriesToComboBox();
            _PrepareContextMenueOptions();

            _IsColumnsHeadersInitiated = false;
            cbSearchFilter.SelectedIndex = 0;
            lblRecordsValue.Text = dgvPeople.Rows.Count.ToString();

            dgvPeople.DataSource = _dtPeople;
            dgvPeople.ReadOnly = true;
            dgvPeople.AllowUserToAddRows = false;
            dgvPeople.AllowUserToDeleteRows = false;
            dgvPeople.ClearSelection();
            dgvPeople.Paint += clsUtil.DataGridView_Paint;
            clsUtil.IsDataGridViewEmpty(dgvPeople, "No people to show");

            _BuildColumnsHeaders();

            if (_dtPeople == null)
                cbSearchFilter.Enabled = false;
            else
                cbSearchFilter.Enabled = true;
        }

        private void frmListPeople_Load(object sender, EventArgs e)
        {
            _OnLoad();
        }

        private void cbSearchFilter_TextChanged(object sender, EventArgs e)
        {
             tbFilterValue.Text = string.Empty;
        
            cbNationalityValues.Text = string.Empty;

            // To make DateTimePicker blank.
            dtpFilterValue.Format = DateTimePickerFormat.Custom;
            dtpFilterValue.CustomFormat = clsFormat.DateFormat();

            // to reset error provider.
            epFilterValue.Clear();

            tbFilterValue.Visible = (cbSearchFilter.Text != "None");
            dtpFilterValue.Visible = (cbSearchFilter.Text == "Date Of Birth");
            cbNationalityValues.Visible = (cbSearchFilter.Text == "Nationality");
            rbMale.Visible = (cbSearchFilter.Text == "Gendor");
            rbFemale.Visible = (cbSearchFilter.Text == "Gendor");

            if (cbSearchFilter.Text == "Date Of Birth" || cbSearchFilter.Text == "Nationality"
                || cbSearchFilter.Text == "Gendor")
                tbFilterValue.Visible = false;

            _dtPeople.DefaultView.RowFilter = "";
            lblRecordsValue.Text = dgvPeople.Rows.Count.ToString();
        }

        private void tbFilterValue_TextChanged(object sender, EventArgs e)
        {
            string filterColumns = "";

            switch (cbSearchFilter.Text)
            {
                case "Person ID":
                    filterColumns = "PersonID";
                    break;

                case "National No.":
                    filterColumns = "NationalNo";
                    break;

                case "First Name":
                    filterColumns = "FirstName";
                    break;

                case "Second Name":
                    filterColumns = "SecondName";
                    break;

                case "Third Name":
                    filterColumns = "ThirdName";
                    break;

                case "Last Name":
                    filterColumns = "LastName";
                    break;

                case "Gendor":
                    filterColumns = "GendorCaption";
                    break;

                case "Phone":
                    filterColumns = "Phone";
                    break;

                case "Email":
                    filterColumns = "Email";
                    break;

                default:
                    filterColumns = "None";
                    break;
            }

            if (tbFilterValue.Text.Trim() == "" || filterColumns == "None")
            {
                _dtPeople.DefaultView.RowFilter = "";
                lblRecordsValue.Text = dgvPeople.Rows.Count.ToString();
                return;
            }

            if (filterColumns == "PersonID")
                _dtPeople.DefaultView.RowFilter = string.Format("[{0}] = {1}", filterColumns, tbFilterValue.Text.Trim());
            else
                _dtPeople.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", filterColumns, tbFilterValue.Text.Trim());

            lblRecordsValue.Text = dgvPeople.Rows.Count.ToString();
        }

        private void tbFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            //this will allow only digits if person id is selected
            if (cbSearchFilter.Text == "Person ID")
            {
                if(!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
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

        private void dtpFilterValue_ValueChanged(object sender, EventArgs e)
        {
            dtpFilterValue.Format = DateTimePickerFormat.Custom;
            dtpFilterValue.CustomFormat = clsFormat.DateFormat();

            if (dtpFilterValue.Text.Trim() == "")
            {
                _dtPeople.DefaultView.RowFilter = "";
                lblRecordsValue.Text = dgvPeople.Rows.Count.ToString();
                return;
            }

            string columnName = "DateOfBirth";

            string filterDate = dtpFilterValue.Value.ToString("MM/dd/yyyy");

            _dtPeople.DefaultView.RowFilter =
                $"[{columnName}] >= #{filterDate}#";

            lblRecordsValue.Text = dgvPeople.Rows.Count.ToString();
        }

        private void cbNationalityValues_TextChanged(object sender, EventArgs e)
        {
            if (cbNationalityValues.Text.Trim() == "")
            {
                _dtPeople.DefaultView.RowFilter = "";
                lblRecordsValue.Text = dgvPeople.Rows.Count.ToString();
                return;
            }

            _dtPeople.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", "CountryName",
                                                            cbNationalityValues.Text.Trim());

            lblRecordsValue.Text = dgvPeople.Rows.Count.ToString();
        }

        private void rbMale_CheckedChanged(object sender, EventArgs e)
        {
            _dtPeople.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'",
                "GendorCaption", "Male");
            lblRecordsValue.Text = dgvPeople.Rows.Count.ToString();
        }

        private void rbFemale_CheckedChanged(object sender, EventArgs e)
        {
            _dtPeople.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'",
                "GendorCaption", "Female");
            lblRecordsValue.Text = dgvPeople.Rows.Count.ToString();
        }

        private void rbGendor_VisibleChanged(object sender, EventArgs e)
        {
            rbMale.Checked = false;
            rbFemale.Checked = false;
        }

        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            frmAddUpdatePerson frm = new frmAddUpdatePerson();
            frm.OnPersonAddedOrEdited += _RefreshDataGridView;
            frm.ShowDialog();
        }

        private void tsmiDelete_Click(object sender, EventArgs e)
        {
            if (dgvPeople.CurrentRow == null)
            {
                MessageBox.Show("Please select a cell to delete it.",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this Person ?",
                "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.No)
                return;

            _DeletedPerson = clsPerson.Find((int)dgvPeople.CurrentRow.Cells["PersonID"].Value);
            if (_DeletedPerson != null)
            {
                if (_DeletedPerson.Delete())
                {
                    if (clsUtil.DeletePersonImage(_DeletedPerson.ImagePath))
                        MessageBox.Show("The person deleted successfully.", "Deleted",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    else
                        MessageBox.Show("Image didn't deleted.", "Immage Issue",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);

                    _RefreshDataGridView();
                }
                else
                {
                    MessageBox.Show("Failed to delete the person due to its link(s) with other entities.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("The Person not found.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            _DeletedPerson = null;
        }

        private void tsmiEdit_Click(object sender, EventArgs e)
        {
            if (dgvPeople.CurrentRow == null)
            {
                MessageBox.Show("Please select a cell to edit Person.",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            frmAddUpdatePerson frm = 
                new frmAddUpdatePerson((int)dgvPeople.CurrentRow.Cells["PersonID"].Value);
            frm.OnPersonAddedOrEdited += _RefreshDataGridView;
            frm.ShowDialog();
        }

        private void tsmiAddNewPerson_Click(object sender, EventArgs e)
        {
            frmAddUpdatePerson frm = new frmAddUpdatePerson();
            frm.OnPersonAddedOrEdited += _RefreshDataGridView;
            frm.ShowDialog();
        }

        private void tsmiShowDetails_Click(object sender, EventArgs e)
        {
            if (dgvPeople.CurrentRow == null)
            {
                MessageBox.Show("Please select a cell to show info.",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            frmShowPersonInfo frm = 
                new frmShowPersonInfo((int)dgvPeople.CurrentRow.Cells["PersonID"].Value);
            frm.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
