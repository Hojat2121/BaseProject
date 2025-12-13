
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using P_Model;
using P_Service;

namespace P_Api
{
    [Route("api/Security/[controller]/[action]")]
    [EnableCors("CorsPolicy")]
    [ApiController]

    public class UsersController : ControllerBase
    {
        private readonly RequestContext _request;
        public UsersController(RequestContext request)
        {
            _request = request;
            UsersServiceObj = new UsersService(_request);
        }
        UsersService UsersServiceObj;



        [HttpPost]
        [AuthorizationMetadata("گزارش لیست کاربر",  Enums_ActionType.ViewReport)]
        public async Task<mdlResponse<ReportTokenModel>> ViewReportList([FromBody] List_ParametersModel_Users list_ParametersModel_Users)
        {
            return await UsersServiceObj.SaveReportObjList(list_ParametersModel_Users);
        }

        [HttpPost]
        [AuthorizationMetadata("ویرایش گزارش لیست کاربر",  Enums_ActionType.DesignReport)]
        public async Task<mdlResponse<ReportTokenModel>> DesignReportList([FromBody] List_ParametersModel_Users list_ParametersModel_Users)
        {
            return await  UsersServiceObj.SaveReportObjList(list_ParametersModel_Users);
        }



        [HttpPost]
        [AuthorizationMetadata("نمایش لیست کاربر ها برای فرم ها", Enums_ActionType.GridSelect,  true)]
        public async Task<mdlResponse<List_SelectModel_Users>> ListUsers([FromBody] List_ParametersModel_Users list_ParametersModel_Users)
        {
            return await UsersServiceObj.ListUsersAsync(list_ParametersModel_Users);
        }

        [HttpPost]
        [AuthorizationMetadata("نمایش نام کاربر ها برای انتخابگرها", Enums_ActionType.ComboSelect,  true)]
        public async Task<mdlResponse<List_SelectModel_Users>> ListUsersForComboBox([FromBody] List_ParametersModel_Users list_ParametersModel_Users)
        {
            return await UsersServiceObj.ListUsersForComboBoxAsync(list_ParametersModel_Users);
        }
        [HttpPost]
        [AuthorizationMetadata("ثبت کاربر جدید", Enums_ActionType.Insert, true)]
        public async Task<mdlResponse<List_SelectModel_Users>> InsertUsers([FromBody] Insert_ParametersModel_Users insert_ParametersModel_Users)
        {

            var response = new mdlResponse<List_SelectModel_Users>();

            if (!ModelState.IsValid)
            {
                response.ResultTypeCode = -1;
                response.ResultMessageList.Add("خطا در انجام عملیات");

                foreach (var item in ModelState.Where(x => x.Value.Errors.Count > 0))
                {
                    foreach (var error in item.Value.Errors)
                    {
                        response.ResultMessageList.Add(error.ErrorMessage); // ⚡ اینجا پیام فارسی استفاده می‌شود
                    }
                }

                return response;
            }

            return await UsersServiceObj.InsertUsersAsync(insert_ParametersModel_Users);
        }
        [HttpPost]
        [AuthorizationMetadata("ویرایش کاربر ", Enums_ActionType.Update,  true)]
        public async Task<mdlResponse<List_SelectModel_Users>> UpdateUsers([FromBody] Insert_ParametersModel_Users insert_ParametersModel_Users)
        {
            return await UsersServiceObj.UpdateUsersAsync(insert_ParametersModel_Users);
        }
        [HttpPost]
        [AuthorizationMetadata("حذف کاربر ", Enums_ActionType.Delete,  true)]
        public async Task<mdlResponse<List_SelectModel_Users>> DeleteUsers([FromBody] mdlEntityMultiRecordID delete_ParametersModel_Entity)
        {
            return await UsersServiceObj.DeleteUsersAsync(delete_ParametersModel_Entity);
        }

    }
}
