using P_Model.SfnSystemModels;
using System;
namespace P_Model
{ 
   public class List_SelectModel_EntityField  : mdlPublicAllList
    { 
        public string? EntityFieldName { set; get; } 
        public string? EntityFieldEnName { set; get; } 
        public Guid? DBTypeInfoRecordID { set; get; } 
        public Guid? RelationshipEntityRecordID { set; get; } 
        public Guid? ElementTypeInfoRecordID { set; get; } 
        public Guid? EntityRecordID { set; get; } 
        public Guid? RelationshipEntityFieldRecordID { set; get; } 
        public string? RelationshipEntityFieldName { set; get; } 
        public string? EntityName { set; get; } 
        public string? DBTypeInfoName { set; get; } 
        public string? RelationshipEntityName { set; get; } 
        public string? ElementTypeInfoName { set; get; } 
    }
}

