
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using P_Model;
using P_Model.SfnSystemModels;
using P_Service.Report.EntityField;

namespace ProjectApi.Controllers
{
    [Route("api/AOT/[controller]/[action]")]
    [EnableCors("CorsPolicy")]
    [ApiController]

    public class EntityFieldController : ControllerBase
    {
        private readonly RequestContext _request;
        public EntityFieldController(RequestContext request)
        {
            _request = request;
            EntityFieldServiceObj = new EntityFieldService(_request);
        }
        EntityFieldService EntityFieldServiceObj;



        [HttpPost]
        [AuthorizationMetadata("گزارش لیست موجودیت",  Enums_ActionType.ViewReport)]
        public async Task<mdlResponse<ReportTokenModel>> ViewReportList([FromBody] List_ParametersModel_EntityField list_ParametersModel_EntityField)
        {
            return await EntityFieldServiceObj.SaveReportObjList(list_ParametersModel_EntityField);
        }

        [HttpPost]
        [AuthorizationMetadata("ویرایش گزارش لیست موجودیت",  Enums_ActionType.DesignReport)]
        public async Task<mdlResponse<ReportTokenModel>> DesignReportList([FromBody] List_ParametersModel_EntityField list_ParametersModel_EntityField)
        {
            return await  EntityFieldServiceObj.SaveReportObjList(list_ParametersModel_EntityField);
        }



        [HttpPost]
        [AuthorizationMetadata("نمایش لیست فیلد ها برای فرم ها", Enums_ActionType.GridSelect,  true)]
        public async Task<mdlResponse<List_SelectModel_EntityField>> ListEntityField([FromBody] List_ParametersModel_EntityField list_ParametersModel_EntityField)
        {
            return await EntityFieldServiceObj.ListEntityFieldAsync(list_ParametersModel_EntityField);
        }

        [HttpPost]
        [AuthorizationMetadata("نمایش نام فیلد ها برای انتخابگرها", Enums_ActionType.ComboSelect,  true)]
        public async Task<mdlResponse<List_SelectModel_EntityField>> ListEntityFieldForComboBox([FromBody] List_ParametersModel_EntityField list_ParametersModel_EntityField)
        {
            return await EntityFieldServiceObj.ListEntityFieldForComboBoxAsync(list_ParametersModel_EntityField);
        }
        [HttpPost]
        [AuthorizationMetadata("ثبت فیلد جدید", Enums_ActionType.Insert, true)]
        public async Task<mdlResponse<List_SelectModel_EntityField>> InsertEntityField([FromBody] Insert_ParametersModel_EntityField insert_ParametersModel_EntityField)
        {
            return await EntityFieldServiceObj.InsertEntityFieldAsync(insert_ParametersModel_EntityField);
        }
        [HttpPost]
        [AuthorizationMetadata("ویرایش فیلد ", Enums_ActionType.Update,  true)]
        public async Task<mdlResponse<List_SelectModel_EntityField>> UpdateEntityField([FromBody] Insert_ParametersModel_EntityField insert_ParametersModel_EntityField)
        {
            return await EntityFieldServiceObj.UpdateEntityFieldAsync(insert_ParametersModel_EntityField);
        }
        [HttpPost]
        [AuthorizationMetadata("حذف فیلد ", Enums_ActionType.Delete,  true)]
        public async Task<mdlResponse<List_SelectModel_EntityField>> DeleteEntityField([FromBody] mdlEntityMultiRecordID delete_ParametersModel_EntityField)
        {
            return await EntityFieldServiceObj.DeleteEntityFieldAsync(delete_ParametersModel_EntityField);
        }

    }
}
