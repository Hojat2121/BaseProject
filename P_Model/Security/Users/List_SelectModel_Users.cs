using System;
namespace P_Model
{
    public class List_SelectModel_Users : mdlPublicAllList
    {
        public Guid? PersonnelRecordID { set; get; }
        public string? PersonnelName { set; get; }
        public string? UsersName { set; get; }
        public string? UserPic_SFNSmall { set; get; }
        public string? LoginPassword { set; get; }
        public string? LoginName { set; get; }
        public string? UserPic { set; get; }
        
        public string? SmallImage { set; get; }


        public DateTime? ChangePasswordDate { set; get; }
        public string? PersianChangePasswordDate { set; get; }


        public Boolean IsSendSMS { set; get; }
        public Boolean IsCheckIP { set; get; }
        public Boolean IsCheckLoginTime { set; get; }
        public TimeSpan? StartLoginTime { set; get; }
        public TimeSpan? EndLoginTime { set; get; }
        public Int32 ChagePasswordDayLimit { set; get; }

        public Guid? AdminUserRecordID { set; get; }
        public string? AdminUserName{ set; get; }
        public string? DigitAcceptImage { set; get; }
        public string? Mobile { set; get; }

        public string? UserGroupsName { set; get; }

        public Guid? DefaultProjectRecordID { set; get; }
        public DateTime? DefaultYearAndMonthDate { set; get; }
        public string? PersianDefaultYearAndMonthDate { set; get; }
        public string? Email { set; get; }


        public string? ReceiverUserTitle { set; get; }
        public string? ReceiverRoleTitle { set; get; }

    }
}

