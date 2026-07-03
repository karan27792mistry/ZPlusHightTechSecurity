using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using iTextSharp.text;
using Org.BouncyCastle.Asn1.Cmp;
using PrintingApp.Common;
using ZPlusHightTechSecurity.Common;

namespace ZPlusHightTechSecurity
{
    public partial class frmHome: Form
    {
        public frmHome()
        {
            InitializeComponent();           
            try
            {
                // Bring label above panel
                lblReplacementTitel.BringToFront();
                lblServiceTitle.BringToFront();

                FixPanelTitle(pnlServiceCall, lblServiceTitle);
                FixPanelTitle(pnlReplacement, lblReplacementTitel);

                LoadGrid();
                dgvQuery.CellClick += dgvQuery_CellClick;
                dgvReplaceMent.CellClick += dgvReplaceMent_CellClick;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Something want wrong!");
                return;
            }
           
        }

        private void FixPanelTitle(Panel panel, Label label)
        {
            label.AutoSize = true;
            label.BackColor = this.BackColor; // match form background
            label.Padding = new Padding(6, 0, 6, 0);
            label.Font = new System.Drawing.Font("Segoe UI", 9F, FontStyle.Bold);

            label.Location = new Point(
                panel.Left + 20,
                panel.Top - (label.Height / 2) + 2
            );

            label.BringToFront();
        }

        private void FormatGrid()
        {
            // ReplaceMent
            dgvReplaceMent.Columns["intReplacementId"].Visible = false;
            dgvReplaceMent.Columns["varAddress"].Visible = false;
            dgvReplaceMent.Columns["varPartyName"].HeaderText = "Party Name";
            dgvReplaceMent.Columns["varMobileNo"].HeaderText = "Mobile No";
            dgvReplaceMent.Columns["varCity"].HeaderText = "City";
            dgvReplaceMent.Columns["dtDate"].HeaderText = "Date";
            dgvReplaceMent.Columns["varProductName"].HeaderText = "Product Name";
            dgvReplaceMent.Columns["varModelNo"].HeaderText = "Model No";
            dgvReplaceMent.Columns["varFault"].HeaderText = "Fault";

            // Query
            dgvQuery.Columns["intID"].Visible = false;          
            dgvQuery.Columns["varAddress"].Visible = false;
            //dgvQuery.Columns["varProductDetail"].Visible = false;           
            dgvQuery.Columns["varRemark"].Visible = false;
            dgvQuery.Columns["chrStatus"].Visible = false;           
            dgvQuery.Columns["varPartyName"].HeaderText = "Party Name";
            dgvQuery.Columns["varMobileNo"].HeaderText = "Mobile No.";
            dgvQuery.Columns["varCity"].HeaderText = "City";
            dgvQuery.Columns["varTechnicianName"].HeaderText = "Technician Name";
            dgvQuery.Columns["varTechnicianNumber"].HeaderText = "Technician No.";
            dgvQuery.Columns["chrStatus"].HeaderText = "Status";
            dgvQuery.Columns["varFault"].HeaderText = "Fault";
            dgvQuery.Columns["dtCreatedDate"].HeaderText = "Created Date";
            dgvQuery.Columns["varProductDetail"].HeaderText = "Product Detail";

        }

        private void LoadGrid()
        {
            SqlHelper sqlHelper = new SqlHelper();
            DataSet ds = sqlHelper.Get_DashbordData();
            dgvReplaceMent.DataSource = ds.Tables[0];          
            dgvReplaceMent.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReplaceMent.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            dgvQuery.DataSource = ds.Tables[1];
            dgvQuery.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvQuery.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            AddButtonsToReplaceMentGrid();
            FormatGrid();
        }
        private void AddButtonsToReplaceMentGrid()
        {
            if (!dgvReplaceMent.Columns.Contains("EditIcon"))
            {
                DataGridViewImageColumn editCol = new DataGridViewImageColumn();
                editCol.Name = "EditIcon";
                editCol.HeaderText = "";
                editCol.Image = Properties.Resources.edit_icon;
                editCol.Width = 40;
                editCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                dgvReplaceMent.Columns.Add(editCol);
            }

            if (!dgvQuery.Columns.Contains("EditIcon"))
            {
                DataGridViewImageColumn editCol = new DataGridViewImageColumn();
                editCol.Name = "EditIcon";
                editCol.HeaderText = "";
                editCol.Image = Properties.Resources.edit_icon;
                editCol.Width = 40;
                editCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                dgvQuery.Columns.Add(editCol);
            }


            //// DELETE ICON COLUMN
            //if (!dgvReplaceMent.Columns.Contains("DownloadIcon"))
            //{
            //    DataGridViewImageColumn downloadCol = new DataGridViewImageColumn();
            //    downloadCol.Name = "DownloadIcon";
            //    downloadCol.HeaderText = "";
            //    downloadCol.Image = Properties.Resources.download_icon;
            //    downloadCol.Width = 40;
            //    downloadCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
            //    dgvReplaceMent.Columns.Add(downloadCol);
            //}
            dgvReplaceMent.RowTemplate.Height = 20;
        }


        private void dgvQuery_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ignore header row click
            if (e.RowIndex < 0)
                return;
            // Check if clicked column is the Edit button
            if (dgvQuery.Columns[e.ColumnIndex].Name == "EditIcon")
            {
                // Get Product ID from grid
               int  QueryID = Convert.ToInt32(dgvQuery.Rows[e.RowIndex].Cells["intID"].Value);
                // Close existing form if already open
                FrmMaster master = Application.OpenForms["FrmMaster"] as FrmMaster;

                if (master != null)
                {
                    //master.LoadPage(new frmClientQuery(QueryID));
                    master.OpenEnquiryPage(QueryID);
                }
            }           
        }

        private void dgvReplaceMent_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ignore header row click
            if (e.RowIndex < 0)
                return;
            // Check if clicked column is the Edit button
            if (dgvReplaceMent.Columns[e.ColumnIndex].Name == "EditIcon")
            {
                // Get Product ID from grid
                int ReplacementId = Convert.ToInt32(dgvReplaceMent.Rows[e.RowIndex].Cells["intReplacementId"].Value);
                FrmMaster master = Application.OpenForms["FrmMaster"] as FrmMaster;

                if (master != null)
                {
                    //master.LoadPage(new frmReplaceMent(ReplacementId));
                    master.OpenReplaceMentPage(ReplacementId);
                }

            }
        }

    }
}
