using P_Model.SfnSystemModels;
using System;
namespace P_Model
{ 
   public class List_SelectModel_EntityField  : mdlPublicAllList
    { 
        public string? EntityFieldName { set; get; } 

        public string? EntityFieldEnName { set; get; } 
        public string? EntityFieldEnNameUpper { set; get; } 
        public string? EntityFieldEnNameLower { set; get; }



        public Guid? RelationshipEntityRecordID { set; get; } 
        public Guid? ElementTypeInfoRecordID { set; get; } 
        public Guid? EntityRecordID { set; get; } 

        
        public string? EntityName { set; get; } 

        public string? RelationshipEntityName { set; get; } 
        public string? RelationshipEntityEnName { set; get; } 
        public string? RelationshipEntityEnNameUpper { set; get; }
        public string? RelationshipEntityEnNameLower { set; get; } 

        public string? ElementTypeInfoName { set; get; }
        public string? ElementTypeInfoEnName { set; get; }
        public Boolean IsRelationship { set; get; }
        public Boolean IsDisabled { set; get; }

        public Boolean IsNotNull { set; get; }
        public string? ListValues { set; get; }

        public Guid? RelationshipNameRecordID { set; get; }
        public Guid? RelationshipCodeRecordID { set; get; }


        public string? RelationshipModuleFolderNameUpper { set; get; }
        public string? RelationshipModuleFolderNameLower { set; get; }


    }
}

