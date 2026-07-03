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
using iTextSharp.text;
using iTextSharp.text.pdf;
using PrintingApp.Common;
using ZPlusHightTechSecurity.Common;

namespace ZPlusHightTechSecurity
{
    public partial class frmClientQuery : Form
    {
        public int QueryID = 0;
        int pageNumber = 1;
        int pageSize = 10;
        int totalRecords = 0;
        int totalPages = 0;
        bool bDashbord = false;
        private int _lastEditRowIndex = -1;
        public frmClientQuery(int ? ID=0)
        {
            InitializeComponent();

            try
            {

           
            cmbStatus.DataSource = GetStatusTable();
            cmbStatus.DisplayMember = "Name";
            cmbStatus.ValueMember = "value";

            cmbSearch.DataSource = GetStatusTable();
            cmbSearch.DisplayMember = "Name";
            cmbSearch.ValueMember = "value";
            
            if (ID !=null)
            {
                if (ID!=0)
                {
                    txtSearch.Text = "0000" + ID.ToString();
                    bDashbord = true;
                }
            }

            LoadGrid();
            dgvQuery.CellClick += dgvQuery_CellClick;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Something want wrong!");
                return;
            }
        }

        private DataTable GetStatusTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("value", typeof(string));
            dt.Columns.Add("Name", typeof(string));

            dt.Rows.Add("0", "-- Select Status --");
            dt.Rows.Add("O", "Open");
            dt.Rows.Add("C", "Close");

            return dt;
        }

        private void LoadGrid()
        {
            SqlHelper sqlHelper = new SqlHelper();
            DataTable dt = sqlHelper.Get_QueryList(pageNumber, pageSize, txtSearch.Text, cmbSearch.SelectedValue.ToString(), bDashbord);

            dgvQuery.DataSource = dt;
            if (dt.Rows.Count > 0)
                totalRecords = Convert.ToInt32(dt.Rows[0]["TotalRecords"]);
            else
                totalRecords = 0;

            totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            lblPagingInfo.Text = $"Page {pageNumber} of {totalPages}   Total Records: {totalRecords}";

            AddButtonsToGrid();
            FormatGrid();
            dgvQuery.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvQuery.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvQuery.DefaultCellStyle.SelectionBackColor = Color.White;
            dgvQuery.DefaultCellStyle.SelectionForeColor = Color.Black;
        }
        private void AddButtonsToGrid()
        {
            if (!dgvQuery.Columns.Contains("EditButton"))
            {
                DataGridViewImageColumn editCol = new DataGridViewImageColumn();
                editCol.Name = "EditButton";
                editCol.HeaderText = "";
                editCol.Image = Properties.Resources.edit_icon;
                editCol.Width = 40;
                editCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                dgvQuery.Columns.Add(editCol);

            }
            // Download ICON COLUMN           
            if (!dgvQuery.Columns.Contains("DownloadIcon"))
            {
                DataGridViewImageColumn downloadCol = new DataGridViewImageColumn();
                downloadCol.Name = "DownloadIcon";
                downloadCol.HeaderText = "";
                downloadCol.Image = Properties.Resources.download_icon;
                downloadCol.Width = 40;
                downloadCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                dgvQuery.Columns.Add(downloadCol);
            }

            dgvQuery.RowTemplate.Height = 20;
        }

