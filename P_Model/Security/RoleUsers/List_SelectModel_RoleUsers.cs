using System; 
namespace P_Model
{ 
   public class List_SelectModel_RoleUsers : mdlPublicAllList
    { 
        public Guid? UsersRecordID { set; get; } 
        public Guid? RoleRecordID { set; get; } 
        public string? RoleName { set; get; } 
        public string? UsersName { set; get; } 
        public string? RoleUsersName { set; get; } 
    }
}

