namespace InterviewDevexpress.Module.Controllers
{
    partial class Import_Item_BOMs_Controller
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.action_Import_BOMs = new DevExpress.ExpressApp.Actions.SimpleAction(this.components);
            // 
            // action_Import_BOMs
            // 
            this.action_Import_BOMs.Caption = "Import BOM";
            this.action_Import_BOMs.Category = "View";
            this.action_Import_BOMs.ConfirmationMessage = null;
            this.action_Import_BOMs.Id = "action_Import_BOMs";
            this.action_Import_BOMs.TargetObjectType = typeof(InterviewDevexpress.Module.DatabaseUpdate.BOM);
            this.action_Import_BOMs.TargetViewId = "";
            this.action_Import_BOMs.TargetViewNesting = DevExpress.ExpressApp.Nesting.Nested;
            this.action_Import_BOMs.TargetViewType = DevExpress.ExpressApp.ViewType.ListView;
            this.action_Import_BOMs.ToolTip = null;
            this.action_Import_BOMs.TypeOfView = typeof(DevExpress.ExpressApp.ListView);
            // 
            // Import_Item_BOMs_Controller
            // 
            this.Actions.Add(this.action_Import_BOMs);

        }

        #endregion

        private DevExpress.ExpressApp.Actions.SimpleAction action_Import_BOMs;
    }
}
