using System;
using System.ComponentModel.DataAnnotations;
namespace P_Model
{
    public class Insert_ParametersModel_ActionMethod : mdlPublicAllSaveParameters
    {
        public Guid? SubSystemRecordID { set; get; }
        public Guid? ActionTypeRecordID { set; get; }
        public string FilterQuery { set; get; }
        public string ActionMethodName { set; get; }
        public string _Description { set; get; }
        [StringLength(maximumLength: 500, ErrorMessage = " طول کاراکترهای عنوان  باید بین 0 تا 500  باشد . ", MinimumLength = 0)]
        public string Title { set; get; }
        [StringLength(maximumLength: 200, ErrorMessage = " طول کاراکترهای نام کنترلر  باید بین 0 تا 200  باشد . ", MinimumLength = 0)]
        public string ControllerName { set; get; }
        [StringLength(maximumLength: 200, ErrorMessage = " طول کاراکترهای نام اکشن  باید بین 0 تا 200  باشد . ", MinimumLength = 0)]
        public string ActionName { set; get; }
        public string EnTableName { set; get; }
        public Int32? ShowIndex { set; get; }
        public Int32 ActionTypeCode { get; set; }
        public Boolean IsCanAccessDataRecord { set; get; }
    }
}

