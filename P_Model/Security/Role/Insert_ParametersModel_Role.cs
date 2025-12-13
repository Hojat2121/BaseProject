using System.ComponentModel.DataAnnotations; 
namespace P_Model
{ 
   public class Insert_ParametersModel_Role : mdlPublicAllSaveParameters 
    { 
        public Guid? ParentRecordID { set; get; } 
        public string? AdvantagesHome { set; get; } 
        [Required(ErrorMessage = " لطفا عنوان گروه کاربر را وارد نمایید. ")]
        public string? RoleName { set; get; }
        public Int64? AdvantagesBon { set; get; } 
        public Int64? AdvantagesDescendants { set; get; } 
        public Int64? OtherWage { set; get; } 
        public Int64? YearOldWage { set; get; } 
        public Int64? RoleWage { set; get; } 
        public Int64? OtherAdvantages { set; get; } 
    }
}

