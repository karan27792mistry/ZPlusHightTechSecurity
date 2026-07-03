
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using PrintingApp.Common;
using ZPlusHightTechSecurity.Common;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.parser;
using static iTextSharp.awt.geom.Point2D;
using System.Web.UI.WebControls;
using Image = iTextSharp.text.Image;
using Org.BouncyCastle.Asn1.Cmp;

namespace ZPlusHightTechSecurity
{
    public partial class frmQuoteProductPopup : Form
    {
        int pageNumber = 1;
        int pageSize = 10;
        int totalRecords = 0;
        int totalPages = 0;
        int Quote_ProductID = 0;
        int Tmp_QuoteProductID = 0;
        int QuoteID = 0;
        private DataTable dtProduct;
        private int _lastEditRowIndex = -1;
        private int _lastEditRowIndexQP = -1;
        public frmQuoteProductPopup()
        {
            InitializeComponent();
            try
            {

            this.FormBorderStyle = FormBorderStyle.None;
            this.ControlBox = false;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            //this.Dock = DockStyle.Fill;
            LoadComboboxProduct();
            cmbSelectProduct.BackColor = Color.FromArgb(230, 240, 255);   // background
            cmbSelectProduct.ForeColor = Color.Black;                    // text color
            this.Load += frmQuoteProductPopup_Load;
            dgvProduct.CellClick += dgvProduct_CellClick;
            dgvQuote.CellClick += dgvQuote_CellClick;
            txtQty.TextChanged += txtQty_TextChanged;
            txtPrice.TextChanged += txtQty_TextChanged;
            txtGST.TextChanged += txtQty_TextChanged;
            txtGST.Text = "18.00";        
            cmbProductUnit.DataSource = GetUnitTable();
            cmbProductUnit.DisplayMember = "Name";
            cmbProductUnit.ValueMember = "value";

            }
            catch (Exception ex)
            {
                MessageBox.Show("Something want wrong!");
                throw;
            }
        }


        private DataTable GetUnitTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("value", typeof(string));
            dt.Columns.Add("Name", typeof(string));
            dt.Rows.Add("0", "-- Select Unit --");
            dt.Rows.Add("MTR", "MTR");
            dt.Rows.Add("NOS", "NOS");
            return dt;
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
        private void frmQuoteProductPopup_Load(object sender, EventArgs e)
        {
            lblGrandTotal.Text = "0.00";
            lblFinalTotal.Text = "0.00";
            dtProduct = new DataTable();
            dtProduct.Columns.Add("QuoteId", typeof(int));
            dtProduct.Columns.Add("intQuoteProduct", typeof(int));
            dtProduct.Columns.Add("Quote_ProductID", typeof(int));
            dtProduct.Columns.Add("ProductID", typeof(int));
            dtProduct.Columns.Add("ProductName", typeof(string));
            dtProduct.Columns.Add("SerialNo", typeof(string));
            dtProduct.Columns.Add("ModelNo", typeof(string));
            dtProduct.Columns.Add("Price", typeof(decimal));
            dtProduct.Columns.Add("Qty", typeof(int));
            dtProduct.Columns.Add("varProductUnit", typeof(string));
            dtProduct.Columns.Add("Total", typeof(decimal));
            dtProduct.Columns.Add("GST", typeof(decimal));
            dtProduct.Columns.Add("GSTTotal", typeof(decimal));
            dgvProduct.DataSource = dtProduct;
            dgvProduct.Columns["ProductID"].Visible = false; // optional
            dgvProduct.Columns["Quote_ProductID"].Visible = false;
            dgvProduct.Columns["QuoteId"].Visible = false;
            dgvProduct.Columns["varProductUnit"].Visible = false;
            dgvProduct.Columns["intQuoteProduct"].Visible = false;
            //dgvProduct.Columns["intQuoteProduct"].Visible = false;
            AddButtonsToGrid();
            dgvProduct.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProduct.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvProduct.DefaultCellStyle.SelectionBackColor = Color.White;
            dgvProduct.DefaultCellStyle.SelectionForeColor = Color.Black;

            LoadGrid();
            FormatGrid();
            dgvQuote.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvQuote.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvQuote.DefaultCellStyle.SelectionBackColor = Color.White;
            dgvQuote.DefaultCellStyle.SelectionForeColor = Color.Black;
            ClearInputsQuote();
            ClearInputsProduct();
        }

