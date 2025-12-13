namespace P_Model
{ 
   public class List_ParametersModel_RoleUsers : mdlPublicAllListParameters 
    { 
        public Guid? CreateByRecordID { set; get; } 
        public Guid? UsersRecordID { set; get; } 
        public Guid? RecordID { set; get; } 
        public Guid? RoleRecordID { set; get; } 
        public Guid? ModifyByRecordID { set; get; } 
        public string? CreateByName { set; get; } 
        public string? RoleName { set; get; } 
        public string? UsersName { set; get; } 
        public string? ModifyByName { set; get; } 
        public string? RoleUsersName { set; get; } 
        public string? _Description { set; get; } 
        public Int32? ShowIndex { set; get; } 
        public DateTime? CreateByDate { set; get; } 
        public string? PersianCreateByDate { set; get; } 
        public DateTime? ModifyByDate { set; get; } 
        public string? PersianModifyByDate { set; get; } 
    }
}

