using System.ComponentModel.DataAnnotations; 
namespace P_Model
{ 
   public class Insert_ParametersModel_Entity : mdlPublicAllSaveParameters 
    { 
        public string? EntityEnName { set; get; } 
        public string? EntityName { set; get; }
        public string? ModuleFolderName { set; get; }
        public string? SchemaName { set; get; }
        public Guid? MenuRecordID { set; get; }



        public string? FormDesigneJson { set; get; }
        
    }
}

