using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using P_Model;
using P_Model.SfnSystemModels;
using P_Service;

namespace ProjectApi.Controllers
{
    [Route("api/Security/[controller]/[action]")]
    [EnableCors("CorsPolicy")]
    [ApiController]
    public class SettingController : ControllerBase
    {
        private readonly RequestContext _request;

        public SettingController(RequestContext request)
        {
            _request = request;
            SettingServiceObj = new SettingService(_request);
        }

        SettingService SettingServiceObj;


        [HttpPost]
        [AuthorizationMetadata("گزارش لیست تنظیمات", Enums_ActionType.ViewReport)]
        public async Task<mdlResponse<ReportTokenModel>> ViewReportList(
            [FromBody] List_ParametersModel_Setting list_ParametersModel_Setting)
        {
            return await SettingServiceObj.SaveReportObjList(
                list_ParametersModel_Setting);
        }


        [HttpPost]
        [AuthorizationMetadata("ویرایش گزارش لیست تنظیمات", Enums_ActionType.DesignReport)]
        public async Task<mdlResponse<ReportTokenModel>> DesignReportList(
            [FromBody] List_ParametersModel_Setting list_ParametersModel_Setting)
        {
            return await SettingServiceObj.SaveReportObjList(
                list_ParametersModel_Setting);
        }


        [HttpPost]
        [AuthorizationMetadata("نمایش لیست تنظیمات ها برای فرم ها", Enums_ActionType.GridSelect, true)]
        public async Task<mdlResponse<List_SelectModel_Setting>> ListSetting(
            [FromBody] List_ParametersModel_Setting list_ParametersModel_Setting)
        {
            return await SettingServiceObj.ListSettingAsync(
                list_ParametersModel_Setting);
        }


        [HttpPost]
        [AuthorizationMetadata("نمایش نام تنظیمات ها برای انتخابگرها", Enums_ActionType.ComboSelect, true)]
        public async Task<mdlResponse<List_SelectModel_Setting>> ListSettingForComboBox(
            [FromBody] List_ParametersModel_Setting list_ParametersModel_Setting)
        {
            return await SettingServiceObj.ListSettingForComboBoxAsync(
                list_ParametersModel_Setting);
        }


        [HttpPost]
        [AuthorizationMetadata("ثبت تنظیمات جدید", Enums_ActionType.Insert, true)]
        public async Task<mdlResponse<List_SelectModel_Setting>> InsertSetting(
            [FromBody] Insert_ParametersModel_Setting insert_ParametersModel_Setting)
        {
            return await SettingServiceObj.InsertSettingAsync(
                insert_ParametersModel_Setting);
        }


        [HttpPost]
        [AuthorizationMetadata("ویرایش تنظیمات", Enums_ActionType.Update, true)]
        public async Task<mdlResponse<List_SelectModel_Setting>> UpdateSetting(
            [FromBody] Insert_ParametersModel_Setting insert_ParametersModel_Setting)
        {
            return await SettingServiceObj.UpdateSettingAsync(
                insert_ParametersModel_Setting);
        }


        [HttpPost]
        [AuthorizationMetadata("حذف تنظیمات", Enums_ActionType.Delete, true)]
        public async Task<mdlResponse<List_SelectModel_Setting>> DeleteSetting(
            [FromBody] mdlEntityMultiRecordID delete_ParametersModel_Entity)
        {
            return await SettingServiceObj.DeleteSettingAsync(
                delete_ParametersModel_Entity);
        }


        

    }
}