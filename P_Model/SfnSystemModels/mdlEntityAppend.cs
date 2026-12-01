using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_Model.SfnSystemModels
{
    public class mdlEntityAppend
    {
        public mdlEntityAppend()
        {
            SelectedRecordIDs = new List<Guid>();
            ActionMethodNames = new List<string>();
        }
        public Guid? RecordID { set; get; }
        public Guid? CurrentUserRecordID { set; get; }
        public List<Guid> SelectedRecordIDs { set; get; }
        public List<string> ActionMethodNames { set; get; }
        public Boolean IsAdmin { set; get; }
    }
}



