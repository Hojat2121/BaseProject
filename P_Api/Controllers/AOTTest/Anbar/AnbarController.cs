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
    public class AnbarController : ControllerBase
    {
        private readonly RequestContext _request;

        public AnbarController(RequestContext request)
        {
            _request = request;
            AnbarServiceObj = new AnbarService(_request);
        }

        AnbarService AnbarServiceObj;


        [HttpPost]
        [AuthorizationMetadata("گزارش لیست انبار", Enums_ActionType.ViewReport)]
        public async Task<mdlResponse<ReportTokenModel>> ViewReportList(
            [FromBody] List_ParametersModel_Anbar list_ParametersModel_Anbar)
        {
            return await AnbarServiceObj.SaveReportObjList(
                list_ParametersModel_Anbar);
        }


        [HttpPost]
        [AuthorizationMetadata("ویرایش گزارش لیست انبار", Enums_ActionType.DesignReport)]
        public async Task<mdlResponse<ReportTokenModel>> DesignReportList(
            [FromBody] List_ParametersModel_Anbar list_ParametersModel_Anbar)
        {
            return await AnbarServiceObj.SaveReportObjList(
                list_ParametersModel_Anbar);
        }


        [HttpPost]
        [AuthorizationMetadata("نمایش لیست انبار ها برای فرم ها", Enums_ActionType.GridSelect, true)]
        public async Task<mdlResponse<List_SelectModel_Anbar>> ListAnbar(
            [FromBody] List_ParametersModel_Anbar list_ParametersModel_Anbar)
        {
            return await AnbarServiceObj.ListAnbarAsync(
                list_ParametersModel_Anbar);
        }


        [HttpPost]
        [AuthorizationMetadata("نمایش نام انبار ها برای انتخابگرها", Enums_ActionType.ComboSelect, true)]
        public async Task<mdlResponse<List_SelectModel_Anbar>> ListAnbarForComboBox(
            [FromBody] List_ParametersModel_Anbar list_ParametersModel_Anbar)
        {
            return await AnbarServiceObj.ListAnbarForComboBoxAsync(
                list_ParametersModel_Anbar);
        }


        [HttpPost]
        [AuthorizationMetadata("ثبت انبار جدید", Enums_ActionType.Insert, true)]
        public async Task<mdlResponse<List_SelectModel_Anbar>> InsertAnbar(
            [FromBody] Insert_ParametersModel_Anbar insert_ParametersModel_Anbar)
        {
            return await AnbarServiceObj.InsertAnbarAsync(
                insert_ParametersModel_Anbar);
        }


        [HttpPost]
        [AuthorizationMetadata("ویرایش انبار", Enums_ActionType.Update, true)]
        public async Task<mdlResponse<List_SelectModel_Anbar>> UpdateAnbar(
            [FromBody] Insert_ParametersModel_Anbar insert_ParametersModel_Anbar)
        {
            return await AnbarServiceObj.UpdateAnbarAsync(
                insert_ParametersModel_Anbar);
        }


        [HttpPost]
        [AuthorizationMetadata("حذف انبار", Enums_ActionType.Delete, true)]
        public async Task<mdlResponse<List_SelectModel_Anbar>> DeleteAnbar(
            [FromBody] mdlEntityMultiRecordID delete_ParametersModel_Entity)
        {
            return await AnbarServiceObj.DeleteAnbarAsync(
                delete_ParametersModel_Entity);
        }


        

    }
}