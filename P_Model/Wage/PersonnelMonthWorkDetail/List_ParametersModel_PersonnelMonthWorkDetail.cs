using P_Model.SfnSystemModels;

namespace P_Model
{ 
   public class List_ParametersModel_PersonnelMonthWorkDetail: mdlPublicAllListParameters 
    { 
        public Int64? SupplementaryInsuranceCompanyPrice { set; get; } 
        public Int64? NumberCode { set; get; } 
        public Int64? FixPrice { set; get; } 
        public Int64? LifeInsurancePersonnelPrice { set; get; } 
        public Int64? Penalty { set; get; } 
        public Int64? InsurancePersonnelPrice { set; get; } 
        public Int64? workInNightPrice { set; get; } 
        public Int64? RightMilk { set; get; } 
        public Int64? YearOldWage { set; get; } 
        public Int64? RoleWage { set; get; } 
        public Int64? WageHelpPrice { set; get; } 
        public Int64? LoanPrice { set; get; } 
        public Int64? AdvantagesHome { set; get; } 
        public Int64? SupplementaryInsurancePersonnelPrice { set; get; } 
        public Int64? SalaryTaxPrice { set; get; } 
        public Int64? workInFridayPrice { set; get; } 
        public Int64? AdvantagesDescendants { set; get; } 
        public Int64? OtherAndReward { set; get; } 
        public Int64? WorkInHolidayPrice { set; get; } 
        public Int64? LifeInsuranceCompanyPrice { set; get; } 
        public Int64? TransportationPrice { set; get; } 
        public Int64? OtherDeductionsPrice { set; get; } 
        public Int64? DelayedPrice { set; get; } 
        public Int64? MissionPrice { set; get; } 
        public Int64? AdvantagesBon { set; get; } 
        public Int64? Reward { set; get; } 
        public Int64? DamagePrice { set; get; } 
        public Int64? AddedWorkTimePrice { set; get; } 
        public Boolean? IsActive { set; get; } 
        public DateTime? CalcDate { set; get; } 
        public string? PersianCalcDate { set; get; } 
        public DateTime? AcceptDate { set; get; } 
        public string? PersianAcceptDate { set; get; } 
        public DateTime? ModifyByDate { set; get; } 
        public string? PersianModifyByDate { set; get; } 
        public DateTime? CreateByDate { set; get; } 
        public string? PersianCreateByDate { set; get; } 
        public Int32? LeaveDayCount { set; get; } 
        public Int32? OldCountingChildren { set; get; } 
        public Int32? NewCountingChildren { set; get; } 
        public Int32? AddedCountingChildren { set; get; } 
        public Int32? WorkInHoliday { set; get; } 
        public Int32? ShowIndex { set; get; } 
        public string? _Description { set; get; } 
        public string? PersonnelMonthWorkDetailName { set; get; } 
        public string? PersonnelMonthWorkDetailEnName { set; get; } 
        public string? AccountNumber { set; get; } 
        public string? FinalDesc { set; get; } 
        public string? WorkState { set; get; } 
        public Int32? AddedWorkTime { set; get; } 
        public Int32? workInFriday { set; get; } 
        public Int32? WorkTime { set; get; } 
        public Int32? FinalAddedWorkTime { set; get; } 
        public Int32? FixAddedWorkTime { set; get; } 
        public Int32? workInNight { set; get; } 
        public Guid? CalcUsersRecordID { set; get; } 
        public Guid? ModifyByRecordID { set; get; } 
        public Guid? PersonnelRecordID { set; get; } 
        public Guid? PersonnelMonthWorkRecordID { set; get; } 
        public Guid? RecordID { set; get; } 
        public Guid? CreateByRecordID { set; get; } 
        public Guid? AcceptDateRecordID { set; get; } 
        public string? PersonnelMonthWorkName { set; get; } 
        public string? AcceptDateName { set; get; } 
        public string? CalcUsersName { set; get; } 
        public string? CreateByName { set; get; } 
        public string? PersonnelName { set; get; } 
        public string? ModifyByName { set; get; }




        public Guid? ProjectRecordID { set; get; }
        public DateTime? PersonnelMonthWorkDate { set; get; }


        public string? CalcType { set; get; }




        public Int64? FromPersonnel { set; get; }
        public Int64? ToPersonnel { set; get; }

        public Guid? CostCenterRecordID { set; get; }
        public Guid? InsuranceCenterRecordID { set; get; }
        public Boolean? IsHaveInsurance { set; get; }
        public Boolean? IsPrintSum { set; get; }


        public Guid? AccBankRecordID { set; get; }
        public Boolean? IsOfficePersonnel { set; get; }


        public string? CompanyAccountID { set; get; }


        public Guid? PersonnelShiftRecordID { set; get; }
        public Guid? PersonnelFishRecordID { set; get; }
    }
}

