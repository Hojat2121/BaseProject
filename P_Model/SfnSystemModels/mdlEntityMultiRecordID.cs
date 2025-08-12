using System;
using System.Collections.Generic;
using System.Text;

namespace P_Model.SfnSystemModels
{
    public class mdlEntityMultiRecordID
    {
        public mdlEntityMultiRecordID()
        {
            RecordIDs = new List<Guid>();
            AccessRecordIDs = new List<Guid>();
            ActionMethodNames = new List<string>();
        }
        public List<Guid> RecordIDs { set; get; }
        public Guid? CurrentUserRecordID { set; get; }
        public List<Guid> AccessRecordIDs { set; get; }
        public List<string> ActionMethodNames { set; get; }
        public Boolean IsAdmin { set; get; }

    }
}
