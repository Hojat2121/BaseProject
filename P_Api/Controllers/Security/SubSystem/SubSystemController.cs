
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using P_Model;
using P_Model.SfnSystemModels;
using P_Service.Report.SubSystem;

namespace ProjectApi.Controllers
{
    [Route("api/Security/[controller]/[action]")]
    [EnableCors("CorsPolicy")]
    [ApiController]

    public class SubSystemController : ControllerBase
    {
        private readonly RequestContext _request;
        public SubSystemController(RequestContext request)
        {
            _request = request;
            SubSystemServiceObj = new SubSystemService(_request);
        }
        SubSystemService SubSystemServiceObj;



        [HttpPost]
        [AuthorizationMetadata("گزارش لیست زیرسیستم",  Enums_ActionType.ViewReport)]
        public async Task<mdlResponse<ReportTokenModel>> ViewReportList([FromBody] List_ParametersModel_SubSystem list_ParametersModel_SubSystem)
        {
            return await SubSystemServiceObj.SaveReportObjList(list_ParametersModel_SubSystem);
        }

        [HttpPost]
        [AuthorizationMetadata("ویرایش گزارش لیست زیرسیستم",  Enums_ActionType.DesignReport)]
        public async Task<mdlResponse<ReportTokenModel>> DesignReportList([FromBody] List_ParametersModel_SubSystem list_ParametersModel_SubSystem)
        {
            return await  SubSystemServiceObj.SaveReportObjList(list_ParametersModel_SubSystem);
        }



        [HttpPost]
        [AuthorizationMetadata("نمایش لیست زیرسیستم ها برای فرم ها", Enums_ActionType.GridSelect,  true)]
        public async Task<mdlResponse<List_SelectModel_SubSystem>> ListSubSystem([FromBody] List_ParametersModel_SubSystem list_ParametersModel_SubSystem)
        {
            return await SubSystemServiceObj.ListSubSystemAsync(list_ParametersModel_SubSystem);
        }

        [HttpPost]
        [AuthorizationMetadata("نمایش نام زیرسیستم ها برای انتخابگرها", Enums_ActionType.ComboSelect,  true)]
        public async Task<mdlResponse<List_SelectModel_SubSystem>> ListSubSystemForComboBox([FromBody] List_ParametersModel_SubSystem list_ParametersModel_SubSystem)
        {
            return await SubSystemServiceObj.ListSubSystemForComboBoxAsync(list_ParametersModel_SubSystem);
        }
        [HttpPost]
        [AuthorizationMetadata("ثبت زیرسیستم جدید", Enums_ActionType.Insert, true)]
        public async Task<mdlResponse<List_SelectModel_SubSystem>> InsertSubSystem([FromBody] Insert_ParametersModel_SubSystem insert_ParametersModel_SubSystem)
        {
            return await SubSystemServiceObj.InsertSubSystemAsync(insert_ParametersModel_SubSystem);
        }
        [HttpPost]
        [AuthorizationMetadata("ویرایش زیرسیستم ", Enums_ActionType.Update,  true)]
        public async Task<mdlResponse<List_SelectModel_SubSystem>> UpdateSubSystem([FromBody] Insert_ParametersModel_SubSystem insert_ParametersModel_SubSystem)
        {
            return await SubSystemServiceObj.UpdateSubSystemAsync(insert_ParametersModel_SubSystem);
        }
        [HttpPost]
        [AuthorizationMetadata("حذف زیرسیستم ", Enums_ActionType.Delete,  true)]
        public async Task<mdlResponse<List_SelectModel_SubSystem>> DeleteSubSystem([FromBody] mdlEntityMultiRecordID delete_ParametersModel_SubSystem)
        {
            return await SubSystemServiceObj.DeleteSubSystemAsync(delete_ParametersModel_SubSystem);
        }

    }
}
