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

    public class MizController : ControllerBase
    {
        private readonly RequestContext _request;

        public MizController(RequestContext request)
        {
            _request = request;
            MizServiceObj = new MizService(_request);
        }

        MizService MizServiceObj;


        [HttpPost]
        [AuthorizationMetadata("گزارش لیست میز", Enums_ActionType.ViewReport)]
        public async Task<mdlResponse<ReportTokenModel>> ViewReportList(
            [FromBody] List_ParametersModel_Miz list_ParametersModel_Miz)
        {
            return await MizServiceObj.SaveReportObjList(
                list_ParametersModel_Miz);
        }


        [HttpPost]
        [AuthorizationMetadata("ویرایش گزارش لیست میز", Enums_ActionType.DesignReport)]
        public async Task<mdlResponse<ReportTokenModel>> DesignReportList(
            [FromBody] List_ParametersModel_Miz list_ParametersModel_Miz)
        {
            return await MizServiceObj.SaveReportObjList(
                list_ParametersModel_Miz);
        }


        [HttpPost]
        [AuthorizationMetadata("نمایش لیست میز ها برای فرم ها", Enums_ActionType.GridSelect, true)]
        public async Task<mdlResponse<List_SelectModel_Miz>> ListMiz(
            [FromBody] List_ParametersModel_Miz list_ParametersModel_Miz)
        {
            return await MizServiceObj.ListMizAsync(
                list_ParametersModel_Miz);
        }


        [HttpPost]
        [AuthorizationMetadata("نمایش نام میز ها برای انتخابگرها", Enums_ActionType.ComboSelect, true)]
        public async Task<mdlResponse<List_SelectModel_Miz>> ListMizForComboBox(
            [FromBody] List_ParametersModel_Miz list_ParametersModel_Miz)
        {
            return await MizServiceObj.ListMizForComboBoxAsync(
                list_ParametersModel_Miz);
        }


        [HttpPost]
        [AuthorizationMetadata("ثبت میز جدید", Enums_ActionType.Insert, true)]
        public async Task<mdlResponse<List_SelectModel_Miz>> InsertMiz(
            [FromBody] Insert_ParametersModel_Miz insert_ParametersModel_Miz)
        {
            return await MizServiceObj.InsertMizAsync(
                insert_ParametersModel_Miz);
        }


        [HttpPost]
        [AuthorizationMetadata("ویرایش میز", Enums_ActionType.Update, true)]
        public async Task<mdlResponse<List_SelectModel_Miz>> UpdateMiz(
            [FromBody] Insert_ParametersModel_Miz insert_ParametersModel_Miz)
        {
            return await MizServiceObj.UpdateMizAsync(
                insert_ParametersModel_Miz);
        }


        [HttpPost]
        [AuthorizationMetadata("حذف میز", Enums_ActionType.Delete, true)]
        public async Task<mdlResponse<List_SelectModel_Miz>> DeleteMiz(
            [FromBody] mdlEntityMultiRecordID delete_ParametersModel_Entity)
        {
            return await MizServiceObj.DeleteMizAsync(
                delete_ParametersModel_Entity);
        }
    }
}