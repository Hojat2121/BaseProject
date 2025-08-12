using System;
using System.ComponentModel.DataAnnotations;
namespace P_Model
{
    public class Insert_ParametersModel_ReportDesign : mdlPublicAllSaveParameters
    {
        public Guid? MetaTableRecordID { set; get; }
        public string ReportXML { set; get; }
        public string _Description { set; get; }
        public string ReportDesignName { set; get; }
        [StringLength(maximumLength: 200, ErrorMessage = " طول کاراکترهای نام متد  باید بین 0 تا 200  باشد . ", MinimumLength = 0)]
        public string MethodName { set; get; }
        public Int32? ShowIndex { set; get; }
    }
}

