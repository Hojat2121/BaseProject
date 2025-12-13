namespace P_Model
{ 
   public class List_ParametersModel_EntityField: mdlPublicAllListParameters 
    { 
        public Int64? NumberCode { set; get; } 
        public Boolean? IsActive { set; get; } 
        public DateTime? CreateByDate { set; get; } 
        public string? PersianCreateByDate { set; get; } 
        public DateTime? ModifyByDate { set; get; } 
        public string? PersianModifyByDate { set; get; } 
        public Int32? ShowIndex { set; get; } 
        public string? _Description { set; get; } 
        public string? EntityFieldName { set; get; } 
        public string? EntityFieldEnName { set; get; } 
        public Guid? ModifyByRecordID { set; get; } 
        public Guid? CreateByRecordID { set; get; } 
        public Guid? DBTypeInfoRecordID { set; get; } 
        public Guid? RelationshipEntityRecordID { set; get; } 
        public Guid? ElementTypeInfoRecordID { set; get; } 
        public Guid? RecordID { set; get; } 
        public Guid? EntityRecordID { set; get; } 
        public Guid? RelationshipEntityFieldRecordID { set; get; } 
        public string? RelationshipEntityFieldName { set; get; } 
        public string? EntityName { set; get; } 
        public string? DBTypeInfoName { set; get; } 
        public string? CreateByName { set; get; } 
        public string? ModifyByName { set; get; } 
        public string? RelationshipEntityName { set; get; } 
        public string? ElementTypeInfoName { set; get; } 
    }
}

