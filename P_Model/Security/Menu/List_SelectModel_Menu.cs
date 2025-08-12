 using System; 
namespace P_Model
{ 
   public class List_SelectModel_Menu 
    { 
        public Int32? RowNum { set; get; }
        public Guid? ActionMethodRecordID { set; get; }
        public Guid? RecordID { set; get; } 
        public Guid? ParentMenuRecordID { set; get; } 
        public Guid? SubSystemRecordID { set; get; } 
        public Guid? CreateByRecordID { set; get; } 
        public Guid? ModifyByRecordID { set; get; } 
        public string ActionMethodName { set; get; } 
        public string ParentMenuName { set; get; } 
        public string CreateByName { set; get; } 
        public string ModifyByName { set; get; } 
        public string SubSystemName { set; get; } 
        public string MenuName { set; get; } 
        public string ComponentName { set; get; } 
        public string ModalTitle { set; get; } 
        public string _Description { set; get; } 
        public string NotShowParts { set; get; } 
        public string Icon { set; get; } 
        public Int32? ShowIndex { set; get; } 
        public DateTime? CreateByDate { set; get; } 
        public string PersianCreateByDate { set; get; } 
        public DateTime? ModifyByDate { set; get; } 
        public string PersianModifyByDate { set; get; } 
        public string FullMenuName { set; get; }
        public string MenuFilterName { set; get; }

        public Boolean? IsShowInTab { set; get; }
        public string MainModelstr { set; get; }


    }
}

