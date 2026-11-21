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

    public class LastTestController : ControllerBase
    {
        private readonly RequestContext _request;

        public LastTestController(RequestContext request)
        {
            _request = request;
            LastTestServiceObj = new LastTestService(_request);
        }

        LastTestService LastTestServiceObj;


        [HttpPost]
        [AuthorizationMetadata("گزارش لیست تست آخر", Enums_ActionType.ViewReport)]
        public async Task<mdlResponse<ReportTokenModel>> ViewReportList(
            [FromBody] List_ParametersModel_LastTest list_ParametersModel_LastTest)
        {
            return await LastTestServiceObj.SaveReportObjList(
                list_ParametersModel_LastTest);
        }


        [HttpPost]
        [AuthorizationMetadata("ویرایش گزارش لیست تست آخر", Enums_ActionType.DesignReport)]
        public async Task<mdlResponse<ReportTokenModel>> DesignReportList(
            [FromBody] List_ParametersModel_LastTest list_ParametersModel_LastTest)
        {
            return await LastTestServiceObj.SaveReportObjList(
                list_ParametersModel_LastTest);
        }


        [HttpPost]
        [AuthorizationMetadata("نمایش لیست تست آخر ها برای فرم ها", Enums_ActionType.GridSelect, true)]
        public async Task<mdlResponse<List_SelectModel_LastTest>> ListLastTest(
            [FromBody] List_ParametersModel_LastTest list_ParametersModel_LastTest)
        {
            return await LastTestServiceObj.ListLastTestAsync(
                list_ParametersModel_LastTest);
        }


        [HttpPost]
        [AuthorizationMetadata("نمایش نام تست آخر ها برای انتخابگرها", Enums_ActionType.ComboSelect, true)]
        public async Task<mdlResponse<List_SelectModel_LastTest>> ListLastTestForComboBox(
            [FromBody] List_ParametersModel_LastTest list_ParametersModel_LastTest)
        {
            return await LastTestServiceObj.ListLastTestForComboBoxAsync(
                list_ParametersModel_LastTest);
        }


        [HttpPost]
        [AuthorizationMetadata("ثبت تست آخر جدید", Enums_ActionType.Insert, true)]
        public async Task<mdlResponse<List_SelectModel_LastTest>> InsertLastTest(
            [FromBody] Insert_ParametersModel_LastTest insert_ParametersModel_LastTest)
        {
            return await LastTestServiceObj.InsertLastTestAsync(
                insert_ParametersModel_LastTest);
        }


        [HttpPost]
        [AuthorizationMetadata("ویرایش تست آخر", Enums_ActionType.Update, true)]
        public async Task<mdlResponse<List_SelectModel_LastTest>> UpdateLastTest(
            [FromBody] Insert_ParametersModel_LastTest insert_ParametersModel_LastTest)
        {
            return await LastTestServiceObj.UpdateLastTestAsync(
                insert_ParametersModel_LastTest);
        }


        [HttpPost]
        [AuthorizationMetadata("حذف تست آخر", Enums_ActionType.Delete, true)]
        public async Task<mdlResponse<List_SelectModel_LastTest>> DeleteLastTest(
            [FromBody] mdlEntityMultiRecordID delete_ParametersModel_Entity)
        {
            return await LastTestServiceObj.DeleteLastTestAsync(
                delete_ParametersModel_Entity);
        }
    }
}