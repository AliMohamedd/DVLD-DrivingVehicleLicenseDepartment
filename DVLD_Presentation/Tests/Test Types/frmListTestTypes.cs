using DVLD_Business;
using DVLD_Presentation.Applications.Application_Types;
using DVLD_Presentation.General;
using DVLD_Presentation.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Presentation.Tests.Test_Types
{
    public partial class frmListTestTypes : Form
    {
        private DataTable _dtAllTestTypes;

        private bool _IsColumnsHeadersInitiated;

        public frmListTestTypes()
        {
            InitializeComponent();
        }

        private void _BuildColumnsHeaders()
        {
            if (_IsColumnsHeadersInitiated)
                return;

            if (dgvTestTypes.Rows.Count > 0)
            {
                dgvTestTypes.Columns[0].HeaderText = "ID";
                dgvTestTypes.Columns[0].Width = 100;

                dgvTestTypes.Columns[1].HeaderText = "Title";
                dgvTestTypes.Columns[1].Width = 200;

                dgvTestTypes.Columns[2].HeaderText = "Description";
                dgvTestTypes.Columns[2].Width = 582;

                dgvTestTypes.Columns[3].HeaderText = "Fees";
                dgvTestTypes.Columns[3].Width = 107;

                _IsColumnsHeadersInitiated = true;
            }
        }

        private void _OnLoad()
        {
            _dtAllTestTypes = clsTestType.GetAllTestTypes();
            dgvTestTypes.DataSource = _dtAllTestTypes;
            dgvTestTypes.ReadOnly = true;
            dgvTestTypes.AllowUserToAddRows = false;
            dgvTestTypes.AllowUserToDeleteRows = false;
            dgvTestTypes.Paint += clsUtil.DataGridView_Paint;
            clsUtil.IsDataGridViewEmpty(dgvTestTypes, "No Test Types to show");

            _BuildColumnsHeaders();

            lblRecordsValue.Text = dgvTestTypes.Rows.Count.ToString();
        }

        private void frmManageTestTypes_Load(object sender, EventArgs e)
        {
            _PrepareContextMenueOptions();

            _OnLoad();
        }

        private void frmListTestTypes_Shown(object sender, EventArgs e)
        {
            dgvTestTypes.ClearSelection();
            dgvTestTypes.CurrentCell = null;
        }

        private void _PrepareContextMenueOptions()
        {
            cmsTestTypesOptions.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            cmsTestTypesOptions.ImageScalingSize = new Size(32, 32);

            ToolStripMenuItem tsmiEditTestType = new ToolStripMenuItem("Edit Test Type",
                Resources.edit_32);

            cmsTestTypesOptions.Items.Add(new ToolStripSeparator());
            cmsTestTypesOptions.Items.Add(tsmiEditTestType);
            cmsTestTypesOptions.Items.Add(new ToolStripSeparator());


            tsmiEditTestType.Click += tsmiEditTestType_Click;
        }

        private void tsmiEditTestType_Click(object sender, EventArgs e)
        {
            if (dgvTestTypes.CurrentCell == null)
            {
                MessageBox.Show("Please select a cell to edit test type.",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                cmsTestTypesOptions.Close();
                return;
            }

            //frmEditApplicationType frm = new frmEditApplicationType(
            //    (int)dgvTestTypes.CurrentRow.Cells[0].Value);
            //frm.ShowDialog();
            _OnLoad();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
