using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Persistent.Validation;
using DevExpress.Xpo;

namespace InterviewDevexpress.Module.DatabaseUpdate
{

    [NonPersistent]
    [DefaultClassOptions]
    public class ImportBOMs : BaseObject
    { 
        public ImportBOMs(Session session)
            : base(session)
        {
        }
        private string itemID;
        [Size(10)]
        [RuleRequiredField(DefaultContexts.Save, CustomMessageTemplate = "Item code không được để trống!")]
        public string ItemID
        {
            get { return itemID; }
            set { SetPropertyValue(nameof(ItemID), ref itemID, value); }
        }
        private string componentID;
        [Size(10)]
        [RuleRequiredField(DefaultContexts.Save, CustomMessageTemplate = "Component code không được để trống!")]
        public string ComponentID
        {
            get { return componentID; }
            set { SetPropertyValue(nameof(ComponentID), ref componentID, value); }
        }
        private int qty;
        [RuleRange(0, int.MaxValue, CustomMessageTemplate = "Số lượng không được nhỏ hơn 0!")]
        public int Qty
        {
            get { return qty; }
            set { SetPropertyValue(nameof(Qty), ref qty, value); }
        }

        private Item item;
        [RuleRequiredField(DefaultContexts.Save, CustomMessageTemplate = "Component code không được để trống!")]
        public Item Item
        {
            get => item;
            set => SetPropertyValue(nameof(Item), ref item, value);
        }
        public override void AfterConstruction()
        {
            base.AfterConstruction();
        }
    }
}