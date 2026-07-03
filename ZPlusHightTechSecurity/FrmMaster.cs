using System;
using System.Drawing;
using System.Windows.Forms;

namespace ZPlusHightTechSecurity
{
    public partial class FrmMaster : Form
    {
        public FrmMaster()
        {
            InitializeComponent();
            this.IsMdiContainer = true;
            // APPLY BLUE MENU STYLE
            menuStrip1.Renderer = new BlueMenuRenderer();
            menuStrip1.BackColor = Color.White;
            menuStrip1.ForeColor = Color.Black;
            this.Load += FrmMaster_Load;
        }
        private void FrmMaster_Load(object sender, EventArgs e)
        {
            // Open Home page by default
            LoadPage(new frmHome());
            homeToolStripMenuItem.BackColor = Color.LightSeaGreen;
            quoteToolStripMenuItem.BackColor = Color.White;
            productToolStripMenuItem.BackColor = Color.White;
            enquiryToolStripMenuItem.BackColor = Color.White;
            replaceMentToolStripMenuItem.BackColor = Color.White;

            productToolStripMenuItem.ForeColor = Color.Black;
            quoteToolStripMenuItem.ForeColor = Color.Black;
            enquiryToolStripMenuItem.ForeColor = Color.Black;
            replaceMentToolStripMenuItem.ForeColor = Color.Black;
        }

        private void productToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadPage(new frmProductMaster());
            productToolStripMenuItem.BackColor = Color.LightSeaGreen; 
            quoteToolStripMenuItem.BackColor = Color.White;
            enquiryToolStripMenuItem.BackColor = Color.White;
            replaceMentToolStripMenuItem.BackColor = Color.White;
            homeToolStripMenuItem.BackColor = Color.White;

            quoteToolStripMenuItem.ForeColor = Color.Black;
            enquiryToolStripMenuItem.ForeColor = Color.Black;
            replaceMentToolStripMenuItem.ForeColor = Color.Black;
            homeToolStripMenuItem.ForeColor = Color.Black;

        }

        private void quoteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadPage(new frmQuoteProductPopup());
            quoteToolStripMenuItem.BackColor = Color.LightSeaGreen;            
            productToolStripMenuItem.BackColor = Color.White;
            enquiryToolStripMenuItem.BackColor = Color.White;
            replaceMentToolStripMenuItem.BackColor = Color.White;
            homeToolStripMenuItem.BackColor = Color.White;

            productToolStripMenuItem.ForeColor = Color.Black;
            enquiryToolStripMenuItem.ForeColor = Color.Black;
            replaceMentToolStripMenuItem.ForeColor = Color.Black;
            homeToolStripMenuItem.ForeColor = Color.Black;
        }

        private void enquiryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadPage(new frmClientQuery());

            enquiryToolStripMenuItem.BackColor = Color.LightSeaGreen;     

            productToolStripMenuItem.BackColor = Color.White;
            quoteToolStripMenuItem.BackColor = Color.White;
            replaceMentToolStripMenuItem.BackColor = Color.White;
            homeToolStripMenuItem.BackColor = Color.White;

            productToolStripMenuItem.ForeColor = Color.Black;
            quoteToolStripMenuItem.ForeColor = Color.Black;
            replaceMentToolStripMenuItem.ForeColor = Color.Black;
            homeToolStripMenuItem.ForeColor = Color.Black;
        }

        public void OpenEnquiryPage(int QueryID)
        {
            // Load page
            LoadPage(new frmClientQuery(QueryID));

            enquiryToolStripMenuItem.BackColor = Color.LightSeaGreen;

            productToolStripMenuItem.BackColor = Color.White;
            quoteToolStripMenuItem.BackColor = Color.White;
            replaceMentToolStripMenuItem.BackColor = Color.White;
            homeToolStripMenuItem.BackColor = Color.White;

            productToolStripMenuItem.ForeColor = Color.Black;
            quoteToolStripMenuItem.ForeColor = Color.Black;
            replaceMentToolStripMenuItem.ForeColor = Color.Black;
            homeToolStripMenuItem.ForeColor = Color.Black;
        }

        private void replaceMentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadPage(new frmReplaceMent());
            replaceMentToolStripMenuItem.BackColor = Color.LightSeaGreen;     

            productToolStripMenuItem.BackColor = Color.White;
            quoteToolStripMenuItem.BackColor = Color.White;
            enquiryToolStripMenuItem.BackColor = Color.White;
            homeToolStripMenuItem.BackColor = Color.White;

            productToolStripMenuItem.ForeColor = Color.Black;
            quoteToolStripMenuItem.ForeColor = Color.Black;
            enquiryToolStripMenuItem.ForeColor = Color.Black;
            homeToolStripMenuItem.ForeColor = Color.Black;

            // future page
        }

        public void OpenReplaceMentPage(int replacementId)
        {
            // Load page
            LoadPage(new frmReplaceMent(replacementId));

            replaceMentToolStripMenuItem.BackColor = Color.LightSeaGreen;

            productToolStripMenuItem.BackColor = Color.White;
            quoteToolStripMenuItem.BackColor = Color.White;
            enquiryToolStripMenuItem.BackColor = Color.White;
            homeToolStripMenuItem.BackColor = Color.White;

            productToolStripMenuItem.ForeColor = Color.Black;
            quoteToolStripMenuItem.ForeColor = Color.Black;
            enquiryToolStripMenuItem.ForeColor = Color.Black;
            homeToolStripMenuItem.ForeColor = Color.Black;
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // ========= PANEL BASED PAGE LOADER =========
        public void LoadPage(Form frm)
        {
            //panelContainer.Controls.Clear();

            //frm.TopLevel = false;
            //frm.FormBorderStyle = FormBorderStyle.None;
            //frm.Dock = DockStyle.Fill;

            //panelContainer.Controls.Add(frm);
            //frm.Show();

            panelContainer.Controls.Clear();

            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;

            panelContainer.Controls.Add(frm);
            frm.Show();
        }

        private void homeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadPage(new frmHome());

            homeToolStripMenuItem.BackColor = Color.LightSeaGreen;
            quoteToolStripMenuItem.BackColor = Color.White;
            productToolStripMenuItem.BackColor = Color.White;
            enquiryToolStripMenuItem.BackColor = Color.White;
            replaceMentToolStripMenuItem.BackColor = Color.White;

            productToolStripMenuItem.ForeColor = Color.Black;
            quoteToolStripMenuItem.ForeColor = Color.Black;
            enquiryToolStripMenuItem.ForeColor = Color.Black;
            replaceMentToolStripMenuItem.ForeColor = Color.Black;
        }

        private void SetActiveMenu(ToolStripMenuItem activeItem)
        {
            foreach (ToolStripMenuItem item in menuStrip1.Items)
            {
                item.BackColor = Color.White;
                item.ForeColor = Color.Black;
            }

            activeItem.BackColor = Color.LightSeaGreen;
            activeItem.ForeColor = Color.White;
        }
    }

    // ==========================================
    // CUSTOM BLUE MENU RENDERER
    // ==========================================
    public class BlueMenuRenderer : ToolStripProfessionalRenderer
    {
        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            if (e.Item.Selected || e.Item.Pressed)
            {
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(0, 120, 215)))
                {
                    e.Graphics.FillRectangle(brush, new Rectangle(Point.Empty, e.Item.Size));
                }
            }
            else
            {
                base.OnRenderMenuItemBackground(e);
            }
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            if (e.Item.Selected || e.Item.Pressed)
                e.TextColor = Color.White;

            base.OnRenderItemText(e);
        }
    }
}
