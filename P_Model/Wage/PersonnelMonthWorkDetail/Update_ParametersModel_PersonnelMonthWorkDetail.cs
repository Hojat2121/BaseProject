
using System;
using System.ComponentModel.DataAnnotations;
namespace P_Model
{
    public class Update_ParametersModel_PersonnelMonthWorkDetail : Insert_ParametersModel_PersonnelMonthWorkDetail
    {
        [Required(ErrorMessage = "کد رکورد خالی میباشد.")]
        public Guid RecordID { set; get; }
    }
}

