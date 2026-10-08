using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Cors;
using P_Model;

using P_Service; //.Public.InfoType;


namespace ProjectApi.Controllers
{
    [Route("api/Public/[controller]/[action]")]
    [EnableCors("CorsPolicy")]
    [ApiController]

    public class InfoTypeController : ControllerBase
    {
        private readonly RequestContext _request;
        public InfoTypeController(RequestContext request)
        {
            _request = request;
        }

        //[HttpPost]
        //[AuthorizationMetadata("گزارش لیست انواع داده های عمومی ها", Enums_ActionType.ViewReport)]
        //public async Task<mdlResponse<List_SelectModel_InfoType>> ViewReportListInfoTypeAsync([FromBody]List_ParametersModel_InfoType list_ParametersModel_InfoType)
        //{
        //    return await new InfoTypeService(_request).SaveListInfoTypeAsyncInDB(list_ParametersModel_InfoType, Enums_ReportPageType.View);
        //}

        //[HttpPost]
        //[AuthorizationMetadata("ویرایش گزارش لیست انواع داده های عمومی ها", Enums_ActionType.DesignReport)]
        //public async Task<mdlResponse<List_SelectModel_InfoType>> DesignReportListInfoTypeAsync([FromBody]List_ParametersModel_InfoType list_ParametersModel_InfoType)
        //{
        //    return await new InfoTypeService(_request).SaveListInfoTypeAsyncInDB(list_ParametersModel_InfoType, Enums_ReportPageType.Design);
        //}

        [HttpPost]
        [AuthorizationMetadata("نمایش لیست انواع داده های عمومی ها برای فرم ها", Enums_ActionType.GridSelect)]
        public async Task<mdlResponse<List_SelectModel_InfoType>> ListInfoTypeAsync([FromBody]List_ParametersModel_InfoType list_ParametersModel_InfoType)
        {
            return await new InfoTypeService(_request).ListInfoTypeAsync(list_ParametersModel_InfoType);
        }

        [HttpPost]
        [AuthorizationMetadata("نمایش نام انواع داده های عمومی ها برای انتخابگرها", Enums_ActionType.ComboSelect)]
        public async Task<mdlResponse<List_SelectModel_InfoType>> ListInfoTypeForComboBoxAsync([FromBody]List_ParametersModel_InfoType list_ParametersModel_InfoType)
        {
            return await new InfoTypeService(_request).ListInfoTypeForComboBoxAsync(list_ParametersModel_InfoType);
        }
        [HttpPost]
        [AuthorizationMetadata("ثبت انواع داده های عمومی جدید", Enums_ActionType.Insert)]
        public async Task<mdlResponse<List_SelectModel_InfoType>> InsertInfoTypeAsync([FromBody]Insert_ParametersModel_InfoType insert_ParametersModel_InfoType)
        {
            return await new InfoTypeService(_request).InsertInfoTypeAsync(insert_ParametersModel_InfoType);
        }
        [HttpPost]
        [AuthorizationMetadata("ویرایش انواع داده های عمومی ", Enums_ActionType.Update)]
        public async Task<mdlResponse<List_SelectModel_InfoType>> UpdateInfoTypeAsync([FromBody]Update_ParametersModel_InfoType update_ParametersModel_InfoType)
        {
            return await new InfoTypeService(_request).UpdateInfoTypeAsync(update_ParametersModel_InfoType);
        }
        [HttpPost]
        [AuthorizationMetadata("حذف انواع داده های عمومی ", Enums_ActionType.Delete)]
        public async Task<mdlResponse<List_SelectModel_InfoType>> DeleteInfoTypeAsync([FromBody]mdlEntityMultiRecordID Delete_ParametersModel_InfoType)
        {
            return await new InfoTypeService(_request).DeleteInfoTypeAsync(Delete_ParametersModel_InfoType);
        }

    }
}
