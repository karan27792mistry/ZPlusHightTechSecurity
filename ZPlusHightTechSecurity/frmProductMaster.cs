
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PrintingApp.Common;
using ZPlusHightTechSecurity.Common;
using static System.Net.Mime.MediaTypeNames;
using static System.Net.WebRequestMethods;

namespace ZPlusHightTechSecurity
{
    public partial class frmProductMaster : Form
    {
        int pageNumber = 1;
        int pageSize = 10;
        int totalRecords = 0;
        int totalPages = 0;
        int productID = 0;
        private int _lastEditRowIndex = -1;
        public frmProductMaster()
        {
            InitializeComponent();
            try
            {
                dgvProduct.CellClick += dgvProduct_CellClick;
                //dgvProduct.CellPainting += dgvProduct_CellPainting;
                clearCntrol();
                LoadGrid();
                FormatGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Something want wrong!");
                return;
            }
        }

        private void btnSearchBatch_Click(object sender, EventArgs e)
        {

        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtTitle.Text == "")
                {
                    MessageBox.Show("Please enter product name!");
                    return;
                }

                //if (txtModelNo.Text == "")
                //{
                //    MessageBox.Show("Please enter model no.!");
                //    return;
                //}
                if (txtMRP.Text == "")
                {
                    MessageBox.Show("Please enter MRP.!");
                    return;
                }

                SqlHelper sqlHelper = new SqlHelper();
                int Qty = Convert.ToInt32(txtQty.Text);
                decimal MRP = Convert.ToDecimal(txtMRP.Text);
                string varStatus = "N";
                if (chkActive.Checked == true)
                {
                    varStatus = "Y";
                }
                btnAdd.Enabled = false;
                DataTable dt = sqlHelper.SaveProductMaster(productID, txtTitle.Text, txtDesc.Text,
                     txtSerialNo.Text, txtModelNo.Text, Qty, MRP, varStatus);

                if (dt != null && dt.Rows.Count > 0)
                {
                    clearCntrol();
                    LoadGrid();
                    FormatGrid();
                    btnAdd.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                btnAdd.Enabled = true;
                Common_Functions.LogException(this.GetType().Name.ToString(), System.Reflection.MethodBase.GetCurrentMethod().Name.ToString(), string.Empty, 1, "ZPlusHightTechSecurity", null, ex.Message.ToString());
                MessageBox.Show("Something want wrong!");
                return;
            }
        }

        private void LoadGrid()
        {
            SqlHelper sqlHelper = new SqlHelper();
            DataTable dt = sqlHelper.Get_ProductList(pageNumber, pageSize, txtSearch.Text);

            dgvProduct.DataSource = dt;
            if (dt.Rows.Count > 0)
                totalRecords = Convert.ToInt32(dt.Rows[0]["TotalRecords"]);
            else
                totalRecords = 0;

            totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            lblPagingInfo.Text = $"Page {pageNumber} of {totalPages}   Total Records: {totalRecords}";

            AddButtonsToGrid();
            dgvProduct.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProduct.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvProduct.DefaultCellStyle.SelectionBackColor = Color.White;
            dgvProduct.DefaultCellStyle.SelectionForeColor = Color.Black;
        }
        private void AddButtonsToGrid()
        {
            if (!dgvProduct.Columns.Contains("EditButton"))
            {               
                DataGridViewImageColumn editCol = new DataGridViewImageColumn();
                editCol.Name = "EditButton";
                editCol.HeaderText = "";
                editCol.Image = Properties.Resources.edit_icon;
                editCol.Width = 40;
                editCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                dgvProduct.Columns.Add(editCol);

            }
        }

