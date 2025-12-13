using System.ComponentModel.DataAnnotations; 
namespace P_Model
{ 
   public class Insert_ParametersModel_Entity : mdlPublicAllSaveParameters 
    { 
        public Guid? NtoNEntity1RecordID { set; get; } 
        public Guid? NtoNEntity2RecordID { set; get; } 
        public Guid? MenuRecordID { set; get; } 
        public string? ModuleFolderName { set; get; } 
        public string? SchemaName { set; get; } 
        public string? EntityEnName { set; get; } 
        [Required(ErrorMessage=" لطفا مقدار نام موجودیت2 را وارد نمایید . ")] 
        public string? EntityName { set; get; } 
        public Boolean? IsNtoN { set; get; } 
        public Int64? NumberCode { set; get; } 
    }
}

