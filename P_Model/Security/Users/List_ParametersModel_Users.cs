 using System; 
namespace P_Model
{ 
   public class List_ParametersModel_Users: mdlPublicAllListParameters 
    { 
        public Guid? ModifyByRecordID { set; get; } 
        public Guid? CreateByRecordID { set; get; } 
        public Guid? PersonnelRecordID { set; get; } 
        public Guid? RecordID { set; get; } 
        public string? CreateByName { set; get; } 
        public string? ModifyByName { set; get; } 
        public string? PersonnelName { set; get; } 
        public string? UsersName { set; get; } 
        public string? UserPic_SFNSmall { set; get; } 
        public string? LoginPassword { set; get; } 
        public string? LoginName { set; get; } 
        public string? _Description { set; get; } 
        public string? UserPic { set; get; } 
        public Int32? ShowIndex { set; get; } 
        public DateTime? CreateByDate { set; get; } 
        public string? PersianCreateByDate { set; get; } 
        public DateTime? ModifyByDate { set; get; } 
        public string? PersianModifyByDate { set; get; } 
        public Boolean? IsActive { set; get; }
        public string? Mobile { set; get; }


    }
}

