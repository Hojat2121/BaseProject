
using System;
using System.ComponentModel.DataAnnotations;
namespace P_Model
{
    public class Update_ParametersModel_Menu : Insert_ParametersModel_Menu
    {
        [Required(ErrorMessage = "کد رکورد خالی میباشد.")]
        public Guid RecordID { set; get; }
    }
}

