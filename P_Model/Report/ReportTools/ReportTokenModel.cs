using System;
using System.Collections.Generic;
using System.Text;

namespace P_Model.Report.ReportTools
{
    public class ReportTokenModel
    {
        public Guid ReportToken { set; get; }
        public Guid? ReportDesignRecordID { set; get; }

        public mdlReport mdlReportObject { set; get; }
        
    }
}
