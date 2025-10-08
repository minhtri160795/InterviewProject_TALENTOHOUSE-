using DevExpress.Data.Filtering;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.DC;
using DevExpress.ExpressApp.Model;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Persistent.Validation;
using DevExpress.Xpo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace InterviewDevexpress.Module.DatabaseUpdate
{
    [DefaultClassOptions]
    public class Item : BaseObject
    {
        public Item(Session session)
            : base(session)
        {
        }
        private string itemCode;
        [RuleUniqueValue(DefaultContexts.Save, CustomMessageTemplate = "ItemCode đã tồn tại, vui lòng nhập mã khác!")]
        [Size(10)]
        [RuleRequiredField(DefaultContexts.Save, CustomMessageTemplate = "Item code không được để trống!")]
        public string ItemCode
        {
            get => itemCode;
            set => SetPropertyValue(nameof(ItemCode), ref itemCode, value);
        }

        private string description;
        [Size(250)]
        //[RuleRequiredField(DefaultContexts.Save, CustomMessageTemplate = "Description không được để trống!")]
        public string Description
        {
            get => description;
            set => SetPropertyValue(nameof(Description), ref description, value);
        }

        private byte[] image;
        [ImageEditor(ListViewImageEditorCustomHeight = 150, DetailViewImageEditorFixedHeight = 300)]
        public byte[] Image
        {
            get => image;
            set => SetPropertyValue(nameof(Image), ref image, value);
        }
        [Association("Item-BOMs")]
        public XPCollection<BOM> BOMs
        {
            get { return GetCollection<BOM>(nameof(BOMs)); }
        }
        public override void AfterConstruction()
        {
            base.AfterConstruction();
        }
    }
}