using System;
using System.Collections.Generic;

namespace P_Model
{
    public class mdlPublicAllListParameters
    {
        public string? JsonData { get; set; }
        public string? AlwaysFilterName { get; set; }
        public string? ViewFilterName { get; set; }

        public Guid? RefrenceRecordID { get; set; }
        public Guid? CurrentUserRecordID { get; set; }

        public int? PageIndex { get; set; }
        public int? PageSize { get; set; }

        public string? SortColumn { get; set; }
        public string? SortType { get; set; }
        public string? SearchValue { get; set; }
        public string? ElementType { get; set; }

        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        public List<Guid>? AccessRecordIDs { get; set; }
        public List<string>? ActionMethodNames { get; set; }

        public bool IsAdmin { get; set; }
        public bool IsReport { get; set; }
        public bool? IsActive { get; set; }
        public Guid? RecordID { get; set; }

    }
}
