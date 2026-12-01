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

    public class TestTwoController : ControllerBase
    {
        private readonly RequestContext _request;

        public TestTwoController(RequestContext request)
        {
            _request = request;
            TestTwoServiceObj = new TestTwoService(_request);
        }

        TestTwoService TestTwoServiceObj;


        [HttpPost]
        [AuthorizationMetadata("گزارش لیست تست دوم", Enums_ActionType.ViewReport)]
        public async Task<mdlResponse<ReportTokenModel>> ViewReportList(
            [FromBody] List_ParametersModel_TestTwo list_ParametersModel_TestTwo)
        {
            return await TestTwoServiceObj.SaveReportObjList(
                list_ParametersModel_TestTwo);
        }


        [HttpPost]
        [AuthorizationMetadata("ویرایش گزارش لیست تست دوم", Enums_ActionType.DesignReport)]
        public async Task<mdlResponse<ReportTokenModel>> DesignReportList(
            [FromBody] List_ParametersModel_TestTwo list_ParametersModel_TestTwo)
        {
            return await TestTwoServiceObj.SaveReportObjList(
                list_ParametersModel_TestTwo);
        }


        [HttpPost]
        [AuthorizationMetadata("نمایش لیست تست دوم ها برای فرم ها", Enums_ActionType.GridSelect, true)]
        public async Task<mdlResponse<List_SelectModel_TestTwo>> ListTestTwo(
            [FromBody] List_ParametersModel_TestTwo list_ParametersModel_TestTwo)
        {
            return await TestTwoServiceObj.ListTestTwoAsync(
                list_ParametersModel_TestTwo);
        }


        [HttpPost]
        [AuthorizationMetadata("نمایش نام تست دوم ها برای انتخابگرها", Enums_ActionType.ComboSelect, true)]
        public async Task<mdlResponse<List_SelectModel_TestTwo>> ListTestTwoForComboBox(
            [FromBody] List_ParametersModel_TestTwo list_ParametersModel_TestTwo)
        {
            return await TestTwoServiceObj.ListTestTwoForComboBoxAsync(
                list_ParametersModel_TestTwo);
        }


        [HttpPost]
        [AuthorizationMetadata("ثبت تست دوم جدید", Enums_ActionType.Insert, true)]
        public async Task<mdlResponse<List_SelectModel_TestTwo>> InsertTestTwo(
            [FromBody] Insert_ParametersModel_TestTwo insert_ParametersModel_TestTwo)
        {
            return await TestTwoServiceObj.InsertTestTwoAsync(
                insert_ParametersModel_TestTwo);
        }


        [HttpPost]
        [AuthorizationMetadata("ویرایش تست دوم", Enums_ActionType.Update, true)]
        public async Task<mdlResponse<List_SelectModel_TestTwo>> UpdateTestTwo(
            [FromBody] Insert_ParametersModel_TestTwo insert_ParametersModel_TestTwo)
        {
            return await TestTwoServiceObj.UpdateTestTwoAsync(
                insert_ParametersModel_TestTwo);
        }


        [HttpPost]
        [AuthorizationMetadata("حذف تست دوم", Enums_ActionType.Delete, true)]
        public async Task<mdlResponse<List_SelectModel_TestTwo>> DeleteTestTwo(
            [FromBody] mdlEntityMultiRecordID delete_ParametersModel_Entity)
        {
            return await TestTwoServiceObj.DeleteTestTwoAsync(
                delete_ParametersModel_Entity);
        }
    }
}