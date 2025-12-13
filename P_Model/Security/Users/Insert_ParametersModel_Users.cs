using System;
using System.ComponentModel.DataAnnotations;
namespace P_Model
{
    public class Insert_ParametersModel_Users : mdlPublicAllSaveParameters
    {
        public Guid? PersonnelRecordID { set; get; }
        public string? UserPic { set; get; }
        public string? UsersName { set; get; }
        public string? UserPic_SFNSmall { set; get; }
        public string? LoginPassword { set; get; }
        [Required(ErrorMessage = " لطفا نام کاربری را وارد نمایید. ")]
        public string? LoginName { set; get; }
        public Boolean IsSendSMS { set; get; }
        public Boolean IsCheckIP { set; get; }
        public Boolean IsCheckLoginTime { set; get; }
        public TimeSpan? StartLoginTime { set; get; }
        public TimeSpan? EndLoginTime { set; get; }
        public Int32 ChagePasswordDayLimit { set; get; }
        public Guid? AdminUserRecordID { set; get; }
        public string? Mobile { set; get; }
    }
}