        private void dgvProduct_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            FormatGrid();
        }

        private void FormatGrid()
        {
            dgvProduct.Columns["intID"].Visible = false;
            dgvProduct.Columns["decPrice"].Visible = false;
            dgvProduct.Columns["RowNum"].Visible = false;
            dgvProduct.Columns["varDescription"].Visible = false;
            dgvProduct.Columns["TotalRecords"].Visible = false;
            dgvProduct.Columns["varSerialNo"].Visible = false;
            dgvProduct.Columns["varProductName"].HeaderText = "Name";
            dgvProduct.Columns["varSerialNo"].HeaderText = "Serial No";
            dgvProduct.Columns["varModelNo"].HeaderText = "Model No";
            dgvProduct.Columns["intQty"].HeaderText = "Quantity";
            dgvProduct.Columns["decPrice"].HeaderText = "Price";
            dgvProduct.Columns["chrActive"].HeaderText = "Active";
        }

        private void dgvProduct_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ignore header row click
            if (e.RowIndex < 0)
                return;
            // Check if clicked column is the Edit button
            if (dgvProduct.Columns[e.ColumnIndex].Name == "EditButton")
            {
                // Reset all rows
                foreach (DataGridViewRow row in dgvProduct.Rows)
                    row.DefaultCellStyle.BackColor = Color.White;

                dgvProduct.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightSkyBlue;

                dgvProduct.ClearSelection();
                _lastEditRowIndex = e.RowIndex;

                // Get Product ID from grid
                productID = Convert.ToInt32(dgvProduct.Rows[e.RowIndex].Cells["intID"].Value);
                txtTitle.Text = dgvProduct.Rows[e.RowIndex].Cells["varProductName"].Value.ToString();
                txtDesc.Text = dgvProduct.Rows[e.RowIndex].Cells["varDescription"] == null ? "" : dgvProduct.Rows[e.RowIndex].Cells["varDescription"].Value.ToString();
                txtSerialNo.Text = dgvProduct.Rows[e.RowIndex].Cells["varSerialNo"] == null ? "" : dgvProduct.Rows[e.RowIndex].Cells["varSerialNo"].Value.ToString();
                txtModelNo.Text = dgvProduct.Rows[e.RowIndex].Cells["varModelNo"] == null ? "" : dgvProduct.Rows[e.RowIndex].Cells["varModelNo"].Value.ToString();
                txtQty.Text = dgvProduct.Rows[e.RowIndex].Cells["intQty"] == null ? "" : dgvProduct.Rows[e.RowIndex].Cells["intQty"].Value.ToString();
                txtMRP.Value = dgvProduct.Rows[e.RowIndex].Cells["decPrice"] == null ? 0 : Convert.ToDecimal(dgvProduct.Rows[e.RowIndex].Cells["decPrice"].Value);
                chkActive.Checked = false;
                if (dgvProduct.Rows[e.RowIndex].Cells["chrActive"].Value.ToString() == "Y")
                {
                    chkActive.Checked = true;
                }
            }
        }
        private void btnReset_Click(object sender, EventArgs e)
        {
            clearCntrol();
        }

        private void clearCntrol()
        {
            productID = 0;
            txtTitle.Text = "";
            txtDesc.Text = "";
            txtSerialNo.Text = "";
            txtModelNo.Text = "";
            txtQty.Text = "0";
            txtMRP.Value = 0;
            chkActive.Checked = false;
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            pageNumber = 1;
            LoadGrid();
            FormatGrid();
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (pageNumber > 1)
            {
                pageNumber--;
                LoadGrid();
                FormatGrid();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (pageNumber < totalPages)
            {
                pageNumber++;
                LoadGrid();
                FormatGrid();
            }
        }

        private void btnLast_Click(object sender, EventArgs e)
        {
            pageNumber = totalPages;
            LoadGrid();
            FormatGrid();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            pageNumber = 1;
            totalRecords = 0;
            totalPages = 0;
            LoadGrid();
            FormatGrid();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            pageNumber = 1;
            totalRecords = 0;
            totalPages = 0;
            LoadGrid();
            FormatGrid();
        }
    }
}


