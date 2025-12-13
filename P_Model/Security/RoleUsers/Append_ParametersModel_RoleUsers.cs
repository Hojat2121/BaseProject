
using System.Collections.Generic;
namespace P_Model
{
    public class Append_ParametersModel_RoleUsers : Insert_ParametersModel_RoleUsers
    {
        public List<Guid> RoleRecordIDs { set; get; }
        public List<Guid> UsersRecordIDs { set; get; }
    }
}



