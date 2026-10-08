using P_Model;
using System.ComponentModel.DataAnnotations; 
namespace P_Model
{ 
   public class Insert_ParametersModel_EntityField : mdlPublicAllSaveParameters 
    { 
        public Guid? EntityRecordID { set; get; }
        public Guid? RelationshipEntityRecordID { set; get; }
        public Guid? ElementTypeInfoRecordID { set; get; }
        public string? EntityFieldName { set; get; }
        public string? EntityFieldEnName { set; get; }
        public Boolean IsRelationship { set; get; }
        public Boolean IsDisabled { set; get; }
        public Boolean IsNotNull { set; get; }
        public string? ListValues { set; get; }

    }
}

