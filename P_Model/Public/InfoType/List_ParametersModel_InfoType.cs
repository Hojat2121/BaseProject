 using System; 
 
namespace P_Model 
{ 
   public class List_ParametersModel_InfoType: mdlPublicAllListParameters 
    {
        public Guid? ModifyByRecordID { set; get; } 
        public Guid? CreateByRecordID { set; get; } 
        public string? ModifyByName { set; get; } 
        public string? CreateByName { set; get; } 
        public string? InfoTypeEnName { set; get; } 
        public string? InfoTypeName { set; get; } 
        public  DateTime? CreateByDate { set; get; } 
        public string? PersianCreateByDate { set; get; } 
        public  DateTime? ModifyByDate { set; get; } 
        public string? PersianModifyByDate { set; get; } 
    }
}

