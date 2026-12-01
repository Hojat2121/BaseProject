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
    public class KalaController : ControllerBase
    {
        private readonly RequestContext _request;

        public KalaController(RequestContext request)
        {
            _request = request;
            KalaServiceObj = new KalaService(_request);
        }

        KalaService KalaServiceObj;


        [HttpPost]
        [AuthorizationMetadata("گزارش لیست کالا", Enums_ActionType.ViewReport)]
        public async Task<mdlResponse<ReportTokenModel>> ViewReportList(
            [FromBody] List_ParametersModel_Kala list_ParametersModel_Kala)
        {
            return await KalaServiceObj.SaveReportObjList(
                list_ParametersModel_Kala);
        }


        [HttpPost]
        [AuthorizationMetadata("ویرایش گزارش لیست کالا", Enums_ActionType.DesignReport)]
        public async Task<mdlResponse<ReportTokenModel>> DesignReportList(
            [FromBody] List_ParametersModel_Kala list_ParametersModel_Kala)
        {
            return await KalaServiceObj.SaveReportObjList(
                list_ParametersModel_Kala);
        }


        [HttpPost]
        [AuthorizationMetadata("نمایش لیست کالا ها برای فرم ها", Enums_ActionType.GridSelect, true)]
        public async Task<mdlResponse<List_SelectModel_Kala>> ListKala(
            [FromBody] List_ParametersModel_Kala list_ParametersModel_Kala)
        {
            return await KalaServiceObj.ListKalaAsync(
                list_ParametersModel_Kala);
        }


        [HttpPost]
        [AuthorizationMetadata("نمایش نام کالا ها برای انتخابگرها", Enums_ActionType.ComboSelect, true)]
        public async Task<mdlResponse<List_SelectModel_Kala>> ListKalaForComboBox(
            [FromBody] List_ParametersModel_Kala list_ParametersModel_Kala)
        {
            return await KalaServiceObj.ListKalaForComboBoxAsync(
                list_ParametersModel_Kala);
        }


        [HttpPost]
        [AuthorizationMetadata("ثبت کالا جدید", Enums_ActionType.Insert, true)]
        public async Task<mdlResponse<List_SelectModel_Kala>> InsertKala(
            [FromBody] Insert_ParametersModel_Kala insert_ParametersModel_Kala)
        {
            return await KalaServiceObj.InsertKalaAsync(
                insert_ParametersModel_Kala);
        }


        [HttpPost]
        [AuthorizationMetadata("ویرایش کالا", Enums_ActionType.Update, true)]
        public async Task<mdlResponse<List_SelectModel_Kala>> UpdateKala(
            [FromBody] Insert_ParametersModel_Kala insert_ParametersModel_Kala)
        {
            return await KalaServiceObj.UpdateKalaAsync(
                insert_ParametersModel_Kala);
        }


        [HttpPost]
        [AuthorizationMetadata("حذف کالا", Enums_ActionType.Delete, true)]
        public async Task<mdlResponse<List_SelectModel_Kala>> DeleteKala(
            [FromBody] mdlEntityMultiRecordID delete_ParametersModel_Entity)
        {
            return await KalaServiceObj.DeleteKalaAsync(
                delete_ParametersModel_Entity);
        }


        

    }
}