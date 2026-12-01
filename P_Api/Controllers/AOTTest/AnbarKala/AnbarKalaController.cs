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
    public class AnbarKalaController : ControllerBase
    {
        private readonly RequestContext _request;

        public AnbarKalaController(RequestContext request)
        {
            _request = request;
            AnbarKalaServiceObj = new AnbarKalaService(_request);
        }

        AnbarKalaService AnbarKalaServiceObj;


        [HttpPost]
        [AuthorizationMetadata("گزارش لیست ارتباط انبار و کالا", Enums_ActionType.ViewReport)]
        public async Task<mdlResponse<ReportTokenModel>> ViewReportList(
            [FromBody] List_ParametersModel_AnbarKala list_ParametersModel_AnbarKala)
        {
            return await AnbarKalaServiceObj.SaveReportObjList(
                list_ParametersModel_AnbarKala);
        }


        [HttpPost]
        [AuthorizationMetadata("ویرایش گزارش لیست ارتباط انبار و کالا", Enums_ActionType.DesignReport)]
        public async Task<mdlResponse<ReportTokenModel>> DesignReportList(
            [FromBody] List_ParametersModel_AnbarKala list_ParametersModel_AnbarKala)
        {
            return await AnbarKalaServiceObj.SaveReportObjList(
                list_ParametersModel_AnbarKala);
        }


        [HttpPost]
        [AuthorizationMetadata("نمایش لیست ارتباط انبار و کالا ها برای فرم ها", Enums_ActionType.GridSelect, true)]
        public async Task<mdlResponse<List_SelectModel_AnbarKala>> ListAnbarKala(
            [FromBody] List_ParametersModel_AnbarKala list_ParametersModel_AnbarKala)
        {
            return await AnbarKalaServiceObj.ListAnbarKalaAsync(
                list_ParametersModel_AnbarKala);
        }


        [HttpPost]
        [AuthorizationMetadata("نمایش نام ارتباط انبار و کالا ها برای انتخابگرها", Enums_ActionType.ComboSelect, true)]
        public async Task<mdlResponse<List_SelectModel_AnbarKala>> ListAnbarKalaForComboBox(
            [FromBody] List_ParametersModel_AnbarKala list_ParametersModel_AnbarKala)
        {
            return await AnbarKalaServiceObj.ListAnbarKalaForComboBoxAsync(
                list_ParametersModel_AnbarKala);
        }


        [HttpPost]
        [AuthorizationMetadata("ثبت ارتباط انبار و کالا جدید", Enums_ActionType.Insert, true)]
        public async Task<mdlResponse<List_SelectModel_AnbarKala>> InsertAnbarKala(
            [FromBody] Insert_ParametersModel_AnbarKala insert_ParametersModel_AnbarKala)
        {
            return await AnbarKalaServiceObj.InsertAnbarKalaAsync(
                insert_ParametersModel_AnbarKala);
        }


        [HttpPost]
        [AuthorizationMetadata("ویرایش ارتباط انبار و کالا", Enums_ActionType.Update, true)]
        public async Task<mdlResponse<List_SelectModel_AnbarKala>> UpdateAnbarKala(
            [FromBody] Insert_ParametersModel_AnbarKala insert_ParametersModel_AnbarKala)
        {
            return await AnbarKalaServiceObj.UpdateAnbarKalaAsync(
                insert_ParametersModel_AnbarKala);
        }


        [HttpPost]
        [AuthorizationMetadata("حذف ارتباط انبار و کالا", Enums_ActionType.Delete, true)]
        public async Task<mdlResponse<List_SelectModel_AnbarKala>> DeleteAnbarKala(
            [FromBody] mdlEntityMultiRecordID delete_ParametersModel_Entity)
        {
            return await AnbarKalaServiceObj.DeleteAnbarKalaAsync(
                delete_ParametersModel_Entity);
        }


        
        [HttpPost]
        [AuthorizationMetadata("انتصاب انبار به کالا", Enums_ActionType.Insert, true)]
        public async Task<mdlResponse<List_SelectModel_AnbarKala>> InsertByAppendAnbar(
            [FromBody] mdlEntityAppend appendModel)
        {
            return await AnbarKalaServiceObj.InsertByAppendAnbar(
                appendModel);
        }


        [HttpPost]
        [AuthorizationMetadata("انتصاب کالا به انبار", Enums_ActionType.Insert, true)]
        public async Task<mdlResponse<List_SelectModel_AnbarKala>> InsertByAppendKala(
            [FromBody] mdlEntityAppend appendModel)
        {
            return await AnbarKalaServiceObj.InsertByAppendKala(
                appendModel);
        }


        [HttpPost]
        [AuthorizationMetadata("حذف انتساب از ارتباط انبار و کالا", Enums_ActionType.Insert, true)]
        public async Task<mdlResponse<List_SelectModel_AnbarKala>> DeleteByDisAppend(
            [FromBody] mdlEntityAppend appendModel)
        {
            return await AnbarKalaServiceObj.DeleteByDisAppend(
                appendModel);
        }






    }
}