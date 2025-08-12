#nullable enable

using P_Model.SfnSystemModels;
using System;

namespace P_Model
{
    public class List_ParametersModel_Menu : mdlPublicAllListParameters
    {
        public Guid? ActionMethodRecordID { get; set; }
        public Guid? RecordID { get; set; }
        public Guid? ParentMenuRecordID { get; set; }
        public Guid? SubSystemRecordID { get; set; }
        public Guid? CreateByRecordID { get; set; }
        public Guid? ModifyByRecordID { get; set; }
        public string? ActionMethodName { get; set; }
        public string? ParentMenuName { get; set; }
        public string? CreateByName { get; set; }
        public string? ModifyByName { get; set; }
        public string? SubSystemName { get; set; }
        public string? MenuName { get; set; }
        public string? ComponentName { get; set; }
        public string? ModalTitle { get; set; }
        public string? _Description { get; set; }
        public string? NotShowParts { get; set; }
        public string? Icon { get; set; }
        public int? ShowIndex { get; set; }
        public DateTime? CreateByDate { get; set; }
        public string? PersianCreateByDate { get; set; }
        public DateTime? ModifyByDate { get; set; }
        public string? PersianModifyByDate { get; set; }
    }
}
