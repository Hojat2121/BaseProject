using Microsoft.AspNetCore.Mvc;
using P_DAL;
using P_Model;
using P_Service.GeneralService;
using P_Service.Report.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_Service.AOT.CodeGenerator.ServerSide_Generator
{
    public class ControllerGenerator
    {
        private readonly RequestContext _request;
        public ControllerGenerator(RequestContext request)
        {
            DapperDALObj = new DapperDAL(request);
            GeneralToolsObj = new GeneralTools(request);
            _request = request;
        }
        DapperDAL DapperDALObj;
        GeneralTools GeneralToolsObj;

        public async Task<mdlResponse<List_SelectModel_Entity>> Generat(List_SelectModel_Entity entity, List<List_SelectModel_EntityField> entityFields)
        {
            string mainPath = @"G:\SafahanProject\Project2025\AOT2025";

            string htmlPath =
                Path.Combine(
                    mainPath,
                    "P_Api",
                    "Controllers",
                     entity.ModuleFolderNameUpper,
                    entity.EntityEnNameUpper
                );

            // اگر پوشه وجود نداشت، ایجادش کن
            Directory.CreateDirectory(htmlPath);

            // تولید HTML
            string html = GenerateCSS(entity);

            // مسیر فایل HTML
            string htmlFilePath =
                Path.Combine(
                    htmlPath,
                    $"{entity.EntityEnNameUpper}Controller.cs"
                );

            // ذخیره فایل
            await File.WriteAllTextAsync(
                htmlFilePath,
                html,
                Encoding.UTF8
            );

            return new mdlResponse<List_SelectModel_Entity>()
            {
                ResultTypeCode = 0,
                SelectedList = new List<List_SelectModel_Entity>()
                 {
                 entity
                  }
            };
        }

        private string GenerateCSS(List_SelectModel_Entity entity)
        {



            string controllerClassName = $"{entity.EntityEnNameUpper}Controller";

            string serviceClassName = $"{entity.EntityEnNameUpper}Service";
            string serviceVariableName = $"{entity.EntityEnNameUpper}ServiceObj";

            string listParameterModelName = $"List_ParametersModel_{entity.EntityEnNameUpper}";
            string listParameterVariableName = $"list_ParametersModel_{entity.EntityEnNameUpper}";


            string listSelectModelName = $"List_SelectModel_{entity.EntityEnNameUpper}";

            string insertParameterModelName = $"Insert_ParametersModel_{entity.EntityEnNameUpper}";
            string insertParameterVariableName = $"insert_ParametersModel_{entity.EntityEnNameUpper}";
            

            string persianEntityName = entity.EntityName;

            return $$"""
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using P_Model;
using P_Model.SfnSystemModels;
using P_Service;

namespace ProjectApi.Controllers
{
    [Route("api/{{entity.ModuleFolderNameUpper}}/[controller]/[action]")]
    [EnableCors("CorsPolicy")]
    [ApiController]

    public class {{controllerClassName}} : ControllerBase
    {
        private readonly RequestContext _request;

        public {{controllerClassName}}(RequestContext request)
        {
            _request = request;
            {{serviceVariableName}} = new {{serviceClassName}}(_request);
        }

        {{serviceClassName}} {{serviceVariableName}};


        [HttpPost]
        [AuthorizationMetadata("گزارش لیست {{persianEntityName}}", Enums_ActionType.ViewReport)]
        public async Task<mdlResponse<ReportTokenModel>> ViewReportList(
            [FromBody] {{listParameterModelName}} {{listParameterVariableName}})
        {
            return await {{serviceVariableName}}.SaveReportObjList(
                {{listParameterVariableName}});
        }


        [HttpPost]
        [AuthorizationMetadata("ویرایش گزارش لیست {{persianEntityName}}", Enums_ActionType.DesignReport)]
        public async Task<mdlResponse<ReportTokenModel>> DesignReportList(
            [FromBody] {{listParameterModelName}} {{listParameterVariableName}})
        {
            return await {{serviceVariableName}}.SaveReportObjList(
                {{listParameterVariableName}});
        }


        [HttpPost]
        [AuthorizationMetadata("نمایش لیست {{persianEntityName}} ها برای فرم ها", Enums_ActionType.GridSelect, true)]
        public async Task<mdlResponse<{{listSelectModelName}}>> List{{entity.EntityEnNameUpper}}(
            [FromBody] {{listParameterModelName}} {{listParameterVariableName}})
        {
            return await {{serviceVariableName}}.List{{entity.EntityEnNameUpper}}Async(
                {{listParameterVariableName}});
        }


        [HttpPost]
        [AuthorizationMetadata("نمایش نام {{persianEntityName}} ها برای انتخابگرها", Enums_ActionType.ComboSelect, true)]
        public async Task<mdlResponse<{{listSelectModelName}}>> List{{entity.EntityEnNameUpper}}ForComboBox(
            [FromBody] {{listParameterModelName}} {{listParameterVariableName}})
        {
            return await {{serviceVariableName}}.List{{entity.EntityEnNameUpper}}ForComboBoxAsync(
                {{listParameterVariableName}});
        }


        [HttpPost]
        [AuthorizationMetadata("ثبت {{persianEntityName}} جدید", Enums_ActionType.Insert, true)]
        public async Task<mdlResponse<{{listSelectModelName}}>> Insert{{entity.EntityEnNameUpper}}(
            [FromBody] {{insertParameterModelName}} {{insertParameterVariableName}})
        {
            return await {{serviceVariableName}}.Insert{{entity.EntityEnNameUpper}}Async(
                {{insertParameterVariableName}});
        }


        [HttpPost]
        [AuthorizationMetadata("ویرایش {{persianEntityName}}", Enums_ActionType.Update, true)]
        public async Task<mdlResponse<{{listSelectModelName}}>> Update{{entity.EntityEnNameUpper}}(
            [FromBody] {{insertParameterModelName}} {{insertParameterVariableName}})
        {
            return await {{serviceVariableName}}.Update{{entity.EntityEnNameUpper}}Async(
                {{insertParameterVariableName}});
        }


        [HttpPost]
        [AuthorizationMetadata("حذف {{persianEntityName}}", Enums_ActionType.Delete, true)]
        public async Task<mdlResponse<{{listSelectModelName}}>> Delete{{entity.EntityEnNameUpper}}(
            [FromBody] mdlEntityMultiRecordID delete_ParametersModel_Entity)
        {
            return await {{serviceVariableName}}.Delete{{entity.EntityEnNameUpper}}Async(
                delete_ParametersModel_Entity);
        }
    }
}
""";
        }
    }
}
