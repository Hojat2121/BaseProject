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

    public class SandaliController : ControllerBase
    {
        private readonly RequestContext _request;

        public SandaliController(RequestContext request)
        {
            _request = request;
            SandaliServiceObj = new SandaliService(_request);
        }

        SandaliService SandaliServiceObj;


        [HttpPost]
        [AuthorizationMetadata("گزارش لیست صندلی", Enums_ActionType.ViewReport)]
        public async Task<mdlResponse<ReportTokenModel>> ViewReportList(
            [FromBody] List_ParametersModel_Sandali list_ParametersModel_Sandali)
        {
            return await SandaliServiceObj.SaveReportObjList(
                list_ParametersModel_Sandali);
        }


        [HttpPost]
        [AuthorizationMetadata("ویرایش گزارش لیست صندلی", Enums_ActionType.DesignReport)]
        public async Task<mdlResponse<ReportTokenModel>> DesignReportList(
            [FromBody] List_ParametersModel_Sandali list_ParametersModel_Sandali)
        {
            return await SandaliServiceObj.SaveReportObjList(
                list_ParametersModel_Sandali);
        }


        [HttpPost]
        [AuthorizationMetadata("نمایش لیست صندلی ها برای فرم ها", Enums_ActionType.GridSelect, true)]
        public async Task<mdlResponse<List_SelectModel_Sandali>> ListSandali(
            [FromBody] List_ParametersModel_Sandali list_ParametersModel_Sandali)
        {
            return await SandaliServiceObj.ListSandaliAsync(
                list_ParametersModel_Sandali);
        }


        [HttpPost]
        [AuthorizationMetadata("نمایش نام صندلی ها برای انتخابگرها", Enums_ActionType.ComboSelect, true)]
        public async Task<mdlResponse<List_SelectModel_Sandali>> ListSandaliForComboBox(
            [FromBody] List_ParametersModel_Sandali list_ParametersModel_Sandali)
        {
            return await SandaliServiceObj.ListSandaliForComboBoxAsync(
                list_ParametersModel_Sandali);
        }


        [HttpPost]
        [AuthorizationMetadata("ثبت صندلی جدید", Enums_ActionType.Insert, true)]
        public async Task<mdlResponse<List_SelectModel_Sandali>> InsertSandali(
            [FromBody] Insert_ParametersModel_Sandali insert_ParametersModel_Sandali)
        {
            return await SandaliServiceObj.InsertSandaliAsync(
                insert_ParametersModel_Sandali);
        }


        [HttpPost]
        [AuthorizationMetadata("ویرایش صندلی", Enums_ActionType.Update, true)]
        public async Task<mdlResponse<List_SelectModel_Sandali>> UpdateSandali(
            [FromBody] Insert_ParametersModel_Sandali insert_ParametersModel_Sandali)
        {
            return await SandaliServiceObj.UpdateSandaliAsync(
                insert_ParametersModel_Sandali);
        }


        [HttpPost]
        [AuthorizationMetadata("حذف صندلی", Enums_ActionType.Delete, true)]
        public async Task<mdlResponse<List_SelectModel_Sandali>> DeleteSandali(
            [FromBody] mdlEntityMultiRecordID delete_ParametersModel_Entity)
        {
            return await SandaliServiceObj.DeleteSandaliAsync(
                delete_ParametersModel_Entity);
        }
    }
}