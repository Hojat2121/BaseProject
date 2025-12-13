using P_Model.SfnSystemModels;
namespace P_Model
{ 
   public class List_ParametersModel_Entity: mdlPublicAllListParameters 
    { 
        public Int64? NumberCode { set; get; } 
        public Boolean? IsActive { set; get; } 
        public Boolean? IsNtoN { set; get; } 
        public DateTime? ModifyByDate { set; get; } 
        public string? PersianModifyByDate { set; get; } 
        public DateTime? CreateByDate { set; get; } 
        public string? PersianCreateByDate { set; get; } 
        public Int32? ShowIndex { set; get; } 
        public string? _Description { set; get; } 
        public string? EntityName { set; get; } 
        public string? EntityEnName { set; get; } 
        public string? ModuleFolderName { set; get; } 
        public string? SchemaName { set; get; } 
        public Guid? RecordID { set; get; } 
        public Guid? ModifyByRecordID { set; get; } 
        public Guid? MenuRecordID { set; get; } 
        public Guid? CreateByRecordID { set; get; } 
        public Guid? NtoNEntity2RecordID { set; get; } 
        public Guid? NtoNEntity1RecordID { set; get; } 
        public string? MenuName { set; get; } 
        public string? ModifyByName { set; get; } 
        public string? NtoNEntity2Name { set; get; } 
        public string? NtoNEntity1Name { set; get; } 
        public string? CreateByName { set; get; } 
    }
}

