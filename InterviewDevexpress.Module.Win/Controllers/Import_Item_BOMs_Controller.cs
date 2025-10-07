using DevExpress.Data.Filtering;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using InterviewDevexpress.Module.Win.Forms;

namespace InterviewDevexpress.Module.Controllers
{
    public partial class Import_Item_BOMs_Controller : ViewController
    {
        public Import_Item_BOMs_Controller()
        {
            InitializeComponent();
            action_Import_BOMs.Execute += ImportAction_OpenImportView_Execute;
        }

        private void ImportAction_OpenImportView_Execute(object sender, SimpleActionExecuteEventArgs e)
        {
            IObjectSpace objectSpace = View.ObjectSpace;
            FormImportBOMs form = new FormImportBOMs(objectSpace);
            form.Show();

        }
        protected override void OnActivated()
        {
            base.OnActivated();
        }
        protected override void OnViewControlsCreated()
        {
            base.OnViewControlsCreated();
        }
        protected override void OnDeactivated()
        {
            base.OnDeactivated();
        }
    }
}
