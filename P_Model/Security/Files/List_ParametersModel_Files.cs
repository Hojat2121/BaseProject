 using System;
using Microsoft.AspNetCore.Http;
 
namespace P_Model 
{ 
   public class List_ParametersModel_Files: mdlPublicAllListParameters 
    { 
        public Guid? BigImageFileRecordID { set; get; } 
        public Guid? FileTypeRecordID { set; get; } 
        public Guid? BaseTableRecordID { set; get; } 
        public Guid? ModifyByRecordID { set; get; } 
        public Guid? CreateByRecordID { set; get; } 
        public string? CreateByName { set; get; } 
        public string? FileTypeName { set; get; } 
        public string? ModifyByName { set; get; } 
        public string? SystemFile { set; get; } 
        public string? FilesName { set; get; } 
        public string? BaseTableName { set; get; } 
        public string? Title { set; get; } 
        public Int32? Size { set; get; } 
        public  DateTime? ModifyByDate { set; get; } 
        public string? PersianModifyByDate { set; get; } 
        public  DateTime? CreateByDate { set; get; } 
        public string? PersianCreateByDate { set; get; } 
    }
}

