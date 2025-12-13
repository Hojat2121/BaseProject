
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using P_Model;
using P_Model.SfnSystemModels;
using P_Service.Report.Entity;

namespace ProjectApi.Controllers
{
    [Route("api/AOT/[controller]/[action]")]
    [EnableCors("CorsPolicy")]
    [ApiController]

    public class EntityController : ControllerBase
    {
        private readonly RequestContext _request;
        public EntityController(RequestContext request)
        {
            _request = request;
            EntityServiceObj = new EntityService(_request);
        }
        EntityService EntityServiceObj;



        [HttpPost]
        [AuthorizationMetadata("گزارش لیست موجودیت",  Enums_ActionType.ViewReport)]
        public async Task<mdlResponse<ReportTokenModel>> ViewReportList([FromBody] List_ParametersModel_Entity list_ParametersModel_Entity)
        {
            return await EntityServiceObj.SaveReportObjList(list_ParametersModel_Entity);
        }

        [HttpPost]
        [AuthorizationMetadata("ویرایش گزارش لیست موجودیت",  Enums_ActionType.DesignReport)]
        public async Task<mdlResponse<ReportTokenModel>> DesignReportList([FromBody] List_ParametersModel_Entity list_ParametersModel_Entity)
        {
            return await  EntityServiceObj.SaveReportObjList(list_ParametersModel_Entity);
        }



        [HttpPost]
        [AuthorizationMetadata("نمایش لیست موجودیت ها برای فرم ها", Enums_ActionType.GridSelect,  true)]
        public async Task<mdlResponse<List_SelectModel_Entity>> ListEntity([FromBody] List_ParametersModel_Entity list_ParametersModel_Entity)
        {
            return await EntityServiceObj.ListEntityAsync(list_ParametersModel_Entity);
        }

        [HttpPost]
        [AuthorizationMetadata("نمایش نام موجودیت ها برای انتخابگرها", Enums_ActionType.ComboSelect,  true)]
        public async Task<mdlResponse<List_SelectModel_Entity>> ListEntityForComboBox([FromBody] List_ParametersModel_Entity list_ParametersModel_Entity)
        {
            return await EntityServiceObj.ListEntityForComboBoxAsync(list_ParametersModel_Entity);
        }
        [HttpPost]
        [AuthorizationMetadata("ثبت موجودیت جدید", Enums_ActionType.Insert, true)]
        public async Task<mdlResponse<List_SelectModel_Entity>> InsertEntity([FromBody] Insert_ParametersModel_Entity insert_ParametersModel_Entity)
        {
            return await EntityServiceObj.InsertEntityAsync(insert_ParametersModel_Entity);
        }
        [HttpPost]
        [AuthorizationMetadata("ویرایش موجودیت ", Enums_ActionType.Update,  true)]
        public async Task<mdlResponse<List_SelectModel_Entity>> UpdateEntity([FromBody] Insert_ParametersModel_Entity insert_ParametersModel_Entity)
        {
            return await EntityServiceObj.UpdateEntityAsync(insert_ParametersModel_Entity);
        }
        [HttpPost]
        [AuthorizationMetadata("حذف موجودیت ", Enums_ActionType.Delete,  true)]
        public async Task<mdlResponse<List_SelectModel_Entity>> DeleteEntity([FromBody] mdlEntityMultiRecordID delete_ParametersModel_Entity)
        {
            return await EntityServiceObj.DeleteEntityAsync(delete_ParametersModel_Entity);
        }

    }
}
