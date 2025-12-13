 using System; 
using System.ComponentModel.DataAnnotations; 
namespace P_Model
{ 
   public class Insert_ParametersModel_MetaTable : mdlPublicAllSaveParameters 
    { 
        public string? MetaTableName { set; get; } 
        public string? MetaTableEnName { set; get; } 
    }
}

