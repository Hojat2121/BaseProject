using System;
namespace P_Model
{
    public class List_SelectModel_CompanySetting
    {
        public Int32? RowNum { set; get; }
        public Guid? RecordID { set; get; }
        public Guid? CreateByRecordID { set; get; }
        public Guid? ModifyByRecordID { set; get; }
        public string? CreateByName { set; get; }
        public string? ModifyByName { set; get; }
        public string? _Description { set; get; }
        public string? CompanyLogo_SFNSmall { set; get; }
        public string? DefaultReportXML { set; get; }
        public string? CompanyLogo { set; get; }
        public string? CompanySettingName { set; get; }
        public string? Tell { set; get; }
        public string? Fax { set; get; }
        public string? FormsColor { set; get; }
        public string? Address { set; get; }
        public string? BackupPath { set; get; }
        public string? Telegram { set; get; }
        public string? Email { set; get; }
        public Int32? ShowIndex { set; get; }
        public Int32? BackupDateLength { set; get; }
        public DateTime? CreateByDate { set; get; }
        public string? PersianCreateByDate { set; get; }
        public DateTime? ModifyByDate { set; get; }
        public string? PersianModifyByDate { set; get; }
        public string? CurrentPersianDate { set; get; }
        public string? CurrentTime { set; get; }

        public DateTime? DefaultWageYearDate { set; get; }
        public string? PersianDefaultWageYearDate { set; get; }
    }
}

