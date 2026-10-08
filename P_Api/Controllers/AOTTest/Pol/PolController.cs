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

    public class PolController : ControllerBase
    {
        private readonly RequestContext _request;

        public PolController(RequestContext request)
        {
            _request = request;
            PolServiceObj = new PolService(_request);
        }

        PolService PolServiceObj;


        [HttpPost]
        [AuthorizationMetadata("گزارش لیست پل", Enums_ActionType.ViewReport)]
        public async Task<mdlResponse<ReportTokenModel>> ViewReportList(
            [FromBody] List_ParametersModel_Pol list_ParametersModel_Pol)
        {
            return await PolServiceObj.SaveReportObjList(
                list_ParametersModel_Pol);
        }


        [HttpPost]
        [AuthorizationMetadata("ویرایش گزارش لیست پل", Enums_ActionType.DesignReport)]
        public async Task<mdlResponse<ReportTokenModel>> DesignReportList(
            [FromBody] List_ParametersModel_Pol list_ParametersModel_Pol)
        {
            return await PolServiceObj.SaveReportObjList(
                list_ParametersModel_Pol);
        }


        [HttpPost]
        [AuthorizationMetadata("نمایش لیست پل ها برای فرم ها", Enums_ActionType.GridSelect, true)]
        public async Task<mdlResponse<List_SelectModel_Pol>> ListPol(
            [FromBody] List_ParametersModel_Pol list_ParametersModel_Pol)
        {
            return await PolServiceObj.ListPolAsync(
                list_ParametersModel_Pol);
        }


        [HttpPost]
        [AuthorizationMetadata("نمایش نام پل ها برای انتخابگرها", Enums_ActionType.ComboSelect, true)]
        public async Task<mdlResponse<List_SelectModel_Pol>> ListPolForComboBox(
            [FromBody] List_ParametersModel_Pol list_ParametersModel_Pol)
        {
            return await PolServiceObj.ListPolForComboBoxAsync(
                list_ParametersModel_Pol);
        }


        [HttpPost]
        [AuthorizationMetadata("ثبت پل جدید", Enums_ActionType.Insert, true)]
        public async Task<mdlResponse<List_SelectModel_Pol>> InsertPol(
            [FromBody] Insert_ParametersModel_Pol insert_ParametersModel_Pol)
        {
            return await PolServiceObj.InsertPolAsync(
                insert_ParametersModel_Pol);
        }


        [HttpPost]
        [AuthorizationMetadata("ویرایش پل", Enums_ActionType.Update, true)]
        public async Task<mdlResponse<List_SelectModel_Pol>> UpdatePol(
            [FromBody] Insert_ParametersModel_Pol insert_ParametersModel_Pol)
        {
            return await PolServiceObj.UpdatePolAsync(
                insert_ParametersModel_Pol);
        }


        [HttpPost]
        [AuthorizationMetadata("حذف پل", Enums_ActionType.Delete, true)]
        public async Task<mdlResponse<List_SelectModel_Pol>> DeletePol(
            [FromBody] mdlEntityMultiRecordID delete_ParametersModel_Entity)
        {
            return await PolServiceObj.DeletePolAsync(
                delete_ParametersModel_Entity);
        }
    }
}