
using System;
using System.ComponentModel.DataAnnotations;
namespace P_Model
{
    public class Update_ParametersModel_CompanySetting : Insert_ParametersModel_CompanySetting
    {
        [Required(ErrorMessage = "کد رکورد خالی میباشد.")]
        public Guid RecordID { set; get; }
    }
}

