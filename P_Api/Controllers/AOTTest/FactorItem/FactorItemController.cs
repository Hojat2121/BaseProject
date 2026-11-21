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

    public class FactorItemController : ControllerBase
    {
        private readonly RequestContext _request;

        public FactorItemController(RequestContext request)
        {
            _request = request;
            FactorItemServiceObj = new FactorItemService(_request);
        }

        FactorItemService FactorItemServiceObj;


        [HttpPost]
        [AuthorizationMetadata("گزارش لیست اقلام فاکتور", Enums_ActionType.ViewReport)]
        public async Task<mdlResponse<ReportTokenModel>> ViewReportList(
            [FromBody] List_ParametersModel_FactorItem list_ParametersModel_FactorItem)
        {
            return await FactorItemServiceObj.SaveReportObjList(
                list_ParametersModel_FactorItem);
        }


        [HttpPost]
        [AuthorizationMetadata("ویرایش گزارش لیست اقلام فاکتور", Enums_ActionType.DesignReport)]
        public async Task<mdlResponse<ReportTokenModel>> DesignReportList(
            [FromBody] List_ParametersModel_FactorItem list_ParametersModel_FactorItem)
        {
            return await FactorItemServiceObj.SaveReportObjList(
                list_ParametersModel_FactorItem);
        }


        [HttpPost]
        [AuthorizationMetadata("نمایش لیست اقلام فاکتور ها برای فرم ها", Enums_ActionType.GridSelect, true)]
        public async Task<mdlResponse<List_SelectModel_FactorItem>> ListFactorItem(
            [FromBody] List_ParametersModel_FactorItem list_ParametersModel_FactorItem)
        {
            return await FactorItemServiceObj.ListFactorItemAsync(
                list_ParametersModel_FactorItem);
        }


        [HttpPost]
        [AuthorizationMetadata("نمایش نام اقلام فاکتور ها برای انتخابگرها", Enums_ActionType.ComboSelect, true)]
        public async Task<mdlResponse<List_SelectModel_FactorItem>> ListFactorItemForComboBox(
            [FromBody] List_ParametersModel_FactorItem list_ParametersModel_FactorItem)
        {
            return await FactorItemServiceObj.ListFactorItemForComboBoxAsync(
                list_ParametersModel_FactorItem);
        }


        [HttpPost]
        [AuthorizationMetadata("ثبت اقلام فاکتور جدید", Enums_ActionType.Insert, true)]
        public async Task<mdlResponse<List_SelectModel_FactorItem>> InsertFactorItem(
            [FromBody] Insert_ParametersModel_FactorItem insert_ParametersModel_FactorItem)
        {
            return await FactorItemServiceObj.InsertFactorItemAsync(
                insert_ParametersModel_FactorItem);
        }


        [HttpPost]
        [AuthorizationMetadata("ویرایش اقلام فاکتور", Enums_ActionType.Update, true)]
        public async Task<mdlResponse<List_SelectModel_FactorItem>> UpdateFactorItem(
            [FromBody] Insert_ParametersModel_FactorItem insert_ParametersModel_FactorItem)
        {
            return await FactorItemServiceObj.UpdateFactorItemAsync(
                insert_ParametersModel_FactorItem);
        }


        [HttpPost]
        [AuthorizationMetadata("حذف اقلام فاکتور", Enums_ActionType.Delete, true)]
        public async Task<mdlResponse<List_SelectModel_FactorItem>> DeleteFactorItem(
            [FromBody] mdlEntityMultiRecordID delete_ParametersModel_Entity)
        {
            return await FactorItemServiceObj.DeleteFactorItemAsync(
                delete_ParametersModel_Entity);
        }
    }
}