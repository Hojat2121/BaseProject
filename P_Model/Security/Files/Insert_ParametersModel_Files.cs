using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace P_Model
{
    public class Insert_ParametersModel_Files : mdlPublicAllSaveParameters
    {

        public Guid? BigImageFileRecordID { set; get; }
        public Guid? FileTypeRecordID { set; get; }
        public Guid? BaseTableRecordID { set; get; }
        public byte[]? SystemFile { set; get; }
        public string? SystemFileBase64 { set; get; }
        public string? SmallSystemFileBase64 { set; get; }
        public string? FullFileTypeName { set; get; }
        public string? FileTypeEnName { set; get; }

        public string? FilesName { set; get; }
        [StringLength(maximumLength: 200, ErrorMessage = " طول کاراکترهای نام جدول داده  باید بین 0 تا 200  باشد . ", MinimumLength = 0)]
        public string? BaseTableName { set; get; }
        [StringLength(maximumLength: 100, ErrorMessage = " طول کاراکترهای عنوان فایل  باید بین 0 تا 100  باشد . ", MinimumLength = 0)]
        public string? Title { set; get; }
        public Int32? Size { set; get; }
        // **22** public Int32? ShowIndex { set; get; }
    }
}

