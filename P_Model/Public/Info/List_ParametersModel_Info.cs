using P_Model.SfnSystemModels;

namespace P_Model
{
    public class List_ParametersModel_Info : mdlPublicAllListParameters
    {
        public Guid? RecordID { set; get; }
        public Guid? CreateByRecordID { set; get; }
        public Guid? InfoTypeRecordID { set; get; }
        public Guid? ModifyByRecordID { set; get; }
        public string? InfoTypeName { set; get; }
        public string? InfoTypeEnName { set; get; }
        public string? CreateByName { set; get; }
        public string? ModifyByName { set; get; }
        public string? _Description { set; get; }
        public string? InfoName { set; get; }
        public string? InfoEnName { set; get; }
        public Int32? ShowIndex { set; get; }
        public DateTime? ModifyByDate { set; get; }
        public string? PersianModifyByDate { set; get; }
        public DateTime? CreateByDate { set; get; }
        public string? PersianCreateByDate { set; get; }
    }
}

