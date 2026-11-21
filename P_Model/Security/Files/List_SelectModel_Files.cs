using System;
using Microsoft.AspNetCore.Http;

namespace P_Model
{
    public class List_SelectModel_Files : mdlPublicAllList
    {
        public Guid? BigImageFileRecordID { set; get; }
        public Guid? FileTypeRecordID { set; get; }
        public Guid? BaseTableRecordID { set; get; }
        public string? FileTypeName { set; get; }
        public string? FullFileTypeName { set; get; }
        public string? FileTypeEnName { set; get; }
        public byte[] SystemFile { set; get; }
        public string? SystemFileBase64 { set; get; }
        public string? systemFileBase64Image { set; get; }
        public string? SmallSystemFileBase64Image { set; get; }
        // **22** public string? _Description { set; get; }
        public string? FilesName { set; get; }
        public string? BaseTableName { set; get; }
        public string? Title { set; get; }
        public Int32? Size { set; get; }
        // **22** public Int32? ShowIndex { set; get; }
    }
}