        #region Quote
        private void FormatGrid()
        {
            dgvQuote.Columns["intQuoteId"].Visible = false;
            dgvQuote.Columns["RowNum"].Visible = false;
            dgvQuote.Columns["TotalRecords"].Visible = false;
            dgvQuote.Columns["varPartyName"].HeaderText = "Party Name";
            dgvQuote.Columns["varMobileNo"].HeaderText = "Mobile No";
            dgvQuote.Columns["varCity"].HeaderText = "City";
            dgvQuote.Columns["decFinalTotal"].HeaderText = "Total";
        }

        private void LoadGrid()
        {
            SqlHelper sqlHelper = new SqlHelper();
            DataTable dt = sqlHelper.Get_QuoteList(pageNumber, pageSize, txtSearch.Text);
            dgvQuote.DataSource = dt;
            if (dt.Rows.Count > 0)
                totalRecords = Convert.ToInt32(dt.Rows[0]["TotalRecords"]);
            else
                totalRecords = 0;
            totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            lblPagingInfo.Text = $"Page {pageNumber} of {totalPages}   Total Records: {totalRecords}";
            dgvQuote.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvQuote.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            AddButtonsToQuoteGrid();
        }

        private void AddButtonsToQuoteGrid()
        {
            if (!dgvQuote.Columns.Contains("EditIcon"))
            {
                DataGridViewImageColumn editCol = new DataGridViewImageColumn();
                editCol.Name = "EditIcon";
                editCol.HeaderText = "";
                editCol.Image = Properties.Resources.edit_icon;
                editCol.Width = 40;
                editCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                dgvQuote.Columns.Add(editCol);
            }

            // DELETE ICON COLUMN
            if (!dgvQuote.Columns.Contains("DeleteIcon"))
            {
                DataGridViewImageColumn deleteCol = new DataGridViewImageColumn();
                deleteCol.Name = "DeleteIcon";
                deleteCol.HeaderText = "";
                deleteCol.Image = Properties.Resources.delete_icon;
                deleteCol.Width = 40;
                deleteCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                dgvQuote.Columns.Add(deleteCol);
            }

            // DELETE ICON COLUMN
            if (!dgvQuote.Columns.Contains("DownloadIcon"))
            {
                DataGridViewImageColumn downloadCol = new DataGridViewImageColumn();
                downloadCol.Name = "DownloadIcon";
                downloadCol.HeaderText = "";
                downloadCol.Image = Properties.Resources.download_icon;
                downloadCol.Width = 40;
                downloadCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                dgvQuote.Columns.Add(downloadCol);
            }

            dgvQuote.RowTemplate.Height = 20;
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
     
        private void dgvQuote_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ignore header row click
            if (e.RowIndex < 0)
                return;


            // Reset all rows
            foreach (DataGridViewRow row in dgvQuote.Rows)
                row.DefaultCellStyle.BackColor = Color.White;           

            try
            {
                var intQuoteId = Convert.ToInt32(dgvQuote.Rows[e.RowIndex].Cells["intQuoteId"].Value);
                SqlHelper sqlHelper = new SqlHelper();
                // Check if clicked column is the Edit button
                if (dgvQuote.Columns[e.ColumnIndex].Name == "EditIcon")
                {
                    dgvQuote.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightSkyBlue;
                    dgvQuote.ClearSelection();
                    _lastEditRowIndexQP = e.RowIndex;

                    ClearInputsQuote();
                    ClearInputsProduct();

                    DataSet dsResult = new DataSet();
                    dsResult = sqlHelper.Get_QuoteDetail(intQuoteId);
                    QuoteID = intQuoteId;
                    txtPartyName.Text = dsResult.Tables[0].Rows[0]["varPartyName"].ToString().Trim();
                    txtMobileNo.Text = dsResult.Tables[0].Rows[0]["varMobileNo"].ToString().Trim();
                    txtCity.Text = dsResult.Tables[0].Rows[0]["varCity"].ToString().Trim();
                    txtAddress.Text = dsResult.Tables[0].Rows[0]["varAddress"] == null ? "" : dsResult.Tables[0].Rows[0]["varAddress"].ToString().Trim();
                    dtQuoteDate.Value = dsResult.Tables[0].Rows[0]["dtQuoteDate"] == null ? DateTime.Now : Convert.ToDateTime(dsResult.Tables[0].Rows[0]["dtQuoteDate"]);
                    Tmp_QuoteProductID = 0;
                    for (int i = 0; i < dsResult.Tables[1].Rows.Count; i++)
                    {
                        DataRow row = dtProduct.NewRow();
                        Tmp_QuoteProductID++;
                        row["ProductID"] = dsResult.Tables[1].Rows[i]["intProductID"] == null ? 0 : Convert.ToInt32(dsResult.Tables[1].Rows[i]["intProductID"]);
                        row["ProductName"] = dsResult.Tables[1].Rows[i]["varProductName"] == null ? "" : dsResult.Tables[1].Rows[i]["varProductName"].ToString().Trim();
                        row["ModelNo"] = dsResult.Tables[1].Rows[i]["varModelNo"] == null ? "" : dsResult.Tables[1].Rows[i]["varModelNo"].ToString().Trim();
                        row["SerialNo"] = dsResult.Tables[1].Rows[i]["varSerialNo"] == null ? "" : dsResult.Tables[1].Rows[i]["varSerialNo"].ToString().Trim();
                        row["Price"] = dsResult.Tables[1].Rows[i]["decPrice"] == null ? 0 : Convert.ToDecimal(dsResult.Tables[1].Rows[i]["decPrice"].ToString().Trim());
                        row["Qty"] = dsResult.Tables[1].Rows[i]["intQty"] == null ? 0 : Convert.ToInt32(dsResult.Tables[1].Rows[i]["intQty"].ToString());
                        row["varProductUnit"] = dsResult.Tables[1].Rows[i]["varProductUnit"] == null ? "" : dsResult.Tables[1].Rows[i]["varProductUnit"].ToString().Trim();
                        row["Total"] = dsResult.Tables[1].Rows[i]["decTotal"] == null ? 0 : Convert.ToDecimal(dsResult.Tables[1].Rows[i]["decTotal"].ToString());
                        row["GST"] = dsResult.Tables[1].Rows[i]["decGst"] == null ? 0 : Convert.ToDecimal(dsResult.Tables[1].Rows[i]["decGst"].ToString());
                        row["GSTTotal"] = dsResult.Tables[1].Rows[i]["decGstTotal"] == null ? 0 : Convert.ToDecimal(dsResult.Tables[1].Rows[i]["decGstTotal"].ToString());
                        row["Quote_ProductID"] = Tmp_QuoteProductID;
                        row["intQuoteProduct"] = dsResult.Tables[1].Rows[i]["intQuoteProduct"] == null ? 0 : Convert.ToInt32(dsResult.Tables[1].Rows[i]["intQuoteProduct"]);
                        dtProduct.Rows.Add(row);
                    }

                    lblGrandTotal.Text = dsResult.Tables[0].Rows[0]["decTotal"] == null ? "0.00" : dsResult.Tables[0].Rows[0]["decTotal"].ToString().Trim();
                    lblFinalTotal.Text = dsResult.Tables[0].Rows[0]["decFinalTotal"] == null ? "0.00" : dsResult.Tables[0].Rows[0]["decFinalTotal"].ToString().Trim();
                }
                if (dgvQuote.Columns[e.ColumnIndex].Name == "DeleteIcon")
                {
                    dgvQuote.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightSkyBlue;

                    dgvQuote.ClearSelection();
                    _lastEditRowIndexQP = e.RowIndex;

                    DialogResult result = MessageBox.Show(
            "Are you sure you want to delete this record?",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);
                    if (result == DialogResult.Yes)
                    {
                        dgvQuote.Rows.Remove(dgvQuote.CurrentRow);
                        DataTable dtResult = new DataTable();
                        dtResult = sqlHelper.Delete_QuoteById(intQuoteId);
                        ClearInputsProduct();
                        ClearInputsQuote();
                        CalculateGrandTotal();
                        LoadGrid();
                    }
                }

                if (dgvQuote.Columns[e.ColumnIndex].Name == "DownloadIcon")
                {
                    dgvQuote.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightSkyBlue;

                    dgvQuote.ClearSelection();
                    _lastEditRowIndexQP = e.RowIndex;

                    DataSet dsResult = new DataSet();
                    dsResult = sqlHelper.Get_QuoteDetail(intQuoteId);
                    string folder = System.IO.Path.Combine(Application.StartupPath, "Upload");
                    // Create Upload folder if not exists
                    if (!Directory.Exists(folder))
                    {
                        Directory.CreateDirectory(folder);
                    }

                    string date = DateTime.Now.ToString("dd_MM_yyyy");   // NOTE: MM (month)
                    var fileName = dsResult.Tables[0].Rows[0]["varPartyName"].ToString().Trim() + "_Quote_" + date + ".pdf";
                    string filePath = System.IO.Path.Combine(folder, fileName);

                    SaveFileDialog dlg = new SaveFileDialog();
                    dlg.Filter = "PDF Files (*.pdf)|*.pdf";
                    dlg.FileName = fileName;

                    if (dlg.ShowDialog() == DialogResult.OK)
                    {
                        filePath = dlg.FileName;
                        string msg =  GenerateQuotePdf(filePath, dsResult.Tables[0], dsResult.Tables[1]);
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
        private void btnSaveQuote_Click(object sender, EventArgs e)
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

                btnSaveQuote.Enabled = false;

                SqlHelper sqlHelper = new SqlHelper();
                DataTable dt = sqlHelper.SaveQuoteMaster(
                   QuoteID,                 // 0 for new quote
                   txtPartyName.Text.Trim(),
                   txtMobileNo.Text.Trim(),
                   txtCity.Text.Trim(),
                   txtAddress.Text.Trim(),
                   dtQuoteDate.Value,
                   Convert.ToDecimal(lblGrandTotal.Text),
                   Convert.ToDecimal(txtGST.Text == "" ? "0" : txtGST.Text),
                   Convert.ToDecimal(lblFinalTotal.Text)
                    );
                if (dt != null && dt.Rows.Count > 0)
                {
                    int newQuoteId = Convert.ToInt32(dt.Rows[0]["QuoteId"]);
                    dt = sqlHelper.DeleteQuoteProduct(0, newQuoteId);
                    foreach (DataRow row in dtProduct.Rows)
                    {
                        row["QuoteId"] = newQuoteId;
                    }
                    dt = sqlHelper.SaveQuoteProduct(dtProduct);
                    ClearInputsProduct();
                    ClearInputsQuote();
                    LoadGrid();
                    btnSaveQuote.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                btnSaveQuote.Enabled = true;
                Common_Functions.LogException(this.GetType().Name.ToString(), System.Reflection.MethodBase.GetCurrentMethod().Name.ToString(), string.Empty, 1, "ZPlusHightTechSecurity", null, ex.Message.ToString());
                MessageBox.Show("Something want wrong!");
                return;
            }
        }

        private void ClearInputsQuote()
        {
            txtPartyName.Clear();
            txtCity.Clear();
            txtAddress.Clear();
            txtMobileNo.Clear();
            dtQuoteDate.Value = DateTime.Today;
            txtGST.Text = "";
            lblGrandTotal.Text = "0.00";
            lblFinalTotal.Text = "0.00";
            dtProduct.Clear();
            Quote_ProductID = 0;
            Tmp_QuoteProductID = 0;
            QuoteID = 0;
        }
        private void btnCancelQuote_Click(object sender, EventArgs e)
        {
            ClearInputsQuote();
            ClearInputsProduct();
        }

        #endregion

        #region Product
        private void btnReset_Click(object sender, EventArgs e)
        {
            ClearInputsProduct();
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
                            txtPrice.Text = dt.Rows[0]["decPrice"].ToString();
                        }
                    }
                    catch (Exception ex)
                    {
                        Common_Functions.LogException(this.GetType().Name.ToString(), System.Reflection.MethodBase.GetCurrentMethod().Name.ToString(), string.Empty, 1, "PrintingApp", null, ex.Message.ToString());
                    }
                }
            }
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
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

