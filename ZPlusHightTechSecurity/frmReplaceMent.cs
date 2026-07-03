using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using iTextSharp.text.pdf;
using iTextSharp.text;
using PrintingApp.Common;
using ZPlusHightTechSecurity.Common;
using Image = iTextSharp.text.Image;
using Rectangle = iTextSharp.text.Rectangle;

namespace ZPlusHightTechSecurity
{
    public partial class frmReplaceMent : Form
    {

        int pageNumber = 1;
        int pageSize = 5;
        int totalRecords = 0;
        int totalPages = 0;

        int ReplaceMent_ProductID = 0;
        int Tmp_ReplaceMentProductID = 0;
        int ReplaceMentID = 0;
        private DataTable dtProduct;
        bool bDashbord = false;

        private int _lastEditRowIndex = -1;
        private int _lastEditRowIndexRP = -1;
        public frmReplaceMent(int? ID = 0)
        {
            InitializeComponent();

            try
            {


                if (ID != null)
                {
                    if (ID != 0)
                    {
                        txtSearch.Text = "0000" + ID.ToString();
                        bDashbord = true;
                    }
                }

                cmbStatus.DataSource = GetStatusTable();
                cmbStatus.DisplayMember = "Name";
                cmbStatus.ValueMember = "value";

                //cmbpr
                DataTable dtProductStatus = new DataTable();
                dtProductStatus.Columns.Add("value", typeof(string));
                dtProductStatus.Columns.Add("Name", typeof(string));
                dtProductStatus.Rows.Add("0", "-- Select Status --");
                dtProductStatus.Rows.Add("Replace", "Replace");
                dtProductStatus.Rows.Add("Repair", "Repair");
                dtProductStatus.Rows.Add("Not Repair", "Not repair");
                dtProductStatus.Rows.Add("In Warranty", "In warranty");
                dtProductStatus.Rows.Add("Out Of Warranty", "Out of Warranty");

                cmbProductStatus.DataSource = dtProductStatus;
                cmbProductStatus.DisplayMember = "Name";
                cmbProductStatus.ValueMember = "value";

                cmbReplacementStatus.DataSource = GetOpenStatusTable();
                cmbReplacementStatus.DisplayMember = "Name";
                cmbReplacementStatus.ValueMember = "value";


                lblDispatchTitle.Parent = pnlDispatch.Parent;
                lblReplacement.Parent = pnlReplacement.Parent;

                // Bring label above panel
                lblDispatchTitle.BringToFront();
                lblReplacement.BringToFront();

                // Position label ON border
                lblDispatchTitle.Location = new Point(
                    pnlDispatch.Left + 15,
                    pnlDispatch.Top - (lblDispatchTitle.Height / 2)
                );

                lblReplacement.Location = new Point(
                   pnlReplacement.Left + 15,
                   pnlReplacement.Top - (lblReplacement.Height / 2)
               );

                LoadComboboxProduct();
                cmbSelectProduct.BackColor = Color.FromArgb(230, 240, 255);   // background
                cmbSelectProduct.ForeColor = Color.Black;                    // te
                this.Load += frmReplaceMent_Load;
                dgvProduct.CellClick += dgvProduct_CellClick;

                dgvReplaceMent.CellClick += dgvReplaceMent_CellClick;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Something want wrong!");
                return;
            }
        }
        private void LoadComboboxProduct()
        {
            try
            {
                SqlHelper sqlHelper = new SqlHelper();
                DataTable dt = sqlHelper.Get_ActiveProductList(0);

                // ✅ Add "Select Product" row at TOP
                DataRow dr = dt.NewRow();
                dr["intID"] = 0;
                dr["varProductName"] = "-- Select Product --";
                dt.Rows.InsertAt(dr, 0);
                // ---------------------------
                // NORMAL COMBOBOX
                // ---------------------------

                cmbSelectProduct.DataSource = dt;
                cmbSelectProduct.DisplayMember = "varProductName";
                cmbSelectProduct.ValueMember = "intID";


                // Auto-complete
                cmbSelectProduct.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                cmbSelectProduct.AutoCompleteSource = AutoCompleteSource.CustomSource;

                AutoCompleteStringCollection autoComplete = new AutoCompleteStringCollection();
                foreach (DataRow row in dt.Rows)
                    autoComplete.Add(row["varProductName"].ToString());

                cmbSelectProduct.AutoCompleteCustomSource = autoComplete;




            }
            catch (Exception ex)
            {
                Common_Functions.LogException(this.GetType().Name.ToString(), System.Reflection.MethodBase.GetCurrentMethod().Name.ToString(), string.Empty, 1, "PrintingApp", null, ex.Message.ToString());
            }
        }
        private DataTable GetStatusTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("value", typeof(string));
            dt.Columns.Add("Name", typeof(string));
            dt.Rows.Add("0", "-- Select Status --");
            dt.Rows.Add("New", "New");
            dt.Rows.Add("Dispatch", "Dispatch");
            //dt.Rows.Add("Replace", "Replace");
            //dt.Rows.Add("Repair", "Repair");
            dt.Rows.Add("Return", "Return");

            return dt;
        }

        private DataTable GetOpenStatusTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("value", typeof(string));
            dt.Columns.Add("Name", typeof(string));

            dt.Rows.Add("0", "-- Select Status --");
            dt.Rows.Add("O", "Open");
            dt.Rows.Add("C", "Close");

