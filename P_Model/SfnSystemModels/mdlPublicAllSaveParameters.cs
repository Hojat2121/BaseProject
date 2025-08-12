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
            AccessRecordIDs = new List<Guid>();
        }
        public Guid? CurrentUserRecordID { set; get; }
        public List<Guid> AccessRecordIDs { set; get; }
        public List<string> ActionMethodNames { set; get; }
        public Boolean IsAdmin { set; get; }

    }
}
