using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_Model.SfnSystemModels
{
    public class mdlResponse<T>
    {
        public mdlResponse()
        {
            ResultMessageList = new List<string>();
            ResultTechnicalMessageList = new List<string>();
            SelectedList = new List<T>();
        }
        public Guid? NewRowRecordID { set; get; }
        public Guid? NewToken { set; get; }
        public int ResultTypeCode { set; get; } = 0;//Error=1 - TryError=-1 - Success=0
        public int? SelectCount { set; get; }
        public string Json { set; get; }
        public List<string> ResultMessageList { set; get; }
        public List<string> ResultTechnicalMessageList { set; get; }
        public List<T> SelectedList { set; get; }
    }
}
