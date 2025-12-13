namespace P_Model
{ 
   public class List_ParametersModel_Role: mdlPublicAllListParameters 
    { 
        public Guid? ModifyByRecordID { set; get; } 
        public Guid? ParentRecordID { set; get; } 
        public Guid? RecordID { set; get; } 
        public Guid? CreateByRecordID { set; get; } 
        public string? CreateByName { set; get; } 
        public string? ModifyByName { set; get; } 
        public string? RoleName { set; get; } 
        public string? _Description { set; get; } 
        public Int32? ShowIndex { set; get; } 
        public DateTime? CreateByDate { set; get; } 
        public string? PersianCreateByDate { set; get; } 
        public DateTime? ModifyByDate { set; get; } 
        public string? PersianModifyByDate { set; get; } 

    }
}

