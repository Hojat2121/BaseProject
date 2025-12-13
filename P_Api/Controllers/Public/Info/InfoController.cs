
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using P_Model;
using P_Model.SfnSystemModels;
using P_Service.Report.Info;

namespace ProjectApi.Controllers
{
    [Route("api/Security/[controller]/[action]")]
    [EnableCors("CorsPolicy")]
    [ApiController]

    public class InfoController : ControllerBase
    {
        private readonly RequestContext _request;
        public InfoController(RequestContext request)
        {
            _request = request;
            InfoServiceObj = new InfoService(_request);
        }
        InfoService InfoServiceObj;



        [HttpPost]
        [AuthorizationMetadata("گزارش لیست داده عمومی",  Enums_ActionType.ViewReport)]
        public async Task<mdlResponse<ReportTokenModel>> ViewReportList([FromBody] List_ParametersModel_Info list_ParametersModel_Info)
        {
            return await InfoServiceObj.SaveReportObjList(list_ParametersModel_Info);
        }

        [HttpPost]
        [AuthorizationMetadata("ویرایش گزارش لیست داده عمومی",  Enums_ActionType.DesignReport)]
        public async Task<mdlResponse<ReportTokenModel>> DesignReportList([FromBody] List_ParametersModel_Info list_ParametersModel_Info)
        {
            return await  InfoServiceObj.SaveReportObjList(list_ParametersModel_Info);
        }



        [HttpPost]
        [AuthorizationMetadata("نمایش لیست داده عمومی ها برای فرم ها", Enums_ActionType.GridSelect,  true)]
        public async Task<mdlResponse<List_SelectModel_Info>> ListInfo([FromBody] List_ParametersModel_Info list_ParametersModel_Info)
        {
            return await InfoServiceObj.ListInfoAsync(list_ParametersModel_Info);
        }

        [HttpPost]
        [AuthorizationMetadata("نمایش نام داده عمومی ها برای انتخابگرها", Enums_ActionType.ComboSelect,  true)]
        public async Task<mdlResponse<List_SelectModel_Info>> ListInfoForComboBox([FromBody] List_ParametersModel_Info list_ParametersModel_Info)
        {
            return await InfoServiceObj.ListInfoForComboBoxAsync(list_ParametersModel_Info);
        }
        [HttpPost]
        [AuthorizationMetadata("ثبت داده عمومی جدید", Enums_ActionType.Insert, true)]
        public async Task<mdlResponse<List_SelectModel_Info>> InsertInfo([FromBody] Insert_ParametersModel_Info insert_ParametersModel_Info)
        {
            return await InfoServiceObj.InsertInfoAsync(insert_ParametersModel_Info);
        }
        [HttpPost]
        [AuthorizationMetadata("ویرایش داده عمومی ", Enums_ActionType.Update,  true)]
        public async Task<mdlResponse<List_SelectModel_Info>> UpdateInfo([FromBody] Insert_ParametersModel_Info insert_ParametersModel_Info)
        {
            return await InfoServiceObj.UpdateInfoAsync(insert_ParametersModel_Info);
        }
        [HttpPost]
        [AuthorizationMetadata("حذف داده عمومی ", Enums_ActionType.Delete,  true)]
        public async Task<mdlResponse<List_SelectModel_Info>> DeleteInfo([FromBody] mdlEntityMultiRecordID delete_ParametersModel_Entity)
        {
            return await InfoServiceObj.DeleteInfoAsync(delete_ParametersModel_Entity);
        }

    }
}
