using P_Model.SfnSystemModels;

namespace P_Model
{ 
   public class List_ParametersModel_CallActionLog: mdlPublicAllListParameters 
    { 
        public Guid? CreateByRecordID { set; get; } 
        public Guid? RecordID { set; get; } 
        public Guid? ModifyByRecordID { set; get; } 
        public string? ModifyByName { set; get; } 
        public string? CreateByName { set; get; } 
        public string? RequestJson { set; get; } 
        public string? ResponseJson { set; get; } 
        public string? CallActionLogEnName { set; get; } 
        public string? CallActionLogName { set; get; } 
        public string? ActionType { set; get; } 
        public string? TableEnName { set; get; } 
        public string? _Description { set; get; } 
        public Int32? FinalResultTypeCode { set; get; } 
        public Int32? ShowIndex { set; get; } 
        public DateTime? CreateByDate { set; get; } 
        public string? PersianCreateByDate { set; get; } 
        public DateTime? ModifyByDate { set; get; } 
        public string? PersianModifyByDate { set; get; } 
        public Boolean? IsActive { set; get; }


        public Guid? ActionMethodRecordID { set; get; }
        
    }
}