        private void dgvQuery_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            FormatGrid();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            pageNumber = 1;
            totalRecords = 0;
            totalPages = 0;
            LoadGrid();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbSearch.SelectedValue = "0";
            bDashbord = false;
            pageNumber = 1;
            totalRecords = 0;
            totalPages = 0;
            LoadGrid();
        }

        private void FormatGrid()
        {
            dgvQuery.Columns["intID"].Visible = false;
            dgvQuery.Columns["RowNum"].Visible = false;
            dgvQuery.Columns["varAddress"].Visible = false;
            dgvQuery.Columns["varProductDetail"].Visible = false;
            dgvQuery.Columns["varFault"].Visible = false;
            dgvQuery.Columns["varRemark"].Visible = false;
            dgvQuery.Columns["chrStatus"].Visible = false;
            dgvQuery.Columns["TotalRecords"].Visible = false;
            dgvQuery.Columns["varPartyName"].HeaderText = "Party Name";
            dgvQuery.Columns["varMobileNo"].HeaderText = "Mobile No.";
            dgvQuery.Columns["varCity"].HeaderText = "City";
            dgvQuery.Columns["varTechnicianName"].HeaderText = "Technician Name";
            dgvQuery.Columns["varTechnicianNumber"].HeaderText = "Technician No.";
            dgvQuery.Columns["varStatus"].HeaderText = "Status";
        }

        private void dgvQuery_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ignore header row click
            if (e.RowIndex < 0)
                return;
            // Reset all rows
            foreach (DataGridViewRow row in dgvQuery.Rows)
                row.DefaultCellStyle.BackColor = Color.White;
            // Check if clicked column is the Edit button
            if (dgvQuery.Columns[e.ColumnIndex].Name == "EditButton")
            {               
                dgvQuery.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightSkyBlue;

                dgvQuery.ClearSelection();
                _lastEditRowIndex = e.RowIndex;
                // Get Product ID from grid
                QueryID = Convert.ToInt32(dgvQuery.Rows[e.RowIndex].Cells["intID"].Value);
                txtPartyName.Text = dgvQuery.Rows[e.RowIndex].Cells["varPartyName"].Value.ToString();
                txtMobileNo.Text = dgvQuery.Rows[e.RowIndex].Cells["varMobileNo"] == null ? "" : dgvQuery.Rows[e.RowIndex].Cells["varMobileNo"].Value.ToString();
                txtCity.Text = dgvQuery.Rows[e.RowIndex].Cells["varCity"] == null ? "" : dgvQuery.Rows[e.RowIndex].Cells["varCity"].Value.ToString();
                txtAddress.Text = dgvQuery.Rows[e.RowIndex].Cells["varAddress"] == null ? "" : dgvQuery.Rows[e.RowIndex].Cells["varAddress"].Value.ToString();
                cmbStatus.SelectedValue = dgvQuery.Rows[e.RowIndex].Cells["chrStatus"] == null ? "0" : dgvQuery.Rows[e.RowIndex].Cells["chrStatus"].Value.ToString();
                txtRemark.Text = dgvQuery.Rows[e.RowIndex].Cells["varRemark"] == null ? "" : dgvQuery.Rows[e.RowIndex].Cells["varRemark"].Value.ToString();
                txtTName.Text = dgvQuery.Rows[e.RowIndex].Cells["varTechnicianName"] == null ? "" : dgvQuery.Rows[e.RowIndex].Cells["varTechnicianName"].Value.ToString();
                txtTMobileNo.Text = dgvQuery.Rows[e.RowIndex].Cells["varTechnicianNumber"] == null ? "" : dgvQuery.Rows[e.RowIndex].Cells["varTechnicianNumber"].Value.ToString();
                txtFault.Text = dgvQuery.Rows[e.RowIndex].Cells["varFault"] == null ? "" : dgvQuery.Rows[e.RowIndex].Cells["varFault"].Value.ToString();
                txtProductDetail.Text = dgvQuery.Rows[e.RowIndex].Cells["varProductDetail"] == null ? "" : dgvQuery.Rows[e.RowIndex].Cells["varProductDetail"].Value.ToString();

            }

            if (dgvQuery.Columns[e.ColumnIndex].Name == "DownloadIcon")
            {
                try
                {
                    dgvQuery.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightSkyBlue;
                    dgvQuery.ClearSelection();
                    _lastEditRowIndex = e.RowIndex;

                    DataSet dsResult = new DataSet();
                    string folder = System.IO.Path.Combine(Application.StartupPath, "Upload");
                    // Create Upload folder if not exists
                    if (!Directory.Exists(folder))
                    {
                        Directory.CreateDirectory(folder);
                    }

                    string date = DateTime.Now.ToString("dd_MM_yyyy");   // NOTE: MM (month)
                    var fileName = dgvQuery.Rows[e.RowIndex].Cells["varPartyName"].Value.ToString().Trim() + "_ServiceCall" + "_" + date + ".pdf";
                    string filePath = System.IO.Path.Combine(folder, fileName);
                    SaveFileDialog dlg = new SaveFileDialog();
                    dlg.Filter = "PDF Files (*.pdf)|*.pdf";
                    dlg.FileName = fileName;
                    DataGridViewRow row = dgvQuery.Rows[e.RowIndex];
                    if (dlg.ShowDialog() == DialogResult.OK)
                    {
                        filePath = dlg.FileName;
                        string msg = GeneratePdf(filePath, row);
                        MessageBox.Show(msg);
                        return;
                    }
                }
                catch (Exception ex)
                {
                    Common_Functions.LogException(this.GetType().Name.ToString(), System.Reflection.MethodBase.GetCurrentMethod().Name.ToString(), string.Empty, 1, "ZPlusHightTechSecurity", null, ex.Message.ToString());
                    MessageBox.Show("Something want wrong!");
                    return;
                }
            }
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

        private void lblPagingInfo_Click(object sender, EventArgs e)
        {

        }

        private void btnSaveQuery_Click(object sender, EventArgs e)
        {
            
            try
            {
                SqlHelper sqlHelper = new SqlHelper();

                if (txtPartyName.Text == "")
                {
                    MessageBox.Show("Please enter party name!");               
                    return;
                }
                if (txtCity.Text == "")
                {
                    MessageBox.Show("Please enter city/village!");                    
                    return;
                }

                if (cmbStatus.SelectedValue.ToString() == "0")
                {
                    MessageBox.Show("Please select status!");
                    return;
                }

                if (txtTName.Text == "")
                {
                    MessageBox.Show("Please enter technician name!");
                    return;
                }

                if (txtTMobileNo.Text == "")
                {
                    MessageBox.Show("Please enter technician mobile no.!");
                    return;
                }

                if (txtProductDetail.Text == "")
                {
                    MessageBox.Show("Please enter product detail!");
                    return;
                }

                btnSaveQuery.Enabled = false;
                DataTable dt = sqlHelper.SaveClientQuery(QueryID, txtPartyName.Text, txtMobileNo.Text,
                     txtCity.Text, txtAddress.Text, txtTName.Text, txtTMobileNo.Text, txtProductDetail.Text, txtFault.Text, cmbStatus.SelectedValue.ToString(), txtRemark.Text);              
                if (dt != null && dt.Rows.Count > 0)
                {
                    clearCntrol();
                    LoadGrid();
                    FormatGrid();
                    btnSaveQuery.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                btnSaveQuery.Enabled = true;
                Common_Functions.LogException(this.GetType().Name.ToString(), System.Reflection.MethodBase.GetCurrentMethod().Name.ToString(), string.Empty, 1, "ZPlusHightTechSecurity", null, ex.Message.ToString());
                MessageBox.Show("Something want wrong!");
                return;
            }
        }

        private void btnCancelQuery_Click(object sender, EventArgs e)
        {
            clearCntrol();
        }

        private void clearCntrol()
        {
            txtPartyName.Clear();
            txtMobileNo.Clear();
            txtCity.Clear();
            txtAddress.Clear();
            txtTName.Clear();
            txtTMobileNo.Clear();
            txtProductDetail.Clear();
            txtFault.Clear();
            txtRemark.Clear();
            cmbStatus.SelectedValue = "0";
            QueryID = 0;
        }

        public string GeneratePdf(string filePath, DataGridViewRow row)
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
                    string gujFontPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                                                      "Fonts", "NotoSansGujarati-Regular.ttf");

                    BaseFont bfGujarati = BaseFont.CreateFont(gujFontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                    iTextSharp.text.Font gujFont = new iTextSharp.text.Font(bfGujarati, 10);
                    iTextSharp.text.Font gujBold = new iTextSharp.text.Font(bfGujarati, 12, iTextSharp.text.Font.BOLD);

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

                    PdfPTable info = new PdfPTable(1);
                    info.WidthPercentage = 100;

                    // fonts
                    iTextSharp.text.Font bold = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);
                    iTextSharp.text.Font normal = FontFactory.GetFont(FontFactory.HELVETICA, 10);

                    // build paragraph with mixed bold + normal text
                    Paragraph p = new Paragraph();

                    p.Add(new Chunk("Name : ", bold));
                    p.Add(new Chunk(row.Cells["varPartyName"].Value?.ToString() ?? "", normal));
                    p.Add(Chunk.NEWLINE);
                    p.Add(Chunk.NEWLINE);

                    p.Add(new Chunk("Mobile : ", bold));
                    p.Add(new Chunk(row.Cells["varMobileNo"].Value?.ToString() ?? "", normal));
                    p.Add(Chunk.NEWLINE);
                    p.Add(Chunk.NEWLINE);

                    p.Add(new Chunk("City : ", bold));
                    p.Add(new Chunk(row.Cells["varCity"].Value?.ToString() ?? "", normal));
                    p.Add(Chunk.NEWLINE);
                    p.Add(Chunk.NEWLINE);

                    p.Add(new Chunk("Address : ", bold));
                    p.Add(new Chunk(row.Cells["varAddress"].Value?.ToString() ?? "", normal));
                    p.Add(Chunk.NEWLINE);
                    p.Add(Chunk.NEWLINE);

                    //p.Add(new Chunk("Date : ", bold));
                    //p.Add(new Chunk(Convert.ToDateTime(q["dtQuoteDate"])
                    //                .ToString("dd-MM-yyyy"), normal));
                    //p.Add(Chunk.NEWLINE);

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

                    PdfPCell TitleCell = new PdfPCell(new Phrase("SERVICE CALL", titleFonts));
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
                    PdfPTable table = new PdfPTable(4);
                    table.WidthPercentage = 100;
                    table.SetWidths(new float[] { 8, 30, 30, 12 });

                    AddHeader(table, "SR");
                    AddHeader(table, "PRODUCT DETAIL");
                    AddHeader(table, "FAULT");
                    AddHeader(table, "DATE");

                    int sr = 1;

                    AddCell(table, sr.ToString());
                    AddCell(table, row.Cells["varProductDetail"].Value?.ToString() ?? "");
                    AddCell(table, row.Cells["varFault"].Value?.ToString() ?? "");
                    AddCell(table, row.Cells["Date"].Value?.ToString() ?? "");
                    doc.Add(table);


                    PdfPTable DispatchDetail = new PdfPTable(1);
                    DispatchDetail.WidthPercentage = 100;

                    // build paragraph with mixed bold + normal text
                    Paragraph pp = new Paragraph();
                    pp.Alignment = Element.ALIGN_RIGHT;
                    pp.Add(new Chunk("Technician Name : ", bold));
                    pp.Add(new Chunk(row.Cells["varTechnicianName"].Value?.ToString() ?? "", normal));
                    pp.Add(Chunk.NEWLINE);
                    pp.Add(Chunk.NEWLINE);

                    pp.Add(new Chunk("Technician No. : ", bold));
                    pp.Add(new Chunk(row.Cells["varTechnicianNumber"].Value?.ToString() ?? "", normal));
                    pp.Add(Chunk.NEWLINE);
                    pp.Add(Chunk.NEWLINE);

                    // cell
                    PdfPCell DispatchDetailCell = new PdfPCell(pp);
                    DispatchDetailCell.Padding = 8;
                    DispatchDetailCell.Border = iTextSharp.text.Rectangle.BOX;
                    DispatchDetailCell.BorderWidth = 1f;

                    DispatchDetail.AddCell(DispatchDetailCell);

                    // Add to document
                    doc.Add(DispatchDetail);


                    doc.Close();
                    return "PDF Generated Successfully";
                }
                catch (Exception ex)
                {
                    doc.Close();
                    Common_Functions.LogException(this.GetType().Name.ToString(), System.Reflection.MethodBase.GetCurrentMethod().Name.ToString(), string.Empty, 1, "ZPlusHightTechSecurity", null, ex.Message.ToString());
                    return "Something want wrong";
                }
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

    }
}
