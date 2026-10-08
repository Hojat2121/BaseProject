using System;
using System.Collections.Generic;
using System.Text;

namespace P_Model
{
    public class mdlPublicAllSaveParameters
    {
        public mdlPublicAllSaveParameters()
        {
            ActionMethodNames = new List<string>();
        }

        public Guid? CurrentUserRecordID { set; get; }
        public List<string> ActionMethodNames { set; get; }
        public Boolean IsAdmin { set; get; }

        public Guid? RecordID { set; get; }
        public Int32? ShowIndex { set; get; }
        public Int32? NumberCode { set; get; }
        public Boolean IsActive { set; get; }
        public string? Description { set; get; }


    }
}
