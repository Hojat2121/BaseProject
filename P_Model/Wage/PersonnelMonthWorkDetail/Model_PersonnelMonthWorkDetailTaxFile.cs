namespace P_Model
{
    public class PersonnelMonthWorkDetailTaxFile
    {
        public string? SendDate { set; get; }
        public string? PersianSendDate { set; get; }

        public Int64? CurrentMonthTaxLiability { set; get; }
        public Int64? LastMonthTaxLiability { set; get; }

        public string? InsertDate { set; get; }
        public string? PersianInsertDate { set; get; }

        public Int64? PaymentMethod { set; get; }
        public string? CheckSerialNumber { set; get; }

        public string? CheckDate { set; get; }
        public string? PersianCheckDate { set; get; }

        public Int64? BankCode { set; get; }
        public string? BranchName { set; get; }
        public Int64? AccountNumber { set; get; }
        public Int64? Price { set; get; }
        public string? TreasuryPaymentDate { set; get; }
        public string? PersianTreasuryPaymentDate { set; get; }
        public Int64? TreasuryPaymentPrice { set; get; }
    }
}