            return dt;
        }

        void SetBlankDate(DateTimePicker dtp)
        {
            dtp.Format = DateTimePickerFormat.Custom;
            dtp.CustomFormat = " ";
        }
        void ShowDate(DateTimePicker dtp)
        {
            dtp.Format = DateTimePickerFormat.Custom;
            dtp.CustomFormat = "dd-MM-yyyy";
        }

        private void dtDispatchDate_ValueChanged(object sender, EventArgs e)
        {
            ShowDate(dtDispatchDate);
        }

        private void dtReceivedDate_ValueChanged(object sender, EventArgs e)
        {
            ShowDate(dtReceivedDate);
        }

        private void dtDispatchDate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Back || e.KeyCode == Keys.Delete)
                SetBlankDate(dtDispatchDate);
        }

        private void dtReceivedDate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Back || e.KeyCode == Keys.Delete)
                SetBlankDate(dtReceivedDate);
        }

        private void frmReplaceMent_Load(object sender, EventArgs e)
        {
            SetBlankDate(dtDispatchDate);
            SetBlankDate(dtReceivedDate);
            dtDispatchDate.KeyDown += dtDispatchDate_KeyDown;
            dtReceivedDate.KeyDown += dtReceivedDate_KeyDown;
            dtProduct = new DataTable();
            dtProduct.Columns.Add("ReplaceMentID", typeof(int));
            dtProduct.Columns.Add("intReplacementProduct", typeof(int));
            dtProduct.Columns.Add("Replacement_ProductID", typeof(int));
            dtProduct.Columns.Add("ProductID", typeof(int));
            dtProduct.Columns.Add("ProductName", typeof(string));
            dtProduct.Columns.Add("SerialNo", typeof(string));
            dtProduct.Columns.Add("ModelNo", typeof(string));
            dtProduct.Columns.Add("varFault", typeof(string));
            dtProduct.Columns.Add("DispatchAdd", typeof(string));
            dtProduct.Columns.Add("dtDispatchDate", typeof(DateTime));
            dtProduct.Columns.Add("dtReceivedDate", typeof(DateTime));
            dtProduct.Columns.Add("DispatchNo", typeof(string));
            dtProduct.Columns.Add("varReplaceProductName", typeof(string));
            dtProduct.Columns.Add("varReplaceModelNo", typeof(string));
            dtProduct.Columns.Add("varReplaceSerialNo", typeof(string));
            dtProduct.Columns.Add("ProductStatus", typeof(string));
            dtProduct.Columns.Add("chrStatus", typeof(string));
            dtProduct.DefaultView.Sort = "Replacement_ProductID DESC";
            dgvProduct.DataSource = dtProduct.DefaultView;
            dgvProduct.DataSource = dtProduct;
            dgvProduct.Columns["ProductID"].Visible = false; // optional
            dgvProduct.Columns["Replacement_ProductID"].Visible = false;
            dgvProduct.Columns["ReplaceMentID"].Visible = false;
            dgvProduct.Columns["intReplacementProduct"].Visible = false;
            dgvProduct.Columns["varFault"].Visible = false;
            dgvProduct.Columns["DispatchAdd"].Visible = false;
            dgvProduct.Columns["DispatchNo"].Visible = false;
            dgvProduct.Columns["varReplaceProductName"].Visible = false;
            dgvProduct.Columns["varReplaceModelNo"].Visible = false;
            dgvProduct.Columns["varReplaceSerialNo"].Visible = false;
            dgvProduct.Columns["ProductStatus"].Visible = false;
            dgvProduct.Columns["dtDispatchDate"].Visible = false;
            dgvProduct.Columns["dtReceivedDate"].Visible = false;
            dgvProduct.Columns["chrStatus"].HeaderText = "Status";

            //dgvProduct.Columns["intQuoteProduct"].Visible = false;
            AddButtonsToGrid();
            dgvProduct.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProduct.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            dgvProduct.DefaultCellStyle.SelectionBackColor = Color.White;
            dgvProduct.DefaultCellStyle.SelectionForeColor = Color.Black;

            LoadGrid();
            FormatGrid();
            dgvReplaceMent.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReplaceMent.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvReplaceMent.DefaultCellStyle.SelectionBackColor = Color.White;
            dgvReplaceMent.DefaultCellStyle.SelectionForeColor = Color.Black;
            ClearInputsReplaceMent();
            ClearInputsProduct();
        }

        private void AddButtonsToGrid()
        {
            if (!dgvProduct.Columns.Contains("EditIcon"))
            {
                DataGridViewImageColumn editCol = new DataGridViewImageColumn();
                editCol.Name = "EditIcon";
                editCol.HeaderText = "";
                editCol.Image = Properties.Resources.edit_icon;
                editCol.Width = 40;
                editCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                dgvProduct.Columns.Add(editCol);
            }

            // DELETE ICON COLUMN
            if (!dgvProduct.Columns.Contains("DeleteIcon"))
            {
                DataGridViewImageColumn deleteCol = new DataGridViewImageColumn();
                deleteCol.Name = "DeleteIcon";
                deleteCol.HeaderText = "";
                deleteCol.Image = Properties.Resources.delete_icon;
                deleteCol.Width = 40;
                deleteCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                dgvProduct.Columns.Add(deleteCol);
            }
            dgvProduct.RowTemplate.Height = 20;
        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbStatus.SelectedValue == "D")
            {

            }
            else if (cmbStatus.SelectedValue == "R")
            {

            }
        }

        private void cmbSelectProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSelectProduct.SelectedValue != null)
            {
                int productId;

                if (int.TryParse(cmbSelectProduct.SelectedValue.ToString(), out productId))
                {
                    try
                    {
                        SqlHelper sqlHelper = new SqlHelper();
                        DataTable dt = sqlHelper.Get_ActiveProductList(productId);
                        if (dt != null && dt.Rows.Count > 0)
                        {
                            txtProductName.Text = dt.Rows[0]["varProductName"].ToString();
                            txtModelNo.Text = dt.Rows[0]["varModelNo"].ToString();
                        }
                    }
                    catch (Exception ex)
                    {
                        Common_Functions.LogException(this.GetType().Name.ToString(), System.Reflection.MethodBase.GetCurrentMethod().Name.ToString(), string.Empty, 1, "PrintingApp", null, ex.Message.ToString());
                    }
                }
            }
        }

        void BindDatePicker(DateTimePicker dtp, object gridValue)
        {
            if (gridValue == DBNull.Value)
            {
                dtp.Format = DateTimePickerFormat.Custom;
                dtp.CustomFormat = " ";
            }
            else
            {
                dtp.Format = DateTimePickerFormat.Custom;
                dtp.CustomFormat = "dd-MM-yyyy";
                dtp.Value = Convert.ToDateTime(gridValue);
            }
        }

        private void dgvProduct_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ignore header row click
            if (e.RowIndex < 0)
                return;
            // Check if clicked column is the Edit button

            // Reset all rows
            foreach (DataGridViewRow row in dgvProduct.Rows)
                row.DefaultCellStyle.BackColor = Color.White;
         
            int intReplaceMentProduct = Convert.ToInt32(dgvProduct.Rows[e.RowIndex].Cells["intReplaceMentProduct"].Value);
            ReplaceMent_ProductID = Convert.ToInt32(dgvProduct.Rows[e.RowIndex].Cells["ReplaceMent_ProductID"].Value);
            if (dgvProduct.Columns[e.ColumnIndex].Name == "EditIcon")
            {
                dgvProduct.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightSkyBlue;

                dgvProduct.ClearSelection();
                _lastEditRowIndex = e.RowIndex;
                cmbSelectProduct.SelectedValue = Convert.ToInt32(dgvProduct.Rows[e.RowIndex].Cells["ProductID"].Value);
                txtProductName.Text = dgvProduct.Rows[e.RowIndex].Cells["ProductName"].Value.ToString();
                txtModelNo.Text = dgvProduct.Rows[e.RowIndex].Cells["ModelNo"] == null ? "" : dgvProduct.Rows[e.RowIndex].Cells["ModelNo"].Value.ToString();
                txtSerialNo.Text = dgvProduct.Rows[e.RowIndex].Cells["SerialNo"] == null ? "" : dgvProduct.Rows[e.RowIndex].Cells["SerialNo"].Value.ToString();

                txtFault.Text = dgvProduct.Rows[e.RowIndex].Cells["varFault"] == null ? "" : dgvProduct.Rows[e.RowIndex].Cells["varFault"].Value.ToString();
                txtDispatchAdd.Text = dgvProduct.Rows[e.RowIndex].Cells["DispatchAdd"] == null ? "" : dgvProduct.Rows[e.RowIndex].Cells["DispatchAdd"].Value.ToString();
                txtDispatchNo.Text = dgvProduct.Rows[e.RowIndex].Cells["DispatchNo"] == null ? "" : dgvProduct.Rows[e.RowIndex].Cells["DispatchNo"].Value.ToString();

                BindDatePicker(dtDispatchDate, dgvProduct.Rows[e.RowIndex].Cells["dtDispatchDate"].Value);
                BindDatePicker(dtReceivedDate, dgvProduct.Rows[e.RowIndex].Cells["dtReceivedDate"].Value);
                txtReplaceProductName.Text = dgvProduct.Rows[e.RowIndex].Cells["varReplaceProductName"] == null ? "" : dgvProduct.Rows[e.RowIndex].Cells["varReplaceProductName"].Value.ToString();
                txtReplaceProductModel.Text = dgvProduct.Rows[e.RowIndex].Cells["varReplaceModelNo"] == null ? "" : dgvProduct.Rows[e.RowIndex].Cells["varReplaceModelNo"].Value.ToString();
                txtReplaceProductSerialNo.Text = dgvProduct.Rows[e.RowIndex].Cells["varReplaceSerialNo"] == null ? "" : dgvProduct.Rows[e.RowIndex].Cells["varReplaceSerialNo"].Value.ToString();
                cmbProductStatus.SelectedValue = dgvProduct.Rows[e.RowIndex].Cells["ProductStatus"] == null ? "0" : dgvProduct.Rows[e.RowIndex].Cells["ProductStatus"].Value.ToString();
                cmbStatus.SelectedValue = dgvProduct.Rows[e.RowIndex].Cells["chrStatus"] == null ? "0" : dgvProduct.Rows[e.RowIndex].Cells["chrStatus"].Value.ToString();

            }
            if (dgvProduct.Columns[e.ColumnIndex].Name == "DeleteIcon")
            {
                dgvProduct.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightSkyBlue;

                dgvProduct.ClearSelection();
                _lastEditRowIndex = e.RowIndex;

                DialogResult result = MessageBox.Show(
        "Are you sure you want to delete this product?",
        "Confirm Delete",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {                   
                    dgvProduct.Rows.Remove(dgvProduct.CurrentRow);
                    DataRow row = dtProduct.AsEnumerable().FirstOrDefault(r => r.Field<int>("ReplaceMent_ProductID") == ReplaceMent_ProductID);
                    if (row != null)
                    {
                        dtProduct.Rows.Remove(row);
                    }
                    ClearInputsProduct();
                }
            }
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtProductName.Text == "")
                {
                    MessageBox.Show("Please enter product name!");
                    return;
                }

                //if (txtModelNo.Text == "")
                //{
                //    MessageBox.Show("Please enter model no.!");
                //    return;
                //}

                if (txtSerialNo.Text == "")
                {
                    MessageBox.Show("Please enter serial no.!");
                    return;
                }

                DataRow row = dtProduct.NewRow();
                if (ReplaceMent_ProductID == 0)
                {
                    Tmp_ReplaceMentProductID++;
                    row["ProductID"] = Convert.ToInt32(cmbSelectProduct.SelectedValue);
                    row["ProductName"] = txtProductName.Text.Trim();
                    row["SerialNo"] = txtSerialNo.Text.Trim();
                    row["ModelNo"] = txtModelNo.Text.Trim();

                    row["varFault"] = txtFault.Text.Trim();
                    row["DispatchAdd"] = txtDispatchAdd.Text.Trim();
                    row["DispatchNo"] = txtDispatchNo.Text.Trim();
                    row["varReplaceProductName"] = txtReplaceProductName.Text.Trim();
                    row["varReplaceModelNo"] = txtReplaceProductModel.Text.Trim();
                    row["varReplaceSerialNo"] = txtReplaceProductSerialNo.Text.Trim();
                    row["ProductStatus"] = cmbProductStatus.SelectedValue == null ? "" : cmbProductStatus.SelectedValue.ToString().Trim();
                    row["chrStatus"] = cmbStatus.SelectedValue == null ? "" : cmbStatus.SelectedValue.ToString().Trim();

                    row["dtDispatchDate"] = dtDispatchDate.CustomFormat == " " ? DBNull.Value : (object)dtDispatchDate.Value;
                    row["dtReceivedDate"] = dtReceivedDate.CustomFormat == " " ? DBNull.Value : (object)dtReceivedDate.Value;

                    row["Replacement_ProductID"] = Tmp_ReplaceMentProductID;
                    row["intReplacementProduct"] = 0;
                    dtProduct.Rows.Add(row);
                }
                else
                {
                    DataRow rows = dtProduct.AsEnumerable()
                                .FirstOrDefault(r => r.Field<int>("Replacement_ProductID") == ReplaceMent_ProductID);

                    if (rows != null)
                    {
                        rows["ProductID"] = Convert.ToInt32(cmbSelectProduct.SelectedValue);
                        rows["ProductName"] = txtProductName.Text;
                        rows["ModelNo"] = txtModelNo.Text;
                        rows["SerialNo"] = txtSerialNo.Text.Trim();
                        rows["varFault"] = txtFault.Text.Trim();
                        rows["DispatchAdd"] = txtDispatchAdd.Text.Trim();
                        rows["DispatchNo"] = txtDispatchNo.Text.Trim();
                        rows["varReplaceProductName"] = txtReplaceProductName.Text.Trim();
                        rows["varReplaceModelNo"] = txtReplaceProductModel.Text.Trim();
                        rows["varReplaceSerialNo"] = txtReplaceProductSerialNo.Text.Trim();
                        rows["ProductStatus"] = cmbProductStatus.SelectedValue == null ? "" : cmbProductStatus.SelectedValue.ToString().Trim();
                        row["chrStatus"] = cmbStatus.SelectedValue == null ? "" : cmbStatus.SelectedValue.ToString().Trim();
                        rows["dtDispatchDate"] = dtDispatchDate.CustomFormat == " " ? DBNull.Value : (object)dtDispatchDate.Value;
                        rows["dtReceivedDate"] = dtReceivedDate.CustomFormat == " " ? DBNull.Value : (object)dtReceivedDate.Value;
                    }
                }
                ClearInputsProduct();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Something want wrong!");
                return;
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ClearInputsProduct();
        }

        private void ClearInputsProduct()
        {
            cmbSelectProduct.SelectedValue = 0;
            ReplaceMent_ProductID = 0;
            txtProductName.Clear();
            txtModelNo.Clear();
            txtSerialNo.Clear();
            txtFault.Clear();
            txtDispatchAdd.Clear();
            txtDispatchNo.Clear();
            txtReplaceProductName.Clear();
            txtReplaceProductModel.Clear();
            txtReplaceProductSerialNo.Clear();
            cmbStatus.SelectedValue = 0;
            cmbProductStatus.SelectedValue = 0;
            SetBlankDate(dtDispatchDate);
            SetBlankDate(dtReceivedDate);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtPartyName.Text == "")
                {
                    MessageBox.Show("Please enter party name!");
                    return;
                }

                if (txtMobileNo.Text == "")
                {
                    MessageBox.Show("Please enter mobile no.!");
                    return;
                }
                if (txtCity.Text == "")
                {
                    MessageBox.Show("Please enter city!");
                    return;
                }
                if (dtProduct.Rows.Count < 1)
                {
                    MessageBox.Show("Please add product!");
                    return;
                }
                if (cmbReplacementStatus.SelectedValue ==null)
                {
                    cmbReplacementStatus.SelectedValue = "0";
                }
                btnSave.Enabled = false;
                SqlHelper sqlHelper = new SqlHelper();
                DataTable dt = sqlHelper.SaveReplaceMentMaster(
                   ReplaceMentID,                 // 0 for new quote
                   txtPartyName.Text.Trim(),
                   txtMobileNo.Text.Trim(),
                   txtCity.Text.Trim(),
                   txtAddress.Text.Trim(),
                   dtDate.Value,
                   cmbReplacementStatus.SelectedValue.ToString()
                    );
                if (dt != null && dt.Rows.Count > 0)
                {
                    int newReplacementId = Convert.ToInt32(dt.Rows[0]["intReplacementId"]);
                    dt = sqlHelper.DeleteReplaceMentProduct(0, newReplacementId);
                    foreach (DataRow row in dtProduct.Rows)
                    {
                        row["ReplaceMentID"] = newReplacementId;
                    }
                    dt = sqlHelper.SaveReplaceMentProduct(dtProduct);
                    ClearInputsProduct();
                    ClearInputsReplaceMent();
                    LoadGrid();
                    btnSave.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                btnSave.Enabled = true;
                Common_Functions.LogException(this.GetType().Name.ToString(), System.Reflection.MethodBase.GetCurrentMethod().Name.ToString(), string.Empty, 1, "ZPlusHightTechSecurity", null, ex.Message.ToString());
                MessageBox.Show("Something want wrong!");
            }
        }

        private void ClearInputsReplaceMent()
        {
            ReplaceMentID = 0;
            txtPartyName.Clear();
            txtCity.Clear();
            txtAddress.Clear();
            txtMobileNo.Clear();
            cmbReplacementStatus.SelectedValue = "0";
            dtDate.Value = DateTime.Today;
            dtProduct.Clear();
            pageNumber = 1;
        }
        private void FormatGrid()
        {
            dgvReplaceMent.Columns["intReplacementId"].Visible = false;
            dgvReplaceMent.Columns["RowNum"].Visible = false;
            dgvReplaceMent.Columns["TotalRecords"].Visible = false;
            dgvReplaceMent.Columns["varPartyName"].HeaderText = "Party Name";
            dgvReplaceMent.Columns["varMobileNo"].HeaderText = "Mobile No";
            dgvReplaceMent.Columns["varCity"].HeaderText = "City";
            dgvReplaceMent.Columns["dtDate"].HeaderText = "Date";
        }

        private void LoadGrid()
        {
            SqlHelper sqlHelper = new SqlHelper();
            DataTable dt = sqlHelper.Get_ReplaceMentList(pageNumber, pageSize, txtSearch.Text, bDashbord);
            dgvReplaceMent.DataSource = dt;
            if (dt.Rows.Count > 0)
                totalRecords = Convert.ToInt32(dt.Rows[0]["TotalRecords"]);
            else
                totalRecords = 0;
            totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            lblPagingInfo.Text = $"Page {pageNumber} of {totalPages}   Total Records: {totalRecords}";
            dgvReplaceMent.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReplaceMent.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            AddButtonsToReplaceMentGrid();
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

            // DELETE ICON COLUMN
            if (!dgvReplaceMent.Columns.Contains("DeleteIcon"))
            {
                DataGridViewImageColumn deleteCol = new DataGridViewImageColumn();
                deleteCol.Name = "DeleteIcon";
                deleteCol.HeaderText = "";
                deleteCol.Image = Properties.Resources.delete_icon;
                deleteCol.Width = 40;
                deleteCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                dgvReplaceMent.Columns.Add(deleteCol);
            }

            // DELETE ICON COLUMN
            if (!dgvReplaceMent.Columns.Contains("DownloadIcon"))
            {
                DataGridViewImageColumn downloadCol = new DataGridViewImageColumn();
                downloadCol.Name = "DownloadIcon";
                downloadCol.HeaderText = "";
                downloadCol.Image = Properties.Resources.download_icon;
                downloadCol.Width = 40;
                downloadCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                dgvReplaceMent.Columns.Add(downloadCol);
            }
            dgvReplaceMent.RowTemplate.Height = 20;
        }

        private void dgvReplaceMent_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ignore header row click
            if (e.RowIndex < 0)
                return;
            try
            {
                // Reset all rows
                foreach (DataGridViewRow row in dgvReplaceMent.Rows)
                    row.DefaultCellStyle.BackColor = Color.White;               

                var intReplacementId = Convert.ToInt32(dgvReplaceMent.Rows[e.RowIndex].Cells["intReplacementId"].Value);
                SqlHelper sqlHelper = new SqlHelper();
                // Check if clicked column is the Edit button
                if (dgvReplaceMent.Columns[e.ColumnIndex].Name == "EditIcon")
                {
                    dgvReplaceMent.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightSkyBlue;

                    dgvReplaceMent.ClearSelection();
                    _lastEditRowIndexRP = e.RowIndex;

                    ClearInputsReplaceMent();
                    ClearInputsProduct();

                    DataSet dsResult = new DataSet();
                    dsResult = sqlHelper.Get_ReplaceMentDetail(intReplacementId);
                    ReplaceMentID = intReplacementId;
                    txtPartyName.Text = dsResult.Tables[0].Rows[0]["varPartyName"].ToString().Trim();
                    txtMobileNo.Text = dsResult.Tables[0].Rows[0]["varMobileNo"].ToString().Trim();
                    txtCity.Text = dsResult.Tables[0].Rows[0]["varCity"].ToString().Trim();
                    txtAddress.Text = dsResult.Tables[0].Rows[0]["varAddress"] == null ? "" : dsResult.Tables[0].Rows[0]["varAddress"].ToString().Trim();
                    dtDate.Value = dsResult.Tables[0].Rows[0]["dtDate"] == null ? DateTime.Now : Convert.ToDateTime(dsResult.Tables[0].Rows[0]["dtDate"]);
                    cmbReplacementStatus.SelectedValue = dsResult.Tables[0].Rows[0]["varReplacementStatus"] == null ? "0" : dsResult.Tables[0].Rows[0]["varReplacementStatus"].ToString();
                    Tmp_ReplaceMentProductID = 0;
                    for (int i = 0; i < dsResult.Tables[1].Rows.Count; i++)
                    {
                        DataRow row = dtProduct.NewRow();
                        Tmp_ReplaceMentProductID++;
                        row["ProductID"] = dsResult.Tables[1].Rows[i]["intProductID"] == null ? 0 : Convert.ToInt32(dsResult.Tables[1].Rows[i]["intProductID"]);
                        row["ProductName"] = dsResult.Tables[1].Rows[i]["varProductName"] == null ? "" : dsResult.Tables[1].Rows[i]["varProductName"].ToString().Trim();
                        row["ModelNo"] = dsResult.Tables[1].Rows[i]["varModelNo"] == null ? "" : dsResult.Tables[1].Rows[i]["varModelNo"].ToString().Trim();
                        row["SerialNo"] = dsResult.Tables[1].Rows[i]["varSerialNo"] == null ? "" : dsResult.Tables[1].Rows[i]["varSerialNo"].ToString().Trim();

                        row["varFault"] = dsResult.Tables[1].Rows[i]["varFault"] == null ? "" : dsResult.Tables[1].Rows[i]["varFault"].ToString().Trim();
                        row["DispatchAdd"] = dsResult.Tables[1].Rows[i]["varDispatchAdd"] == null ? "" : dsResult.Tables[1].Rows[i]["varDispatchAdd"].ToString().Trim();
                        row["DispatchNo"] = dsResult.Tables[1].Rows[i]["varDispatchNo"] == null ? "" : dsResult.Tables[1].Rows[i]["varDispatchNo"].ToString().Trim();
                        row["dtDispatchDate"] = dsResult.Tables[1].Rows[i]["dtDispatchDate"] == DBNull.Value ? (object)DBNull.Value : Convert.ToDateTime(dsResult.Tables[1].Rows[i]["dtDispatchDate"]);
                        row["dtReceivedDate"] = dsResult.Tables[1].Rows[i]["dtReceivedDate"] == DBNull.Value ? (object)DBNull.Value : Convert.ToDateTime(dsResult.Tables[1].Rows[i]["dtReceivedDate"]);

                        row["varReplaceProductName"] = dsResult.Tables[1].Rows[i]["varReplaceProductName"] == null ? "" : dsResult.Tables[1].Rows[i]["varReplaceProductName"].ToString().Trim();
                        row["varReplaceModelNo"] = dsResult.Tables[1].Rows[i]["varReplaceModelNo"] == null ? "" : dsResult.Tables[1].Rows[i]["varReplaceModelNo"].ToString().Trim();
                        row["varReplaceSerialNo"] = dsResult.Tables[1].Rows[i]["varReplaceSerialNo"] == null ? "" : dsResult.Tables[1].Rows[i]["varReplaceSerialNo"].ToString().Trim();
                        row["ProductStatus"] = dsResult.Tables[1].Rows[i]["varProductStatus"] == null ? "" : dsResult.Tables[1].Rows[i]["varProductStatus"].ToString().Trim();
                        row["chrStatus"] = dsResult.Tables[1].Rows[i]["chrStatus"] == null ? "" : dsResult.Tables[1].Rows[i]["chrStatus"].ToString().Trim();

                        row["Replacement_ProductID"] = Tmp_ReplaceMentProductID;
                        row["intReplacementProduct"] = dsResult.Tables[1].Rows[i]["intReplacementProduct"] == null ? 0 : Convert.ToInt32(dsResult.Tables[1].Rows[i]["intReplacementProduct"]);
                        dtProduct.Rows.Add(row);
                    }
                }
                if (dgvReplaceMent.Columns[e.ColumnIndex].Name == "DeleteIcon")
                {
                    dgvReplaceMent.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightSkyBlue;

                    dgvReplaceMent.ClearSelection();
                    _lastEditRowIndexRP = e.RowIndex;

                    DialogResult result = MessageBox.Show(
            "Are you sure you want to delete this record?",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);
                    if (result == DialogResult.Yes)
                    {                        
                        dgvReplaceMent.Rows.Remove(dgvReplaceMent.CurrentRow);
                        DataTable dtResult = new DataTable();
                        dtResult = sqlHelper.Delete_ReplaceMentId(intReplacementId);
                        ClearInputsProduct();
                        ClearInputsReplaceMent();
                        LoadGrid();
                    }
                }

                if (dgvReplaceMent.Columns[e.ColumnIndex].Name == "DownloadIcon")
                {
                    dgvReplaceMent.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightSkyBlue;

                    dgvReplaceMent.ClearSelection();
                    _lastEditRowIndexRP = e.RowIndex;

                    DataSet dsResult = new DataSet();
                    dsResult = sqlHelper.Get_ReplaceMentDetail(intReplacementId);
                    string folder = System.IO.Path.Combine(Application.StartupPath, "Upload");
                    // Create Upload folder if not exists
                    if (!Directory.Exists(folder))
                    {
                        Directory.CreateDirectory(folder);
                    }

                    string date = DateTime.Now.ToString("dd_MM_yyyy");   // NOTE: MM (month)
                    var fileName = dsResult.Tables[0].Rows[0]["varPartyName"].ToString().Trim() + "_ReturnAndReplacement" + "_" + date + ".pdf";
                    string filePath = System.IO.Path.Combine(folder, fileName);

                    SaveFileDialog dlg = new SaveFileDialog();
                    dlg.Filter = "PDF Files (*.pdf)|*.pdf";
                    dlg.FileName = fileName;

                    if (dlg.ShowDialog() == DialogResult.OK)
                    {
                        filePath = dlg.FileName;
                        string msg = GeneratePdf(filePath, dsResult.Tables[0], dsResult.Tables[1]);

                        MessageBox.Show(msg);
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                Common_Functions.LogException(this.GetType().Name.ToString(), System.Reflection.MethodBase.GetCurrentMethod().Name.ToString(), string.Empty, 1, "ZPlusHightTechSecurity", null, ex.Message.ToString());
                MessageBox.Show("Something want wrong!");
                return;
            }

        }
        private void btnCance_Click(object sender, EventArgs e)
        {
            ClearInputsProduct();
            ClearInputsReplaceMent();
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            pageNumber = 1;
            LoadGrid();
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (pageNumber > 1)
            {
                pageNumber--;
                LoadGrid();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (pageNumber < totalPages)
            {
                pageNumber++;
                LoadGrid();
            }
        }

        private void btnLast_Click(object sender, EventArgs e)
        {
            pageNumber = totalPages;
            LoadGrid();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            pageNumber = 1;
            totalRecords = 0;
            totalPages = 0;
            LoadGrid();
        }

        public string GeneratePdf(string filePath, DataTable dtReplacement, DataTable dtProduct)
        {
            using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            {
                Document doc = new Document(PageSize.A4, 25, 25, 30, 40);

                try
                {
                    PdfWriter writer = PdfWriter.GetInstance(doc, fs);
                    doc.Open();

                    // ---------- FONTS ----------
                    var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
                    var headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12);
                    var boldFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);
                    var normalFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);

                    // Gujarati Font
                    //string gujFontPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                    //                                  "Fonts", "NotoSansGujarati-Regular.ttf");

                    //BaseFont bfGujarati = BaseFont.CreateFont(gujFontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                    //iTextSharp.text.Font gujFont = new iTextSharp.text.Font(bfGujarati, 10);
                    //iTextSharp.text.Font gujBold = new iTextSharp.text.Font(bfGujarati, 12, iTextSharp.text.Font.BOLD);

                    string gujFontPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Fonts", "Shruti.ttf");




                    BaseFont bfGujarati = BaseFont.CreateFont(
                         gujFontPath,
                         BaseFont.IDENTITY_H,   // ✅ MUST be IDENTITY_H
                         BaseFont.EMBEDDED
                     );

                    iTextSharp.text.Font gujFont = new iTextSharp.text.Font(bfGujarati, 10);
                    iTextSharp.text.Font gujBold = new iTextSharp.text.Font(bfGujarati, 12, iTextSharp.text.Font.BOLD);


                    // ================================
                    // COMPANY HEADER
                    // ================================
                    //Paragraph head = new Paragraph("Z PLUS HIGH TECH SECURITY\n", titleFont);
                    //head.Alignment = Element.ALIGN_CENTER;
                    //doc.Add(head);

                    //Paragraph comp = new Paragraph(
                    //    "FIRST FLOOR, HIRAK BAUGH SHOPPING CENTER\n" +
                    //    "STATION ROAD, NEAR JUBELI DHARMSHALA - AMRELI\n" +
                    //    "Mobile: +91 99041 03939 | +91 99255 40007\n" +
                    //    "Email: zplushightechsec@gmail.com\n\n",
                    //    normalFont);
                    //comp.Alignment = Element.ALIGN_CENTER;
                    //doc.Add(comp);

                    // ================================
                    // FULL WIDTH LOGO TABLE HEADER
                    // ================================

                    string logoPath = System.IO.Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory,
                        "Images",
                        "Z_Plus_Logo.png"
                    );

                    iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(logoPath);

                    // Calculate usable page width
                    float pageWidth = doc.PageSize.Width
                                      - doc.LeftMargin
                                      - doc.RightMargin;

                    // Scale logo to full width (auto height)
                    logo.ScaleToFit(pageWidth, 180f); // adjust height if needed

                    // Create table with single column
                    PdfPTable logoTable = new PdfPTable(1);
                    logoTable.WidthPercentage = 100;

                    // Create cell
                    PdfPCell logoCell = new PdfPCell(logo, true);
                    logoCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    logoCell.HorizontalAlignment = Element.ALIGN_CENTER;
                    logoCell.PaddingTop = 10f;
                    logoCell.PaddingBottom = 10f;

                    // Add cell to table
                    logoTable.AddCell(logoCell);

                    // Add table to document
                    doc.Add(logoTable);


                    //Paragraph sub = new Paragraph("CAMERA QUOTATION\n\n", headerFont);
                    //sub.Alignment = Element.ALIGN_CENTER;
                    //doc.Add(sub);


                    // ================================
                    // CUSTOMER DETAILS
                    // ================================
                    DataRow q = dtReplacement.Rows[0];

                    PdfPTable info = new PdfPTable(1);
                    info.WidthPercentage = 100;

                    // fonts
                    iTextSharp.text.Font bold = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);
                    iTextSharp.text.Font normal = FontFactory.GetFont(FontFactory.HELVETICA, 10);

                    // build paragraph with mixed bold + normal text
                    Paragraph p = new Paragraph();
                    p.Add(new Chunk("Name : ", bold));
                    p.Add(new Chunk(q["varPartyName"].ToString(), normal));
                    p.Add(Chunk.NEWLINE);
                    p.Add(Chunk.NEWLINE);

                    p.Add(new Chunk("Mobile : ", bold));
                    p.Add(new Chunk(q["varMobileNo"].ToString(), normal));
                    p.Add(Chunk.NEWLINE);
                    p.Add(Chunk.NEWLINE);

                    p.Add(new Chunk("City : ", bold));
                    p.Add(new Chunk(q["varCity"].ToString(), normal));
                    p.Add(Chunk.NEWLINE);
                    p.Add(Chunk.NEWLINE);

                    p.Add(new Chunk("Address : ", bold));
                    p.Add(new Chunk(q["varAddress"].ToString(), normal));
                    p.Add(Chunk.NEWLINE);
                    p.Add(Chunk.NEWLINE);

                    p.Add(new Chunk("Date : ", bold));
                    p.Add(new Chunk(Convert.ToDateTime(q["dtDate"])
                                    .ToString("dd-MM-yyyy"), normal));
                    p.Add(Chunk.NEWLINE);

                    // cell
                    PdfPCell partyCell = new PdfPCell(p);
                    partyCell.Padding = 8;
                    partyCell.Border = iTextSharp.text.Rectangle.BOX;
                    partyCell.BorderWidth = 1f;

                    info.AddCell(partyCell);

                    // Add to document
                    doc.Add(info);
                    //doc.Add(new Paragraph("\n"));

                    PdfPTable Title = new PdfPTable(1);
                    Title.WidthPercentage = 100;

                    iTextSharp.text.Font titleFonts = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14, BaseColor.BLUE);

                    PdfPCell TitleCell = new PdfPCell(new Phrase("Return & Replacement", titleFonts));
                    TitleCell.Padding = 10;
                    TitleCell.Border = iTextSharp.text.Rectangle.BOX;
                    TitleCell.BorderWidth = 1f;

                    // Center text
                    TitleCell.HorizontalAlignment = Element.ALIGN_CENTER;
                    TitleCell.VerticalAlignment = Element.ALIGN_MIDDLE;

                    // Optional: Blue background (if you want)
                    /* TitleCell.BackgroundColor = new BaseColor(220, 235, 255);*/   // light blue

                    Title.AddCell(TitleCell);
                    doc.Add(Title);

                    int sr = 1;
                    foreach (DataRow r in dtProduct.Rows)
                    {
                        // ==================================================
                        // PRODUCT TABLE
                        // ==================================================
                        if (!string.IsNullOrEmpty(r["varReplaceSerialNo"]?.ToString()))
                        {
                            PdfPTable table = new PdfPTable(7);
                            table.WidthPercentage = 100;
                            table.SetWidths(new float[] { 8, 15, 10, 10, 10, 20, 20 });

                            AddHeader(table, "SR");
                            AddHeader(table, "PRODUCT");
                            AddHeader(table, "Model Name");
                            AddHeader(table, "Serial No.(old)");
                            AddHeader(table, "Serial No.");
                            AddHeader(table, "Fault");
                            AddHeader(table, "Remark");

                            AddCell(table, sr++.ToString());
                            AddCell(table, r["varProductName"].ToString());
                            AddCell(table, r["varModelNo"].ToString());
                            AddCell(table, r["varSerialNo"].ToString());
                            AddCell(table, r["varReplaceSerialNo"].ToString());
                            AddCell(table, r["varFault"].ToString());
                            AddCell(table, r["varProductStatus"].ToString().Trim() == "0" ? "" : r["varProductStatus"].ToString());

                            doc.Add(table);
                        }
                        else
                        {
                            PdfPTable table = new PdfPTable(6);
                            table.WidthPercentage = 100;
                            table.SetWidths(new float[] { 8, 15, 10, 12, 20, 20 });

                            AddHeader(table, "SR");
                            AddHeader(table, "PRODUCT");
                            AddHeader(table, "Model Name");
                            AddHeader(table, "Serial No.");
                            AddHeader(table, "Fault");
                            AddHeader(table, "Remark");

                            AddCell(table, sr++.ToString());
                            AddCell(table, r["varProductName"].ToString());
                            AddCell(table, r["varModelNo"].ToString());
                            AddCell(table, r["varSerialNo"].ToString());
                            AddCell(table, r["varFault"].ToString());
                            AddCell(table, r["varProductStatus"].ToString().Trim() == "0" ? "" : r["varProductStatus"].ToString());

                            doc.Add(table);
                        }

                        // ==================================================
                        // DISPATCH DETAILS (ADDRESS + DATES)
                        // ==================================================
                        PdfPTable dispatchTable = new PdfPTable(2);
                        dispatchTable.WidthPercentage = 100;
                        dispatchTable.SetWidths(new float[] { 70f, 30f });

                        // ---------- LEFT SIDE ----------
                        Paragraph left = new Paragraph();
                        left.Add(new Chunk("Dispatch Address : ", bold));
                        left.Add(new Chunk(r["varDispatchAdd"].ToString(), normal));
                        left.Add(Chunk.NEWLINE);
                        left.Add(Chunk.NEWLINE);

                        left.Add(new Chunk("Dispatch No. : ", bold));
                        left.Add(new Chunk(r["varDispatchNo"].ToString(), normal));

                        PdfPCell leftCell = new PdfPCell(left);
                        leftCell.Border = Rectangle.NO_BORDER;
                        leftCell.Padding = 5;

                        // ---------- RIGHT SIDE ----------
                        Paragraph right = new Paragraph();
                        right.Alignment = Element.ALIGN_RIGHT;

                        bool hasDate = false;

                        string dispatchDate = GetDate(r, "dtDispatchDate");
                        if (!string.IsNullOrEmpty(dispatchDate))
                        {
                            right.Add(new Chunk("Dispatch Date : ", bold));
                            right.Add(new Chunk(dispatchDate, normal));
                            right.Add(Chunk.NEWLINE);
                            right.Add(Chunk.NEWLINE);
                            hasDate = true;
                        }

                        string receivedDate = GetDate(r, "dtReceivedDate");
                        if (!string.IsNullOrEmpty(receivedDate))
                        {
                            right.Add(new Chunk("Received Date : ", bold));
                            right.Add(new Chunk(receivedDate, normal));
                            hasDate = true;
                        }

                        if (!hasDate)
                        {
                            right.Add(new Chunk(" ", normal)); // keeps layout
                        }

                        PdfPCell rightCell = new PdfPCell(right);
                        rightCell.Border = Rectangle.NO_BORDER;
                        rightCell.Padding = 5;

                        // ---------- INNER TABLE ----------
                        PdfPTable inner = new PdfPTable(2);
                        inner.WidthPercentage = 100;
                        inner.SetWidths(new float[] { 70f, 30f });
                        inner.AddCell(leftCell);
                        inner.AddCell(rightCell);

                        PdfPCell mainCell = new PdfPCell(inner);
                        mainCell.Border = Rectangle.BOX;
                        mainCell.BorderWidth = 1f;
                        mainCell.Padding = 5;

                        PdfPTable outer = new PdfPTable(1);
                        outer.WidthPercentage = 100;
                        outer.AddCell(mainCell);

                        doc.Add(outer);
                        doc.Add(new Paragraph("\n"));
                    }

                    // ================================
                    // GUJARATI TERMS
                    // ================================
                    //Paragraph t = new Paragraph("શરતો:\n\n", gujBold);
                    //doc.Add(t);

                    //PdfPTable termsTbl = new PdfPTable(1);
                    //termsTbl.WidthPercentage = 100;

                    //void AddTerm(string txt)
                    //{
                    //    Paragraph pss = new Paragraph();
                    //    pss.Leading = 16f;

                    //    pss.Add(new Chunk("•  ", gujFont));
                    //    pss.Add(new Chunk(txt, gujFont));

                    //    PdfPCell c = new PdfPCell(pss)
                    //    {
                    //        Border = iTextSharp.text.Rectangle.BOX,
                    //        PaddingTop = 6f,
                    //        PaddingBottom = 6f,
                    //        PaddingLeft = 8f,
                    //        PaddingRight = 6f
                    //    };

                    //    termsTbl.AddCell(c);
                    //}
                    //AddTerm("વોરંટી બહારની પ્રોડક્ટ માટે કારીગરનો સર્વિ\u200Dસ ચા\u0ACD\u200Dજ તથા વસ્તુના રિપેરિંગનો ચા\u0ACD\u200Dજ અલગથી લેવામાં આવશે.");
                    //AddTerm("વધારાના પાર્ટ્સ અથવા કામ માટે અલગથી ચા\u0ACD\u200Dજ લાગુ પડશે.");
                    //AddTerm("ઇલેક્ટ્રિક શૉક, શોર્ટ સર્કિટ, પાણી અથવા ભૌતિક નુકસાન માટે કોઈ વોરંટી નહીં.");
                    //AddTerm("રિપેર બાદ રિફંડ અથવા રિટર્ન માન્ય નહીં.");
                    //AddTerm("વધારાના પાર્ટ્સ અથવા કામ માટે અલગથી ચાર્જ લાગુ પડશે.");
                    //AddTerm("રિપેરિંગમાં લાગતો સમય ખામીની સ્થિતિ અને પાર્ટ્સની ઉપલબ્ધતા પર આધારિત રહેશે.");
                    //AddTerm("જૂની / ડિસ્કન્ટિન્યુડ પ્રોડક્ટ્સ માટે રિપેર શક્ય ન પણ હોઈ શકે.");
                    //AddTerm("રિપેરિંગ બાદ પ્રોડક્ટની લાઈફ અથવા પરફોર્મન્સની ગેરંટી આપવામાં આવતી નથી.");
                    //AddTerm("રિપેરિંગ દરમ્યાન ડેટા (રેકોર્ડિંગ) ડિલીટ થાય તો તેની જવાબદારી અમારી રહેશે નહીં.");
                    //AddTerm("વોરંટી હેઠળ મોકલેલ પ્રોડક્ટ માટે અધિકતમ 15 દિવસ સુધી રાહ જોવી પડશે.તેની સામે કોઈપણ પ્રકારનો સ્ટેન્ડબાય પ્રોડક્ટ આપવામાં આવશે નહીં");
                    //doc.Add(termsTbl);

                    string imgPath = Path.Combine(
    AppDomain.CurrentDomain.BaseDirectory,
    "Images",
    "GujaratiTerms.png"
);

                    Image termsImg = Image.GetInstance(imgPath);

                    // Scale to page width
                    float usableWidth = doc.PageSize.Width - doc.LeftMargin - doc.RightMargin;
                    termsImg.ScaleToFit(usableWidth, 1000f);

                    // Alignment
                    termsImg.Alignment = Element.ALIGN_LEFT;

                    // Optional spacing
                    termsImg.SpacingBefore = 10f;
                    termsImg.SpacingAfter = 10f;

                    doc.Add(termsImg);


                    doc.Close();
                    return "PDF Generated Successfully";
                }
                catch (Exception ex)
                {
                    doc.Close();
                    Common_Functions.LogException(this.GetType().Name.ToString(), System.Reflection.MethodBase.GetCurrentMethod().Name.ToString(), string.Empty, 1, "ZPlusHightTechSecurity", null, ex.Message.ToString());
                    return "Something want wrong!";
                }
            }
        }

        string GetDate(DataRow r, string columnName)
        {
            return r.Table.Columns.Contains(columnName) && r[columnName] != DBNull.Value
                ? Convert.ToDateTime(r[columnName]).ToString("dd/MM/yyyy")
                : "";
        }

        private PdfPCell GetNoBorderCell(string text, iTextSharp.text.Font f)
        {
            return new PdfPCell(new Phrase(text, f))
            {
                //Border = iTextSharp.text.Rectangle.NO_BORDER,
                Padding = 4
            };
        }

        private void AddHeader(PdfPTable table, string text)
        {
            table.AddCell(new PdfPCell(new Phrase(text, FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10)))
            {
                HorizontalAlignment = Element.ALIGN_CENTER,
                Padding = 6,
                BackgroundColor = new BaseColor(255, 236, 179),
                Border = iTextSharp.text.Rectangle.BOX,
                BorderWidth = 1f
            });
        }

        private void AddCell(PdfPTable table, string text)
        {
            table.AddCell(new PdfPCell(new Phrase(text, FontFactory.GetFont(FontFactory.HELVETICA, 10)))
            {
                HorizontalAlignment = Element.ALIGN_CENTER,
                Padding = 6,
                Border = iTextSharp.text.Rectangle.BOX,
                BorderWidth = 1f
            });
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            bDashbord = false;
            pageNumber = 1;
            totalRecords = 0;
            totalPages = 0;
            LoadGrid();
        }
    }
}
