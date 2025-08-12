
using System;
using System.ComponentModel.DataAnnotations;
namespace P_Model
{
    public class Update_ParametersModel_MetaTable : Insert_ParametersModel_MetaTable
    {
        [Required(ErrorMessage = "کد رکورد خالی میباشد.")]
        public Guid RecordID { set; get; }
    }
}

