using P_Model.SfnSystemModels;

namespace P_Model
{ 
   public class List_ParametersModel_ActionMethod: mdlPublicAllListParameters 
    { 
        public Guid? SubSystemRecordID { set; get; } 
        public Guid? ActionTypeRecordID { set; get; } 
        public Guid? RecordID { set; get; } 
        public Guid? ModifyByRecordID { set; get; } 
        public Guid? CreateByRecordID { set; get; } 
        public string? ActionTypeName { set; get; } 
        public string? EnTableName { set; get; }
        public int? ActionTypeCode { set; get; }
        public string? CreateByName { set; get; } 
        public string? SubSystemName { set; get; } 
        public string? ModifyByName { set; get; } 
        public string? FilterQuery { set; get; } 
        public string? _Description { set; get; } 
        public string? ActionMethodName { set; get; } 
        public string? Title { set; get; } 
        public string? ControllerName { set; get; } 
        public string? ActionName { set; get; } 
        public Int32? ShowIndex { set; get; } 
        public DateTime? CreateByDate { set; get; } 
        public string? PersianCreateByDate { set; get; } 
        public DateTime? ModifyByDate { set; get; } 
        public string? PersianModifyByDate { set; get; } 
    }
}

