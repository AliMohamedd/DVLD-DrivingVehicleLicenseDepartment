using DVLD_Business;
using DVLD_Presentation.General;
using DVLD_Presentation.Properties;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace DVLD_Presentation.Applications.Application_Types
{
    public partial class frmListApplicationTypes : Form
    {
        private DataTable _dtAllApplicationTypes;

        private bool _IsColumnsHeadersInitiated;

        public frmListApplicationTypes()
        {
            InitializeComponent();
        }

        private void _BuildColumnsHeaders()
        {
            if (_IsColumnsHeadersInitiated)
                return;

            if (dgvApplicationTypes.Rows.Count > 0)
            {
                dgvApplicationTypes.Columns[0].HeaderText = "ID";
                dgvApplicationTypes.Columns[0].Width = 107;

                dgvApplicationTypes.Columns[1].HeaderText = "Title";
                dgvApplicationTypes.Columns[1].Width = 450;

                dgvApplicationTypes.Columns[2].HeaderText = "Fees";
                dgvApplicationTypes.Columns[2].Width = 150;

                _IsColumnsHeadersInitiated = true;
            }
        }

        private void _OnLoad()
        {
            _PrepareContextMenueOptions();

            _dtAllApplicationTypes = clsApplicationType.GetAllApplicationTypes();
            dgvApplicationTypes.DataSource = _dtAllApplicationTypes;
            dgvApplicationTypes.ReadOnly = true;
            dgvApplicationTypes.AllowUserToAddRows = false;
            dgvApplicationTypes.AllowUserToDeleteRows = false;
            dgvApplicationTypes.Paint += clsUtil.DataGridView_Paint;
            clsUtil.IsDataGridViewEmpty(dgvApplicationTypes, "No Application Types to show");

            _BuildColumnsHeaders();

            lblRecordsValue.Text = dgvApplicationTypes.Rows.Count.ToString();
        }

        private void frmManageApplicationTypes_Load(object sender, EventArgs e)
        {
            _OnLoad();
        }

        private void frmListApplicationTypes_Shown(object sender, EventArgs e)
        {
            dgvApplicationTypes.ClearSelection();
            dgvApplicationTypes.CurrentCell = null;
        }

        private void _PrepareContextMenueOptions()
        {
            cmsApplicationTypesOptions.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            cmsApplicationTypesOptions.ImageScalingSize = new Size(32, 32);

            ToolStripMenuItem tsmiEditApplicationType = new ToolStripMenuItem("Edit Application Type",
                Resources.edit_32);

            cmsApplicationTypesOptions.Items.Add(new ToolStripSeparator());
            cmsApplicationTypesOptions.Items.Add(tsmiEditApplicationType);
            cmsApplicationTypesOptions.Items.Add(new ToolStripSeparator());


            tsmiEditApplicationType.Click += tsmiEditApplicationType_Click;
        }

        private void tsmiEditApplicationType_Click(object sender, EventArgs e)
        {
            if (dgvApplicationTypes.CurrentCell == null)
            {
                MessageBox.Show("Please select a cell to edit application type.",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                cmsApplicationTypesOptions.Close();
                return;
            }

            // frmEditApplicationType frm = new frmEditApplicationType((int)dgvApplicationTypes.CurrentRow.Cells[0].Value);
            // frm.ShowDialog();
            frmManageApplicationTypes_Load(null, null);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
