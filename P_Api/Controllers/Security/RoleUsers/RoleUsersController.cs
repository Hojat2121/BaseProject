
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using P_Model;
using P_Model.SfnSystemModels;
using P_Service.Report.RoleUsers;

namespace ProjectApi.Controllers
{
    [Route("api/Security/[controller]/[action]")]
    [EnableCors("CorsPolicy")]
    [ApiController]

    public class RoleUsersController : ControllerBase
    {
        private readonly RequestContext _request;
        public RoleUsersController(RequestContext request)
        {
            _request = request;
            RoleUsersServiceObj = new RoleUsersService(_request);
        }
        RoleUsersService RoleUsersServiceObj;



        [HttpPost]
        [AuthorizationMetadata("گزارش لیست انتصاب کاربر و گروه کاربر",  Enums_ActionType.ViewReport)]
        public async Task<mdlResponse<ReportTokenModel>> ViewReportList([FromBody] List_ParametersModel_RoleUsers list_ParametersModel_RoleUsers)
        {
            return await RoleUsersServiceObj.SaveReportObjList(list_ParametersModel_RoleUsers);
        }

        [HttpPost]
        [AuthorizationMetadata("ویرایش گزارش لیست انتصاب کاربر و گروه کاربر",  Enums_ActionType.DesignReport)]
        public async Task<mdlResponse<ReportTokenModel>> DesignReportList([FromBody] List_ParametersModel_RoleUsers list_ParametersModel_RoleUsers)
        {
            return await  RoleUsersServiceObj.SaveReportObjList(list_ParametersModel_RoleUsers);
        }



        [HttpPost]
        [AuthorizationMetadata("نمایش لیست انتصاب کاربر و گروه کاربر ها برای فرم ها", Enums_ActionType.GridSelect,  true)]
        public async Task<mdlResponse<List_SelectModel_RoleUsers>> ListRoleUsers([FromBody] List_ParametersModel_RoleUsers list_ParametersModel_RoleUsers)
        {
            return await RoleUsersServiceObj.ListRoleUsersAsync(list_ParametersModel_RoleUsers);
        }

        [HttpPost]
        [AuthorizationMetadata("نمایش نام انتصاب کاربر و گروه کاربر ها برای انتخابگرها", Enums_ActionType.ComboSelect,  true)]
        public async Task<mdlResponse<List_SelectModel_RoleUsers>> ListRoleUsersForComboBox([FromBody] List_ParametersModel_RoleUsers list_ParametersModel_RoleUsers)
        {
            return await RoleUsersServiceObj.ListRoleUsersForComboBoxAsync(list_ParametersModel_RoleUsers);
        }
        [HttpPost]
        [AuthorizationMetadata("ثبت انتصاب کاربر و گروه کاربر جدید", Enums_ActionType.Insert, true)]
        public async Task<mdlResponse<List_SelectModel_RoleUsers>> InsertRoleUsers([FromBody] Insert_ParametersModel_RoleUsers insert_ParametersModel_RoleUsers)
        {
            return await RoleUsersServiceObj.InsertRoleUsersAsync(insert_ParametersModel_RoleUsers);
        }
        [HttpPost]
        [AuthorizationMetadata("ویرایش انتصاب کاربر و گروه کاربر ", Enums_ActionType.Update,  true)]
        public async Task<mdlResponse<List_SelectModel_RoleUsers>> UpdateRoleUsers([FromBody] Insert_ParametersModel_RoleUsers insert_ParametersModel_RoleUsers)
        {
            return await RoleUsersServiceObj.UpdateRoleUsersAsync(insert_ParametersModel_RoleUsers);
        }
        [HttpPost]
        [AuthorizationMetadata("حذف انتصاب کاربر و گروه کاربر ", Enums_ActionType.Delete,  true)]
        public async Task<mdlResponse<List_SelectModel_RoleUsers>> DeleteRoleUsers([FromBody] mdlEntityMultiRecordID delete_ParametersModel_RoleUsers)
        {
            return await RoleUsersServiceObj.DeleteRoleUsersAsync(delete_ParametersModel_RoleUsers);
        }

    }
}
