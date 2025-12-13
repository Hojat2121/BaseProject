
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using P_Model;
using P_Service;

namespace P_Api.Controllers
{
    [Route("api/Security/[controller]/[action]")]
    [EnableCors("CorsPolicy")]
    [ApiController]

    public class RoleController : ControllerBase
    {

        private readonly RequestContext _request;
        public RoleController(RequestContext request)
        {
            _request = request;
            RoleServiceObj = new RoleService(request);
        }
        RoleService RoleServiceObj;


        [HttpPost]
        [AuthorizationMetadata("نمایش لیست گروه کاربری ها برای فرم ها", Enums_ActionType.GridSelect, true)]
        public async Task<mdlResponse<List_SelectModel_Role>> ListRole([FromBody] List_ParametersModel_Role list_ParametersModel_Role)
        {
            return await RoleServiceObj.ListRoleAsync(list_ParametersModel_Role);
        }

        [HttpPost]
        [AuthorizationMetadata("نمایش نام گروه کاربری ها برای انتخابگرها", Enums_ActionType.ComboSelect, true)]
        public async Task<mdlResponse<List_SelectModel_Role>> ListRoleForComboBox([FromBody] List_ParametersModel_Role list_ParametersModel_Role)
        {
            return await RoleServiceObj.ListRoleForComboBoxAsync(list_ParametersModel_Role);
        }

        [HttpPost]
        [AuthorizationMetadata("ثبت گروه کاربری جدید", Enums_ActionType.Insert, true)]
        public async Task<mdlResponse<List_SelectModel_Role>> InsertRole([FromBody] Insert_ParametersModel_Role insert_ParametersModel_Role)
        {
            return await RoleServiceObj.InsertRoleAsync(insert_ParametersModel_Role);
        }
        [HttpPost]
        [AuthorizationMetadata("ویرایش گروه کاربری", Enums_ActionType.Update, true)]
        public async Task<mdlResponse<List_SelectModel_Role>> UpdateRole([FromBody] Insert_ParametersModel_Role insert_ParametersModel_Role)
        {
            return await RoleServiceObj.UpdateRoleAsync(insert_ParametersModel_Role);
        }
        [HttpPost]
        [AuthorizationMetadata("حذف گروه کاربری", Enums_ActionType.Delete, true)]
        public async Task<mdlResponse<List_SelectModel_Role>> DeleteRole([FromBody] mdlEntityMultiRecordID delete_ParametersModel_Role)
        {
            return await RoleServiceObj.DeleteRoleAsync(delete_ParametersModel_Role);
        }

    }
}
