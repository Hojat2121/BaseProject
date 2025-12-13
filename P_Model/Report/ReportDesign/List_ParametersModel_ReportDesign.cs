using P_Model.SfnSystemModels;
namespace P_Model
{ 
   public class List_ParametersModel_ReportDesign: mdlPublicAllListParameters 
    { 
        public Guid? RecordID { set; get; } 
        public Guid? ModifyByRecordID { set; get; } 
        public Guid? MetaTableRecordID { set; get; } 
        public Guid? CreateByRecordID { set; get; } 
        public string? CreateByName { set; get; } 
        public string? ModifyByName { set; get; } 
        public string? MetaTableName { set; get; } 
        public string? ReportXML { set; get; } 
        public string? _Description { set; get; } 
        public string? ReportDesignName { set; get; } 
        public string? MethodName { set; get; } 
        public Int32? ShowIndex { set; get; } 
        public DateTime? ModifyByDate { set; get; } 
        public string? PersianModifyByDate { set; get; } 
        public DateTime? CreateByDate { set; get; } 
        public string? PersianCreateByDate { set; get; } 
    }
}

