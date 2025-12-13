using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace P_Model.Report.InsuranceLetter
{
    public class InsuranceLetterModel: mdlPublicAllSaveParameters
    {
        public List<Guid> AddedPersonnelRecordIDs { set; get; } // قبلا از کلاینت ارسال میشد . فعلا پاک نمیکنیم ولی بلا استفاده است
        public List<Guid> deletedPersonnelRecordIDs { set; get; } // قبلا از کلاینت ارسال میشد . فعلا پاک نمیکنیم ولی بلا استفاده است
        public Guid ProjectRecordID { set; get; }
        public string? PersianLetterDate { set; get; }
        public DateTime LetterDate { set; get; }
        public string? LetterNumber { set; get; }

        public DateTime? FromDate { set; get; }
        public DateTime? ToDate { set; get; }

    }
}
