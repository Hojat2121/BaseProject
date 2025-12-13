using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace P_Model
{
   public class mdlReport
    {
        public DataSet ReportDataSet { set; get; }
        public string? ReportDesignXML { set; get; }
    }
}
