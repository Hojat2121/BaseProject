using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using P_Model;
using P_Model.SfnSystemModels;
using P_Service;

namespace ProjectApi.Controllers
{
    [Route("api/Aot/[controller]/[action]")]
    [EnableCors("CorsPolicy")]
    [ApiController]

    public class ModuleFolderController : ControllerBase
    {
        private readonly RequestContext _request;

        public ModuleFolderController(RequestContext request)
        {
            _request = request;
            ModuleFolderServiceObj = new ModuleFolderService(_request);
        }

        ModuleFolderService ModuleFolderServiceObj;


        [HttpPost]
        [AuthorizationMetadata("گزارش لیست ماژول های دسته بندی", Enums_ActionType.ViewReport)]
        public async Task<mdlResponse<ReportTokenModel>> ViewReportList(
            [FromBody] List_ParametersModel_ModuleFolder list_ParametersModel_ModuleFolder)
        {
            return await ModuleFolderServiceObj.SaveReportObjList(
                list_ParametersModel_ModuleFolder);
        }


        [HttpPost]
        [AuthorizationMetadata("ویرایش گزارش لیست ماژول های دسته بندی", Enums_ActionType.DesignReport)]
        public async Task<mdlResponse<ReportTokenModel>> DesignReportList(
            [FromBody] List_ParametersModel_ModuleFolder list_ParametersModel_ModuleFolder)
        {
            return await ModuleFolderServiceObj.SaveReportObjList(
                list_ParametersModel_ModuleFolder);
        }


        [HttpPost]
        [AuthorizationMetadata("نمایش لیست ماژول های دسته بندی ها برای فرم ها", Enums_ActionType.GridSelect, true)]
        public async Task<mdlResponse<List_SelectModel_ModuleFolder>> ListModuleFolder(
            [FromBody] List_ParametersModel_ModuleFolder list_ParametersModel_ModuleFolder)
        {
            return await ModuleFolderServiceObj.ListModuleFolderAsync(
                list_ParametersModel_ModuleFolder);
        }


        [HttpPost]
        [AuthorizationMetadata("نمایش نام ماژول های دسته بندی ها برای انتخابگرها", Enums_ActionType.ComboSelect, true)]
        public async Task<mdlResponse<List_SelectModel_ModuleFolder>> ListModuleFolderForComboBox(
            [FromBody] List_ParametersModel_ModuleFolder list_ParametersModel_ModuleFolder)
        {
            return await ModuleFolderServiceObj.ListModuleFolderForComboBoxAsync(
                list_ParametersModel_ModuleFolder);
        }


        [HttpPost]
        [AuthorizationMetadata("ثبت ماژول های دسته بندی جدید", Enums_ActionType.Insert, true)]
        public async Task<mdlResponse<List_SelectModel_ModuleFolder>> InsertModuleFolder(
            [FromBody] Insert_ParametersModel_ModuleFolder insert_ParametersModel_ModuleFolder)
        {
            return await ModuleFolderServiceObj.InsertModuleFolderAsync(
                insert_ParametersModel_ModuleFolder);
        }


        [HttpPost]
        [AuthorizationMetadata("ویرایش ماژول های دسته بندی", Enums_ActionType.Update, true)]
        public async Task<mdlResponse<List_SelectModel_ModuleFolder>> UpdateModuleFolder(
            [FromBody] Insert_ParametersModel_ModuleFolder insert_ParametersModel_ModuleFolder)
        {
            return await ModuleFolderServiceObj.UpdateModuleFolderAsync(
                insert_ParametersModel_ModuleFolder);
        }


        [HttpPost]
        [AuthorizationMetadata("حذف ماژول های دسته بندی", Enums_ActionType.Delete, true)]
        public async Task<mdlResponse<List_SelectModel_ModuleFolder>> DeleteModuleFolder(
            [FromBody] mdlEntityMultiRecordID delete_ParametersModel_Entity)
        {
            return await ModuleFolderServiceObj.DeleteModuleFolderAsync(
                delete_ParametersModel_Entity);
        }
    }
}