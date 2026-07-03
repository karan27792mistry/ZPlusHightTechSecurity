namespace ZPlusHightTechSecurity
{
    partial class frmHome
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvReplaceMent = new System.Windows.Forms.DataGridView();
            this.dgvQuery = new System.Windows.Forms.DataGridView();
            this.pnlServiceCall = new System.Windows.Forms.Panel();
            this.pnlReplacement = new System.Windows.Forms.Panel();
            this.lblReplacementTitel = new System.Windows.Forms.Label();
            this.lblServiceTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReplaceMent)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuery)).BeginInit();
            this.pnlServiceCall.SuspendLayout();
            this.pnlReplacement.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvReplaceMent
            // 
            this.dgvReplaceMent.AllowUserToAddRows = false;
            this.dgvReplaceMent.AllowUserToDeleteRows = false;
            this.dgvReplaceMent.AllowUserToResizeRows = false;
            this.dgvReplaceMent.BackgroundColor = System.Drawing.Color.White;
            this.dgvReplaceMent.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvReplaceMent.DefaultCellStyle = dataGridViewCellStyle7;
            this.dgvReplaceMent.Location = new System.Drawing.Point(29, 29);
            this.dgvReplaceMent.MultiSelect = false;
            this.dgvReplaceMent.Name = "dgvReplaceMent";
            this.dgvReplaceMent.ReadOnly = true;
            this.dgvReplaceMent.RowHeadersVisible = false;
            this.dgvReplaceMent.RowHeadersWidth = 51;
            this.dgvReplaceMent.RowTemplate.Height = 24;
            this.dgvReplaceMent.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReplaceMent.Size = new System.Drawing.Size(1760, 330);
            this.dgvReplaceMent.TabIndex = 118;
            // 
            // dgvQuery
            // 
            this.dgvQuery.AllowUserToAddRows = false;
            this.dgvQuery.AllowUserToDeleteRows = false;
            this.dgvQuery.AllowUserToResizeRows = false;
            this.dgvQuery.BackgroundColor = System.Drawing.Color.White;
            this.dgvQuery.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvQuery.DefaultCellStyle = dataGridViewCellStyle8;
            this.dgvQuery.Location = new System.Drawing.Point(28, 33);
            this.dgvQuery.MultiSelect = false;
            this.dgvQuery.Name = "dgvQuery";
            this.dgvQuery.ReadOnly = true;
            this.dgvQuery.RowHeadersVisible = false;
            this.dgvQuery.RowHeadersWidth = 51;
            this.dgvQuery.RowTemplate.Height = 24;
            this.dgvQuery.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvQuery.Size = new System.Drawing.Size(1760, 330);
            this.dgvQuery.TabIndex = 119;
            // 
            // pnlServiceCall
            // 
            this.pnlServiceCall.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlServiceCall.Controls.Add(this.dgvQuery);
            this.pnlServiceCall.Location = new System.Drawing.Point(38, 31);
            this.pnlServiceCall.Name = "pnlServiceCall";
            this.pnlServiceCall.Size = new System.Drawing.Size(1831, 399);
            this.pnlServiceCall.TabIndex = 135;
            // 
            // pnlReplacement
            // 
            this.pnlReplacement.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlReplacement.Controls.Add(this.dgvReplaceMent);
            this.pnlReplacement.Location = new System.Drawing.Point(38, 457);
            this.pnlReplacement.Name = "pnlReplacement";
            this.pnlReplacement.Size = new System.Drawing.Size(1831, 399);
            this.pnlReplacement.TabIndex = 136;
            // 
            // lblReplacementTitel
            // 
            this.lblReplacementTitel.AutoSize = true;
            this.lblReplacementTitel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblReplacementTitel.Location = new System.Drawing.Point(87, 447);
            this.lblReplacementTitel.Name = "lblReplacementTitel";
            this.lblReplacementTitel.Size = new System.Drawing.Size(177, 20);
            this.lblReplacementTitel.TabIndex = 137;
            this.lblReplacementTitel.Text = "Repair & ReplaceMent";
            this.lblReplacementTitel.UseMnemonic = false;
            // 
            // lblServiceTitle
            // 
            this.lblServiceTitle.AutoSize = true;
            this.lblServiceTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblServiceTitle.Location = new System.Drawing.Point(87, 22);
            this.lblServiceTitle.Name = "lblServiceTitle";
            this.lblServiceTitle.Size = new System.Drawing.Size(99, 20);
            this.lblServiceTitle.TabIndex = 138;
            this.lblServiceTitle.Text = "Service Call";
            this.lblServiceTitle.UseMnemonic = false;
            // 
            // frmHome
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1902, 1053);
            this.Controls.Add(this.lblServiceTitle);
            this.Controls.Add(this.lblReplacementTitel);
            this.Controls.Add(this.pnlReplacement);
            this.Controls.Add(this.pnlServiceCall);
            this.Name = "frmHome";
            this.Text = "frmHome";
            ((System.ComponentModel.ISupportInitialize)(this.dgvReplaceMent)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuery)).EndInit();
            this.pnlServiceCall.ResumeLayout(false);
            this.pnlReplacement.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvReplaceMent;
        private System.Windows.Forms.DataGridView dgvQuery;
        private System.Windows.Forms.Panel pnlServiceCall;
        private System.Windows.Forms.Panel pnlReplacement;      
        private System.Windows.Forms.Label lblReplacementTitel;
        private System.Windows.Forms.Label lblServiceTitle;
    }
}