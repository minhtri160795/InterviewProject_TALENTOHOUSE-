using CodeUtility;
using DevExpress.Data.Filtering;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Xpo;
using DevExpress.Xpo;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using InterviewDevexpress.Module.DatabaseUpdate;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
namespace InterviewDevexpress.Module.Win.Forms
{
    public partial class FormImportBOMs : XtraForm
    {
        List<ImportBOMs> listBOMsImport = new List<ImportBOMs>();
        private readonly IObjectSpace _objectSpace;
        public FormImportBOMs()
        {
            InitializeComponent();
        }
        public FormImportBOMs(IObjectSpace objectSpace)
        {
            InitializeComponent();
            _objectSpace = objectSpace;
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.V))
            {
                btnBottomPaste_Click(null, EventArgs.Empty);
                return true; 
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
        private void btnBottomPaste_Click(object sender, EventArgs e)
        {
            try
            {
                if (Clipboard.ContainsText())
                {
                    string clipboardText = Clipboard.GetText();
                    string[] lines = clipboardText.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                    XPObjectSpace xpObjectSpace = _objectSpace as XPObjectSpace;
                    foreach (string line in lines)
                    {
                        string[] cells = line.Split('\t');
                        if (cells.Length >= 3)
                        {
                            if (!string.IsNullOrEmpty(cells[0].ToSafetyString().Trim()))
                            {
                                ImportBOMs bOM = new ImportBOMs(xpObjectSpace.Session);
                                bOM.ItemID = cells[0].ToSafetyString().Trim();
                                bOM.ComponentID = cells[1].ToSafetyString().Trim();
                                bOM.Qty = cells[2].ToInt();
                                listBOMsImport.Add(bOM);
                            }
                        }
                    }
                    BindingGrid();
                    if (listBOMsImport.Count > 0)
                        btnBottomImport.Enabled = true;
                    else
                        btnBottomImport.Enabled = false;

                    gridView.BestFitColumns();
                }
                else
                {
                    MessageBox.Show("Không có dữ liệu sao chép nào!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erorr btnBottomPaste_Click: {ex.Message}");
            }

        }

        private void btnBottomImport_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (var bOMImport in listBOMsImport)
                {
                    var item = _objectSpace.FindObject<Item>(
                        CriteriaOperator.Parse("ItemCode=?", bOMImport.ItemID));
                    if (item == null)
                    {
                        item = _objectSpace.CreateObject<Item>();
                        item.ItemCode = bOMImport.ItemID;
                    }

                    var component = _objectSpace.FindObject<Item>(
                        CriteriaOperator.Parse("ItemCode=?", bOMImport.ComponentID));
                    if (component == null)
                    {
                        component = _objectSpace.CreateObject<Item>();
                        component.ItemCode = bOMImport.ComponentID;
                    }

                    var bom = _objectSpace.CreateObject<BOM>();
                    bom.Item = item;
                    bom.ItemID = bOMImport.ItemID;
                    bom.ComponentID = bOMImport.ComponentID;
                    bom.Qty = bOMImport.Qty;
                }
                _objectSpace.CommitChanges();
                _objectSpace.Refresh();
                listBOMsImport.Clear();
                BindingGrid();
                btnBottomImport.Enabled = false;
                MessageBox.Show("Import thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erorr btnBottomImport_Click: {ex.Message}");
            }
        }

        private void btnBottomDelete_Click(object sender, EventArgs e)
        {
            try
            {
                int[] selectedRows = gridView.GetSelectedRows();
                foreach (int handle in selectedRows)
                {
                    var item = gridView.GetRow(handle) as ImportBOMs;
                    if (item != null)
                        listBOMsImport.Remove(item);
                }

                BindingGrid();
                if (listBOMsImport.Count > 0)
                    btnBottomImport.Enabled = true;
                else
                    btnBottomImport.Enabled = false;

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error btnBottomDelete_Click: {ex.Message}");
            }
        }

        private void FormImportBOMs_Load(object sender, EventArgs e)
        {
            StatusButton();
        }
        public void StatusButton()
        {
            btnBottomDelete.Enabled = false;
            btnBottomImport.Enabled = false;
        }

        private void gridView_SelectionChanged(object sender, DevExpress.Data.SelectionChangedEventArgs e)
        {
            try
            {
                int[] selectedRows = gridView.GetSelectedRows();
                if (selectedRows.Count() > 0)
                    btnBottomDelete.Enabled = true;
                else
                    btnBottomDelete.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error gridView_RowCellClick: {ex.Message}");
            }
        }
        public void BindingGrid()
        {
            gridControlImport.DataSource = null;
            gridControlImport.DataSource = listBOMsImport;
            gridView.Columns["Item"].Visible = false;
            gridView.Columns["Oid"].Visible = false;
        }
    }
}
