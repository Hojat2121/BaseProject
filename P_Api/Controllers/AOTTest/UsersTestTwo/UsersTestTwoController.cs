using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using P_Model;
using P_Model.SfnSystemModels;
using P_Service;

namespace ProjectApi.Controllers
{
    [Route("api/AOTTest/[controller]/[action]")]
    [EnableCors("CorsPolicy")]
    [ApiController]

    public class UsersTestTwoController : ControllerBase
    {
        private readonly RequestContext _request;

        public UsersTestTwoController(RequestContext request)
        {
            _request = request;
            UsersTestTwoServiceObj = new UsersTestTwoService(_request);
        }

        UsersTestTwoService UsersTestTwoServiceObj;


        [HttpPost]
        [AuthorizationMetadata("گزارش لیست ارتباط کاربران و تست دوم", Enums_ActionType.ViewReport)]
        public async Task<mdlResponse<ReportTokenModel>> ViewReportList(
            [FromBody] List_ParametersModel_UsersTestTwo list_ParametersModel_UsersTestTwo)
        {
            return await UsersTestTwoServiceObj.SaveReportObjList(
                list_ParametersModel_UsersTestTwo);
        }


        [HttpPost]
        [AuthorizationMetadata("ویرایش گزارش لیست ارتباط کاربران و تست دوم", Enums_ActionType.DesignReport)]
        public async Task<mdlResponse<ReportTokenModel>> DesignReportList(
            [FromBody] List_ParametersModel_UsersTestTwo list_ParametersModel_UsersTestTwo)
        {
            return await UsersTestTwoServiceObj.SaveReportObjList(
                list_ParametersModel_UsersTestTwo);
        }


        [HttpPost]
        [AuthorizationMetadata("نمایش لیست ارتباط کاربران و تست دوم ها برای فرم ها", Enums_ActionType.GridSelect, true)]
        public async Task<mdlResponse<List_SelectModel_UsersTestTwo>> ListUsersTestTwo(
            [FromBody] List_ParametersModel_UsersTestTwo list_ParametersModel_UsersTestTwo)
        {
            return await UsersTestTwoServiceObj.ListUsersTestTwoAsync(
                list_ParametersModel_UsersTestTwo);
        }


        [HttpPost]
        [AuthorizationMetadata("نمایش نام ارتباط کاربران و تست دوم ها برای انتخابگرها", Enums_ActionType.ComboSelect, true)]
        public async Task<mdlResponse<List_SelectModel_UsersTestTwo>> ListUsersTestTwoForComboBox(
            [FromBody] List_ParametersModel_UsersTestTwo list_ParametersModel_UsersTestTwo)
        {
            return await UsersTestTwoServiceObj.ListUsersTestTwoForComboBoxAsync(
                list_ParametersModel_UsersTestTwo);
        }


        [HttpPost]
        [AuthorizationMetadata("ثبت ارتباط کاربران و تست دوم جدید", Enums_ActionType.Insert, true)]
        public async Task<mdlResponse<List_SelectModel_UsersTestTwo>> InsertUsersTestTwo(
            [FromBody] Insert_ParametersModel_UsersTestTwo insert_ParametersModel_UsersTestTwo)
        {
            return await UsersTestTwoServiceObj.InsertUsersTestTwoAsync(
                insert_ParametersModel_UsersTestTwo);
        }


        [HttpPost]
        [AuthorizationMetadata("ویرایش ارتباط کاربران و تست دوم", Enums_ActionType.Update, true)]
        public async Task<mdlResponse<List_SelectModel_UsersTestTwo>> UpdateUsersTestTwo(
            [FromBody] Insert_ParametersModel_UsersTestTwo insert_ParametersModel_UsersTestTwo)
        {
            return await UsersTestTwoServiceObj.UpdateUsersTestTwoAsync(
                insert_ParametersModel_UsersTestTwo);
        }


        [HttpPost]
        [AuthorizationMetadata("حذف ارتباط کاربران و تست دوم", Enums_ActionType.Delete, true)]
        public async Task<mdlResponse<List_SelectModel_UsersTestTwo>> DeleteUsersTestTwo(
            [FromBody] mdlEntityMultiRecordID delete_ParametersModel_Entity)
        {
            return await UsersTestTwoServiceObj.DeleteUsersTestTwoAsync(
                delete_ParametersModel_Entity);
        }


        [HttpPost]
        [AuthorizationMetadata("انتصاب کاربر به تست دوم", Enums_ActionType.Insert, true)]
        public async Task<mdlResponse<List_SelectModel_UsersTestTwo>> InsertByAppendUsers(
    [FromBody] mdlEntityAppend appendModel)
        {
            return await UsersTestTwoServiceObj.InsertByAppendUsers(
                appendModel);
        }


        [HttpPost]
        [AuthorizationMetadata("ارتباط کاربران و تست دوم در لیست انتصاب", Enums_ActionType.Insert, true)]
        public async Task<mdlResponse<List_SelectModel_UsersTestTwo>> DeleteByDisAppend(
[FromBody] mdlEntityAppend appendModel)
        {
            return await UsersTestTwoServiceObj.DeleteByDisAppend(
                appendModel);
        }

    }
}