using P_DAL;
using P_Model;
using P_Service.GeneralService;
using P_Service.Report.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_Service.AOT.CodeGenerator.ClientSide_Generator.Angular
{
    internal class AngularSelectCSSGenerator
    {
        private readonly RequestContext _request;
        public AngularSelectCSSGenerator(RequestContext request)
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
                    "P_UI",
                    "ClientApp",
                    "src",
                    "app",
                    "features",
                    entity.ModuleFolderNameLower,
                    entity.EntityEnNameLower,
                    "ui",
                    $"{entity.EntityEnNameLower}-select"
                );

            // اگر پوشه وجود نداشت، ایجادش کن
            Directory.CreateDirectory(htmlPath);

            // تولید HTML
            string html = GenerateCSS(entity);

            // مسیر فایل HTML
            string htmlFilePath =
                Path.Combine(
                    htmlPath,
                    $"{entity.EntityEnNameLower}-select.component.css"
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
            return "";
        }
    }
}
