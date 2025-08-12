
using System;
using System.ComponentModel.DataAnnotations;
namespace P_Model
{
    public class Update_ParametersModel_CallActionLog : Insert_ParametersModel_CallActionLog
    {
        [Required(ErrorMessage = "کد رکورد خالی میباشد.")]
        public Guid RecordID { set; get; }
    }
}

