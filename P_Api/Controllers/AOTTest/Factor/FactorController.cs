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

    public class FactorController : ControllerBase
    {
        private readonly RequestContext _request;

        public FactorController(RequestContext request)
        {
            _request = request;
            FactorServiceObj = new FactorService(_request);
        }

        FactorService FactorServiceObj;


        [HttpPost]
        [AuthorizationMetadata("گزارش لیست فاکتور", Enums_ActionType.ViewReport)]
        public async Task<mdlResponse<ReportTokenModel>> ViewReportList(
            [FromBody] List_ParametersModel_Factor list_ParametersModel_Factor)
        {
            return await FactorServiceObj.SaveReportObjList(
                list_ParametersModel_Factor);
        }


        [HttpPost]
        [AuthorizationMetadata("ویرایش گزارش لیست فاکتور", Enums_ActionType.DesignReport)]
        public async Task<mdlResponse<ReportTokenModel>> DesignReportList(
            [FromBody] List_ParametersModel_Factor list_ParametersModel_Factor)
        {
            return await FactorServiceObj.SaveReportObjList(
                list_ParametersModel_Factor);
        }


        [HttpPost]
        [AuthorizationMetadata("نمایش لیست فاکتور ها برای فرم ها", Enums_ActionType.GridSelect, true)]
        public async Task<mdlResponse<List_SelectModel_Factor>> ListFactor(
            [FromBody] List_ParametersModel_Factor list_ParametersModel_Factor)
        {
            return await FactorServiceObj.ListFactorAsync(
                list_ParametersModel_Factor);
        }


        [HttpPost]
        [AuthorizationMetadata("نمایش نام فاکتور ها برای انتخابگرها", Enums_ActionType.ComboSelect, true)]
        public async Task<mdlResponse<List_SelectModel_Factor>> ListFactorForComboBox(
            [FromBody] List_ParametersModel_Factor list_ParametersModel_Factor)
        {
            return await FactorServiceObj.ListFactorForComboBoxAsync(
                list_ParametersModel_Factor);
        }


        [HttpPost]
        [AuthorizationMetadata("ثبت فاکتور جدید", Enums_ActionType.Insert, true)]
        public async Task<mdlResponse<List_SelectModel_Factor>> InsertFactor(
            [FromBody] Insert_ParametersModel_Factor insert_ParametersModel_Factor)
        {
            return await FactorServiceObj.InsertFactorAsync(
                insert_ParametersModel_Factor);
        }


        [HttpPost]
        [AuthorizationMetadata("ویرایش فاکتور", Enums_ActionType.Update, true)]
        public async Task<mdlResponse<List_SelectModel_Factor>> UpdateFactor(
            [FromBody] Insert_ParametersModel_Factor insert_ParametersModel_Factor)
        {
            return await FactorServiceObj.UpdateFactorAsync(
                insert_ParametersModel_Factor);
        }


        [HttpPost]
        [AuthorizationMetadata("حذف فاکتور", Enums_ActionType.Delete, true)]
        public async Task<mdlResponse<List_SelectModel_Factor>> DeleteFactor(
            [FromBody] mdlEntityMultiRecordID delete_ParametersModel_Entity)
        {
            return await FactorServiceObj.DeleteFactorAsync(
                delete_ParametersModel_Entity);
        }
    }
}