namespace P_Model
{ 
   public class Insert_ParametersModel_RoleUsers : mdlPublicAllSaveParameters 
    { 
        public Guid? UsersRecordID { set; get; } 
        public Guid? RoleRecordID { set; get; } 
        public string? RoleUsersName { set; get; } 
    }
}

