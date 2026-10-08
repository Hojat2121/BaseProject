using System;
using System.Collections.Generic;
using System.Text;

namespace P_Model
{
    public class mdlPublicAllList
    {
        public int TotalCount { get; set; }
        public Int32? RowNum { set; get; }
        public Int64? NumberCode { set; get; }
        public Boolean IsActive { set; get; }
        public DateTime? ModifyByDate { set; get; }

        public string? PersianModifyByDate { set; get; }

        public DateTime? CreateByDate { set; get; }
        public string? PersianCreateByDate { set; get; }
        public Int32? ShowIndex { set; get; }
        public string? Description { set; get; }

        public Guid? RecordID { set; get; }
        public Guid? ModifyByRecordID { set; get; }
        public Guid? CreateByRecordID { set; get; }
        public string? ModifyByName { set; get; }
        public string? CreateByName { set; get; }

        public string? FullName { set; get; }


        public string? GridRowColor { set; get; }
        public string? GridRowTitle { set; get; }
    }
}