            if (!int.TryParse(txtQty.Text, out int qty))
            {
                MessageBox.Show("Please enter valid quantity.!");
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("Please enter valid price.!");
                return;
            }

            if (!decimal.TryParse(txtGST.Text, out decimal decGST))
            {
                MessageBox.Show("Please enter valid price.!");
                return;
            }

            decimal total = price * qty;
            decimal toatlGST = 0;
            if (decGST > 0)
            {
                decimal gstAmount = Math.Round(total * decGST / 100, 2);
                toatlGST = total + gstAmount;

            }
            else
            {
                toatlGST = total;
            }


            DataRow row = dtProduct.NewRow();
            if (Quote_ProductID == 0)
            {
                Tmp_QuoteProductID++;
                row["ProductID"] = Convert.ToInt32(cmbSelectProduct.SelectedValue);
                row["ProductName"] = txtProductName.Text.Trim();
                row["SerialNo"] = txtSerialNo.Text.Trim();
                row["ModelNo"] = txtModelNo.Text.Trim();
                row["Price"] = price;
                row["Qty"] = qty;
                row["varProductUnit"] = cmbProductUnit.SelectedValue == null ? "" : cmbProductUnit.SelectedValue;
                row["Total"] = total;
                row["GST"] = decGST;
                row["GSTTotal"] = toatlGST;
                row["Quote_ProductID"] = Tmp_QuoteProductID;
                row["intQuoteProduct"] = 0;
                dtProduct.Rows.Add(row);
            }
            else
            {
                DataRow rows = dtProduct.AsEnumerable()
                            .FirstOrDefault(r => r.Field<int>("Quote_ProductID") == Quote_ProductID);

                if (rows != null)
                {
                    rows["ProductName"] = txtProductName.Text;
                    rows["ModelNo"] = txtModelNo.Text;
                    rows["SerialNo"] = txtSerialNo.Text.Trim();
                    rows["Price"] = price;
                    rows["Qty"] = qty;
                    rows["varProductUnit"] = cmbProductUnit.SelectedValue == null ? "" : cmbProductUnit.SelectedValue;
                    rows["Total"] = total;
                    rows["GST"] = decGST;
                    rows["GSTTotal"] = toatlGST;
                }
            }
            ClearInputsProduct();
            CalculateGrandTotal();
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
        private void dgvProduct_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ignore header row click
            if (e.RowIndex < 0)
                return;

