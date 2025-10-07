namespace InterviewDevexpress.Module.Win.Forms
{
    partial class FormImportBOMs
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
            this.pnBottom = new System.Windows.Forms.Panel();
            this.btnBottomImport = new System.Windows.Forms.Button();
            this.btnBottomDelete = new System.Windows.Forms.Button();
            this.btnBottomPaste = new System.Windows.Forms.Button();
            this.pnTop = new System.Windows.Forms.Panel();
            this.lbTopHeader = new System.Windows.Forms.Label();
            this.gridControlImport = new DevExpress.XtraGrid.GridControl();
            this.gridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.pnBottom.SuspendLayout();
            this.pnTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridControlImport)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView)).BeginInit();
            this.SuspendLayout();
            // 
            // pnBottom
            // 
            this.pnBottom.Controls.Add(this.btnBottomImport);
            this.pnBottom.Controls.Add(this.btnBottomDelete);
            this.pnBottom.Controls.Add(this.btnBottomPaste);
            this.pnBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnBottom.Location = new System.Drawing.Point(15, 400);
            this.pnBottom.Name = "pnBottom";
            this.pnBottom.Size = new System.Drawing.Size(770, 35);
            this.pnBottom.TabIndex = 1;
            // 
            // btnBottomImport
            // 
            this.btnBottomImport.BackColor = System.Drawing.SystemColors.Control;
            this.btnBottomImport.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnBottomImport.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBottomImport.ForeColor = System.Drawing.Color.Blue;
            this.btnBottomImport.Location = new System.Drawing.Point(150, 0);
            this.btnBottomImport.Name = "btnBottomImport";
            this.btnBottomImport.Size = new System.Drawing.Size(75, 35);
            this.btnBottomImport.TabIndex = 2;
            this.btnBottomImport.Text = "Import";
            this.btnBottomImport.UseVisualStyleBackColor = false;
            this.btnBottomImport.Click += new System.EventHandler(this.btnBottomImport_Click);
            // 
            // btnBottomDelete
            // 
            this.btnBottomDelete.BackColor = System.Drawing.SystemColors.Control;
            this.btnBottomDelete.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnBottomDelete.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBottomDelete.ForeColor = System.Drawing.Color.OrangeRed;
            this.btnBottomDelete.Location = new System.Drawing.Point(75, 0);
            this.btnBottomDelete.Name = "btnBottomDelete";
            this.btnBottomDelete.Size = new System.Drawing.Size(75, 35);
            this.btnBottomDelete.TabIndex = 1;
            this.btnBottomDelete.Text = "Delete";
            this.btnBottomDelete.UseVisualStyleBackColor = false;
            this.btnBottomDelete.Click += new System.EventHandler(this.btnBottomDelete_Click);
            // 
            // btnBottomPaste
            // 
            this.btnBottomPaste.BackColor = System.Drawing.SystemColors.Control;
            this.btnBottomPaste.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnBottomPaste.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBottomPaste.ForeColor = System.Drawing.Color.DodgerBlue;
            this.btnBottomPaste.Location = new System.Drawing.Point(0, 0);
            this.btnBottomPaste.Name = "btnBottomPaste";
            this.btnBottomPaste.Size = new System.Drawing.Size(75, 35);
            this.btnBottomPaste.TabIndex = 0;
            this.btnBottomPaste.Text = "Paste";
            this.btnBottomPaste.UseVisualStyleBackColor = false;
            this.btnBottomPaste.Click += new System.EventHandler(this.btnBottomPaste_Click);
            // 
            // pnTop
            // 
            this.pnTop.Controls.Add(this.lbTopHeader);
            this.pnTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnTop.Location = new System.Drawing.Point(15, 15);
            this.pnTop.Name = "pnTop";
            this.pnTop.Size = new System.Drawing.Size(770, 35);
            this.pnTop.TabIndex = 2;
            // 
            // lbTopHeader
            // 
            this.lbTopHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbTopHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTopHeader.ForeColor = System.Drawing.Color.DodgerBlue;
            this.lbTopHeader.Location = new System.Drawing.Point(0, 0);
            this.lbTopHeader.Name = "lbTopHeader";
            this.lbTopHeader.Size = new System.Drawing.Size(770, 35);
            this.lbTopHeader.TabIndex = 0;
            this.lbTopHeader.Text = "IMPORT BOM";
            this.lbTopHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gridControlImport
            // 
            this.gridControlImport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControlImport.Location = new System.Drawing.Point(15, 15);
            this.gridControlImport.MainView = this.gridView;
            this.gridControlImport.Name = "gridControlImport";
            this.gridControlImport.Size = new System.Drawing.Size(770, 385);
            this.gridControlImport.TabIndex = 0;
            this.gridControlImport.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView});
            // 
            // gridView
            // 
            this.gridView.GridControl = this.gridControlImport;
            this.gridView.Name = "gridView";
            this.gridView.OptionsView.ShowFooter = true;
            this.gridView.SelectionChanged += new DevExpress.Data.SelectionChangedEventHandler(this.gridView_SelectionChanged);
            // 
            // FormImportBOMs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pnTop);
            this.Controls.Add(this.gridControlImport);
            this.Controls.Add(this.pnBottom);
            this.Name = "FormImportBOMs";
            this.Padding = new System.Windows.Forms.Padding(15);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Import Item BOMs";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.FormImportBOMs_Load);
            this.pnBottom.ResumeLayout(false);
            this.pnTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridControlImport)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel pnBottom;
        private System.Windows.Forms.Button btnBottomPaste;
        private System.Windows.Forms.Panel pnTop;
        private System.Windows.Forms.Label lbTopHeader;
        private System.Windows.Forms.Button btnBottomDelete;
        private System.Windows.Forms.Button btnBottomImport;
        private DevExpress.XtraGrid.GridControl gridControlImport;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView;
        //private DevExpress.XtraGrid.Columns.GridColumn col_ItemCode;
        //private DevExpress.XtraGrid.Columns.GridColumn col_CompontCode;
        //private DevExpress.XtraGrid.Columns.GridColumn col_Qty;
    }
}