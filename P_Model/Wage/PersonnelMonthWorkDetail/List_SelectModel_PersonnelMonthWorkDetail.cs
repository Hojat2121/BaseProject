using P_Model.SfnSystemModels;
namespace P_Model
{
    public class List_SelectModel_PersonnelMonthWorkDetail : mdlPublicAllList
    {
        public Int32? RowNum { set; get; }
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
        public Boolean IsActive { set; get; }
        public DateTime? CalcDate { set; get; }
        public string PersianCalcDate { set; get; }
        public DateTime? AcceptDate { set; get; }
        public string PersianAcceptDate { set; get; }
        public DateTime? ModifyByDate { set; get; }
        public string PersianModifyByDate { set; get; }
        public DateTime? CreateByDate { set; get; }
        public string PersianCreateByDate { set; get; }
        public Int32? LeaveDayCount { set; get; }
        public Int32? OldCountingChildren { set; get; }
        public Int32? NewCountingChildren { set; get; }
        public Int32? AddedCountingChildren { set; get; }
        public Int32? WorkInHoliday { set; get; }
        public Int32? ShowIndex { set; get; }
        public string _Description { set; get; }
        public string PersonnelMonthWorkDetailName { set; get; }
        public string PersonnelMonthWorkDetailEnName { set; get; }
        public string AccountNumber { set; get; }
        public string FinalDesc { set; get; }
        public string WorkState { set; get; }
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
        public Guid RecordID { set; get; }
        public Guid? CreateByRecordID { set; get; }
        public Guid? AcceptDateRecordID { set; get; }
        public string PersonnelMonthWorkName { set; get; }
        public string AcceptDateName { set; get; }
        public string CalcUsersName { set; get; }
        public string CreateByName { set; get; }
        public string PersonnelName { set; get; }
        public string ModifyByName { set; get; }

        public string PersonnelNameAndFamily { set; get; }
        public string Father { set; get; }
        //public Int64? InnerPersonnelCode { set; get; }
        public string ProjectName { set; get; }
        public string PersianPersonnelMonthWorkDate { set; get; }
        public DateTime? PersonnelMonthWorkDate { set; get; }
        public Int64? SumPay { set; get; }

        public string Family { set; get; }
        public string NationalCode { set; get; }


        public Guid? WagesGroupRecordID { set; get; }
        public Guid? MaritalStatusRecordID { set; get; }
        public Guid? EducationRecordID { set; get; }

        public string WagesGroupName { set; get; }
        public string Id { set; get; }
        public string IssuePlace { set; get; }
        public string MaritalStatusName { set; get; }
        public string InsuranceNumber { set; get; }
        public string EducationName { set; get; }
        public string WorkGroupTextCode { set; get; }
        public string WorkGroupName { set; get; }
        public string AccCode { set; get; }
        public string InnerPersonnelCode { set; get; }



        public DateTime? BirthDate { set; get; }
        public DateTime? StartDate { set; get; }
        public DateTime? LeaveWorkDate { set; get; }
        public string PersianBirthDate { set; get; }
        public string PersianStartDate { set; get; }
        public string PersianLeaveWorkDate { set; get; }

        public Int64? CountingYearOldWage { set; get; }
        public Double? OverTimePrice { set; get; }




        public Guid? AccBankRecordID { set; get; }

        public string AccBankName { set; get; }

        public Guid? CostCenterRecordID { set; get; }

        public string CostCenterName { set; get; }

        public Guid? InsuranceCenterRecordID { set; get; }

        public string InsuranceCenterName { set; get; }
        public Boolean IsHaveInsurance { set; get; }


        public Int64? Transportation { set; get; }

        public Int64? RightAttract { set; get; }

        public Int64? RoleWageDay { set; get; }

        public Int64? OtherWage { set; get; }

        public Int64? AdvantagesHomeAndBon { set; get; }

        public Int64? AbsenceCount { set; get; }
        public Int64? MonthDaysCount { set; get; }



        public Int64? SumDeductions { set; get; }
        public Int64? SumSalary { set; get; }
        public Int64 FinalSumSalary { set; get; }
        public string FinalSumSalaryText { set; get; }


        public Int32 TaxExemptionPercentage { set; get; }
        public string WorkshopNumber { set; get; }
        public string AgreementRow { set; get; }
        public Int64? InsurancePersonnelPriceMain { set; get; }

        public Int64? SalaryTaxPriceMain { set; get; }

        public string _Description_Fish { set; get; }
        public string _Description_Bank { set; get; }


        public string CalcType { set; get; }
        


        public Int64? NonCash { set; get; }


        public Int64? PersonnelMonthWorkCount { set; get; }

        public Int64? FinalAddedWorkTimePrice { set; get; }
        
        public Int64? TaxPriceH { set; get; }
        public Int64? TaxPrice27 { set; get; }



        public Int64? ACCPersonnelOtherWage { set; get; }



        public Int64? AddedWorkInNight { set; get; }
        public Int64? AddedWorkInNightPrice { set; get; }
        public Int64? FixedWorkInNight { set; get; }
        public Int64? FixedWorkInNightPrice { set; get; }


        public Int64? OthersBon { set; get; }
        
        public Boolean? IsCalcForNight { set; get; }


        public Int64? EidCalcedPrice { set; get; }
        public Int64? SanavatCalcedPrice { set; get; }
        public Int64? EidCalcedForMinusPrice { set; get; }
        public Int64? SanavatCalcedForMinusPrice { set; get; }


        public Int64? InsurancePriceForPersonnel { set; get; }
        public Int64? InsurancePriceForCompany { set; get; }
        public Int64? InsurancePriceForUnemployment { set; get; }
        public Int64? InsurancePriceForHardWork { set; get; }


        public Guid? InfoPersonnelIsargarState { set; get; }
        public string InfoPersonnelIsargarStateName { set; get; }
        public Int32? InfoPersonnelIsargarStateNumber { set; get; }


        public Int64? MarriedPrice { set; get; }
        public Int64? ProductivityRightPrice { set; get; }

        public Int64? YearOldWageForDay { set; get; }

        public Guid? PersonnelShiftRecordID { set; get; }
        public string PersonnelShiftName { set; get; }

        public Guid? ProjectRecordID { set; get; }
        public Int64? M137GHMM { set; get; }


        public string Mobile { set; get; }
        public string YearNumber { set; get; }
        

    }
}