            // Reset all rows
            foreach (DataGridViewRow row in dgvProduct.Rows)
                row.DefaultCellStyle.BackColor = Color.White;
            // Check if clicked column is the Edit button
            int intQuoteProduct = Convert.ToInt32(dgvProduct.Rows[e.RowIndex].Cells["intQuoteProduct"].Value);
            Quote_ProductID = Convert.ToInt32(dgvProduct.Rows[e.RowIndex].Cells["Quote_ProductID"].Value);
            if (dgvProduct.Columns[e.ColumnIndex].Name == "EditIcon")
            {

                dgvProduct.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightSkyBlue;
                dgvProduct.ClearSelection();
                _lastEditRowIndex = e.RowIndex;

                cmbSelectProduct.SelectedValue = Convert.ToInt32(dgvProduct.Rows[e.RowIndex].Cells["ProductID"].Value);
                txtProductName.Text = dgvProduct.Rows[e.RowIndex].Cells["ProductName"].Value.ToString();
                txtModelNo.Text = dgvProduct.Rows[e.RowIndex].Cells["ModelNo"] == null ? "" : dgvProduct.Rows[e.RowIndex].Cells["ModelNo"].Value.ToString();
                txtSerialNo.Text = dgvProduct.Rows[e.RowIndex].Cells["SerialNo"] == null ? "" : dgvProduct.Rows[e.RowIndex].Cells["SerialNo"].Value.ToString();
                txtQty.Text = dgvProduct.Rows[e.RowIndex].Cells["Qty"] == null ? "" : dgvProduct.Rows[e.RowIndex].Cells["Qty"].Value.ToString();
                cmbProductUnit.SelectedValue = dgvProduct.Rows[e.RowIndex].Cells["varProductUnit"] == null ? "" : dgvProduct.Rows[e.RowIndex].Cells["varProductUnit"].Value.ToString();
               
                txtPrice.Text = dgvProduct.Rows[e.RowIndex].Cells["Price"] == null ? "0" : dgvProduct.Rows[e.RowIndex].Cells["Price"].Value.ToString();
                txtGST.Text = dgvProduct.Rows[e.RowIndex].Cells["GST"] == null ? "0" : dgvProduct.Rows[e.RowIndex].Cells["GST"].Value.ToString();
                lblProductTotal.Text = dgvProduct.Rows[e.RowIndex].Cells["Total"] == null ? "0.00" : dgvProduct.Rows[e.RowIndex].Cells["Total"].Value.ToString();
                lblProductGstTotal.Text = dgvProduct.Rows[e.RowIndex].Cells["GSTTotal"] == null ? "0.00" : dgvProduct.Rows[e.RowIndex].Cells["GSTTotal"].Value.ToString();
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
                    DataRow row = dtProduct.AsEnumerable().FirstOrDefault(r => r.Field<int>("Quote_ProductID") == Quote_ProductID);
                    if (row != null)
                    {
                        dtProduct.Rows.Remove(row);
                    }
                    ClearInputsProduct();
                    CalculateGrandTotal();
                }
            }
        }

        public void CalculateProductTotals()
        {
            lblProductTotal.Text = "0.00";
            lblProductGstTotal.Text = "0.00";
            decimal price = 0;
            int Qty = 0;
            decimal Gst = 0;
            decimal grandTotal = 0;
            if (decimal.TryParse(txtPrice.Text, out price) & int.TryParse(txtQty.Text, out Qty))
            {
                grandTotal = (price * Qty);
                lblProductTotal.Text = (price * Qty).ToString();

                if (decimal.TryParse(txtGST.Text, out Gst))
                {
                    if (Gst > 0)
                    {
                        decimal gstAmount = Math.Round(grandTotal * Gst / 100, 2);
                        decimal toatlGST = grandTotal + gstAmount;
                        lblProductGstTotal.Text = toatlGST.ToString("0.00");
                    }
                    else
                    {
                        lblProductGstTotal.Text = grandTotal.ToString("0.00");
                    }
                }
            }
            else
            {
                lblProductTotal.Text = "0.00";
                lblProductGstTotal.Text = "0.00";
            }
        }
        private void txtQty_TextChanged(object sender, EventArgs e)
        {
            CalculateProductTotals();
        }
        private void txtQty_ValueChanged(object sender, EventArgs e)
        {
            CalculateProductTotals();
        }

        private void txtPrice_ValueChanged(object sender, EventArgs e)
        {
            CalculateProductTotals();
        }

        private void txtGST_ValueChanged(object sender, EventArgs e)
        {
            CalculateProductTotals();
        }

        private void ClearInputsProduct()
        {
            cmbSelectProduct.SelectedValue = 0;
            cmbProductUnit.SelectedValue = 0;
            Quote_ProductID = 0;
            txtProductName.Clear();
            txtModelNo.Clear();
            txtSerialNo.Clear();
            txtPrice.Value = 0;
            txtGST.Text = "18.00";
            txtQty.Value = 0;
            lblProductTotal.Text = "0.00";
            lblProductGstTotal.Text = "0.00";
        }
        private void txtGst_TextChanged(object sender, EventArgs e)
        {
            CalculateGrandTotal();
        }
        private void CalculateGrandTotal()
        {
            lblGrandTotal.Text = "0.00";
            lblFinalTotal.Text = "0.00";
            decimal grandTotal = dtProduct.AsEnumerable()
                .Where(r => r.RowState != DataRowState.Deleted)
                .Sum(r => r.Field<decimal>("Total"));
            decimal GSTTotal = dtProduct.AsEnumerable()
              .Where(r => r.RowState != DataRowState.Deleted)
              .Sum(r => r.Field<decimal>("GSTTotal"));

            lblGrandTotal.Text = grandTotal.ToString("0.00");
            lblFinalTotal.Text = GSTTotal.ToString("0.00");
        }

        #endregion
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

        private void lblPagingInfo_Click(object sender, EventArgs e)
        {

        }

        //public string GenerateQuotePdf(string filePath, DataTable dtQuote, DataTable dtProduct)
        //{
        //    using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
        //    {
        //        Document doc = new Document(PageSize.A4, 30, 30, 40, 50);

        //        try
        //        {
        //            PdfWriter writer = PdfWriter.GetInstance(doc, fs);
        //            writer.PageEvent = new PageNumberHelper();
        //            doc.Open();

        //            var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
        //            var headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11);
        //            var normalFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);

        //            // =======================
        //            // COMPANY HEADER
        //            // =======================
        //            Paragraph head = new Paragraph("Z PLUS HIGH TECH SECURITY\n\n", titleFont);
        //            head.Alignment = Element.ALIGN_CENTER;
        //            doc.Add(head);

        //            Paragraph sub = new Paragraph("CAMERA QUOTATION\n\n", headerFont);
        //            sub.Alignment = Element.ALIGN_CENTER;
        //            doc.Add(sub);

        //            // =======================
        //            // CUSTOMER DETAILS
        //            // =======================
        //            DataRow q = dtQuote.Rows[0];

        //            PdfPTable info = new PdfPTable(2);
        //            info.WidthPercentage = 100;
        //            info.SetWidths(new float[] { 50, 50 });

        //            info.AddCell(GetInfoCell("Name : " + q["varPartyName"]));
        //            info.AddCell(GetInfoCell("Mobile : " + q["varMobileNo"]));
        //            info.AddCell(GetInfoCell("Address : " + q["varAddress"]));
        //            info.AddCell(GetInfoCell("City : " + q["varCity"]));
        //            info.AddCell(GetInfoCell("Date : " + Convert.ToDateTime(q["dtQuoteDate"]).ToString("dd-MM-yyyy")));
        //            info.AddCell(GetInfoCell("Quote No : " + q["intQuoteId"].ToString()));

        //            doc.Add(info);
        //            doc.Add(new Paragraph("\n"));

        //            // =======================
        //            // PRODUCT TABLE
        //            // =======================
        //            PdfPTable table = new PdfPTable(6);
        //            table.WidthPercentage = 100;
        //            table.SetWidths(new float[] { 8, 30, 10, 12, 10, 20 });

        //            AddHeader(table, "SR");
        //            AddHeader(table, "PRODUCT");
        //            AddHeader(table, "QTY");
        //            AddHeader(table, "PRICE");
        //            AddHeader(table, "GST %");
        //            AddHeader(table, "AMOUNT");

        //            int sr = 1;
        //            decimal grand = 0;

        //            foreach (DataRow r in dtProduct.Rows)
        //            {
        //                decimal total = Convert.ToDecimal(r["decGstTotal"]);
        //                grand += total;

        //                AddCell(table, sr++.ToString());
        //                AddCell(table, r["varProductName"].ToString());
        //                AddCell(table, r["intQty"].ToString());
        //                AddCell(table, Convert.ToDecimal(r["decPrice"]).ToString("0.00"));
        //                AddCell(table, Convert.ToDecimal(r["decGst"]).ToString("0.##"));
        //                AddCell(table, total.ToString("0.00"));
        //            }

        //            doc.Add(table);
        //            doc.Add(new Paragraph("\n"));

        //            // =======================
        //            // TOTAL SECTION
        //            // =======================
        //            Paragraph g = new Paragraph("GRAND TOTAL : " + grand.ToString("0.00"), titleFont);
        //            g.Alignment = Element.ALIGN_RIGHT;
        //            doc.Add(g);

        //            doc.Close();
        //            return "PDF created successfully";
        //        }
        //        catch (Exception ex)
        //        {
        //            doc.Close();
        //            return ex.Message;
        //        }
        //    }
        //}

        public string GenerateQuotePdf(string filePath, DataTable dtQuote, DataTable dtProduct)
        {
                Document doc = new Document(PageSize.A4, 25, 25, 30, 40);

                try
                {

                using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                {
                    PdfWriter writer = PdfWriter.GetInstance(doc, fs);
                    doc.Open();

                    // ---------- FONTS ----------
                    var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
                    var headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12);
                    var boldFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);
                    var normalFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);

                    // Gujarati Font
                    string gujFontPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                                                      "Fonts", "NotoSansGujarati-Regular.ttf");

                    BaseFont bfGujarati = BaseFont.CreateFont(gujFontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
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

                    if (!File.Exists(logoPath))
                        throw new Exception("Logo file missing: " + logoPath);                  

                    if (!File.Exists(gujFontPath))
                        throw new Exception("Gujarati font missing: " + gujFontPath);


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
                    DataRow q = dtQuote.Rows[0];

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
                    p.Add(new Chunk(Convert.ToDateTime(q["dtQuoteDate"])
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

                    PdfPCell TitleCell = new PdfPCell(new Phrase("CAMERA QUOTATION", titleFonts));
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

                    // ================================
                    // PRODUCT TABLE
                    // ================================
                    PdfPTable table = new PdfPTable(7);
                    table.WidthPercentage = 100;
                    table.SetWidths(new float[] { 8, 30, 10, 10, 12, 15, 20 });

                    AddHeader(table, "SR");
                    AddHeader(table, "PRODUCT");
                    AddHeader(table, "QTY");
                    AddHeader(table, "Unit");
                    AddHeader(table, "PRICE");
                    AddHeader(table, "GST");
                    AddHeader(table, "AMOUNT");

                    int sr = 1;
                    foreach (DataRow r in dtProduct.Rows)
                    {
                        var varProductName = r["varProductName"].ToString().Trim();
                        if (!string.IsNullOrEmpty(r["varModelNo"]?.ToString()))
                        {
                             varProductName = r["varProductName"].ToString().Trim() + "(" + r["varModelNo"].ToString() + ")";
                        }                       

                        decimal decGstTotal = Convert.ToDecimal(r["decGstTotal"]);
                        decimal decTotal = Convert.ToDecimal(r["decTotal"]);
                        decimal GstCalculation = decGstTotal - decTotal;
                        AddCell(table, sr++.ToString());
                        AddCell(table, varProductName);
                        AddCell(table, r["intQty"].ToString());
                        AddCell(table, r["varProductUnit"].ToString());
                        AddCell(table, Convert.ToDecimal(r["decPrice"]).ToString("0.00"));
                        AddCell(table, GstCalculation.ToString("0.00") + "(" + Convert.ToDecimal(r["decGst"]).ToString("0.##") + " %)");
                        AddCell(table, decGstTotal.ToString("0.00"));
                    }

                    doc.Add(table);
                    //doc.Add(new Paragraph("\n"));



                    //// ================================
                    //// GRAND TOTAL SECTION
                    //// ================================
                    //Paragraph g = new Paragraph("GRAND TOTAL  :  " + grand.ToString("0.00"), titleFont);
                    //g.Alignment = Element.ALIGN_RIGHT;
                    //doc.Add(g);

                    //doc.Add(new Paragraph("\n"));

                    // ================================
                    // GRAND TOTAL BOX
                    // ================================

                    PdfPTable grandTotalTable = new PdfPTable(1);
                    grandTotalTable.WidthPercentage = 100;          // box width
                    grandTotalTable.HorizontalAlignment = Element.ALIGN_RIGHT;
                    //grandTotalTable.SpacingBefore = 15f;

                    iTextSharp.text.Font grandFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12);

                    PdfPCell grandCell = new PdfPCell(
                        new Phrase("GRAND TOTAL  : " + Convert.ToDecimal(q["decFinalTotal"]).ToString("0.00"), grandFont)
                    );

                    grandCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                    grandCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                    grandCell.Padding = 10f;
                    grandCell.Border = iTextSharp.text.Rectangle.BOX;
                    grandCell.BorderWidth = 1.5f;

                    grandTotalTable.AddCell(grandCell);
                    doc.Add(grandTotalTable);

                    // ================================
                    // GUJARATI TERMS
                    // ================================
                    //Paragraph t = new Paragraph("શરતો:\n\n", gujBold);
                    //doc.Add(t);

                    PdfPTable termsTbl = new PdfPTable(1);
                    termsTbl.WidthPercentage = 100;

                    //void AddTerm(string txt)
                    //{
                    //    PdfPCell c = new PdfPCell(new Phrase("• " + txt, gujFont));
                    //    c.Border = iTextSharp.text.Rectangle.BOX;
                    //    c.PaddingBottom = 5;
                    //    termsTbl.AddCell(c);
                    //}

                    string imgPath = System.IO.Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory,
                        "Images",
                        "QuoteTerms.png"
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

                    //Paragraph ps = new Paragraph("\n\n", gujBold);
                    //doc.Add(ps);
                    //Paragraph GSTN = new Paragraph("GSTIN NUMBER :- 24AABFZ6128P1ZO", gujBold);
                    //doc.Add(GSTN);

                    doc.Close();
                    return "PDF Generated Successfully";
                }
                }
                catch (Exception ex)
                {
                    doc.Close();
                    Common_Functions.LogException(this.GetType().Name.ToString(), System.Reflection.MethodBase.GetCurrentMethod().Name.ToString(), string.Empty, 1, "ZPlusHightTechSecurity", null, ex.Message.ToString());
                    return "Something want wrong";                   
                }
                finally
                {
                    if (doc.IsOpen())
                        doc.Close();
                }
            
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

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }
    }
}


