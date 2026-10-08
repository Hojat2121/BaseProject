using Microsoft.AspNetCore.Mvc;
using P_DAL;
using P_Model;
using P_Service.AOT.CodeGenerator.ServerSide_Generator.model;
using P_Service.GeneralService;
using P_Service.Report.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_Service.AOT.CodeGenerator.ClientSide_Generator.Angular.form
{
    internal class ParameterListModelGenerator
    {
        private readonly RequestContext _request;
        public ParameterListModelGenerator(RequestContext request)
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
                    "P_Model",
                     entity.ModuleFolderNameUpper,
                    entity.EntityEnNameUpper
                );

            // اگر پوشه وجود نداشت، ایجادش کن
            Directory.CreateDirectory(htmlPath);

            // تولید HTML
            string html = GenerateParameterListModel(entity, entityFields);

            // مسیر فایل HTML
            string htmlFilePath =
                Path.Combine(
                    htmlPath,
                    $"List_ParametersModel_{entity.EntityEnNameUpper}.cs"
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

        private string GenerateParameterListModel(List_SelectModel_Entity entity, List<List_SelectModel_EntityField> entityFields)
        {

            var sb = new StringBuilder();

            sb.AppendLine("using System.ComponentModel.DataAnnotations;");
            sb.AppendLine();
            sb.AppendLine("namespace P_Model");
            sb.AppendLine("{");
            sb.AppendLine($"    public class List_ParametersModel_{entity.EntityEnNameUpper}: mdlPublicAllListParameters");
            sb.AppendLine("    {");

            foreach (var field in entityFields)
            {
                if (new modelsMethod().IsOkForListParameter(field))
                    GenerateProperty(sb, field);
            }

            sb.AppendLine("    }");
            sb.AppendLine("}");

            return sb.ToString();

        }


        private void GenerateProperty(
        StringBuilder sb,
        List_SelectModel_EntityField field)
        {
            string csharpType = new modelsMethod().GetCSharpType(field);

            sb.AppendLine($"        public {csharpType} {field.EntityFieldEnNameUpper} {{ get; set; }}");
            sb.AppendLine();
        }
    }
}
