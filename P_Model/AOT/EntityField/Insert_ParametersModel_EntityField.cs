using P_Model;
using System.ComponentModel.DataAnnotations; 
namespace P_Model
{ 
   public class Insert_ParametersModel_EntityField : mdlPublicAllSaveParameters 
    { 
        public Guid? DBTypeInfoRecordID { set; get; } 
        public Guid? RelationshipEntityRecordID { set; get; } 
        public Guid? ElementTypeInfoRecordID { set; get; } 
        public Guid? EntityRecordID { set; get; } 
        public Guid? RelationshipEntityFieldRecordID { set; get; } 
        [Required(ErrorMessage=" لطفا مقدار نام فیلد موجودیت را وارد نمایید . ")] 
        public string? EntityFieldName { set; get; } 
        public string? EntityFieldEnName { set; get; } 
        public Int64? NumberCode { set; get; } 
    }
}

