using System;
using System.Collections.Generic;
using System.Text;

namespace P_Model
{
    public class mdlEntityMultiRecordID
    {
        public mdlEntityMultiRecordID()
        {
            AccessRecordIDs = new List<Guid>();
            ActionMethodNames = new List<string>();
        }
        public Guid RecordID { set; get; }
        public Guid? CurrentUserRecordID { set; get; }
        public List<Guid> AccessRecordIDs { set; get; }
        public List<string> ActionMethodNames { set; get; }
        public Boolean IsAdmin { set; get; }

    }
}
