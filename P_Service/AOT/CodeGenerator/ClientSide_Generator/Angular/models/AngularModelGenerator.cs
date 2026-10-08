using P_DAL;
using P_Model;
using P_Service.GeneralService;
using P_Service.Report.Entity;
using P_Service.Report.EntityField;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_Service.AOT.CodeGenerator.ClientSide_Generator.Angular.models
{
    internal class AngularModelGenerator
    {
        private readonly RequestContext _request;
        public AngularModelGenerator(RequestContext request)
        {
            DapperDALObj = new DapperDAL(request);
            GeneralToolsObj = new GeneralTools(request);
            _request = request;
        }
        DapperDAL DapperDALObj;
        GeneralTools GeneralToolsObj;

        internal async Task<mdlResponse<List_SelectModel_Entity>> GeneratCode(List_SelectModel_Entity entity, List<List_SelectModel_EntityField> entityFields)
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
                    "models"
                );

            // اگر پوشه وجود نداشت، ایجادش کن
            Directory.CreateDirectory(htmlPath);

            // تولید HTML
            string html = await GenerateModelTs(entity, entityFields);

            // مسیر فایل HTML
            string htmlFilePath =
                Path.Combine(
                    htmlPath,
                    $"{entity.EntityEnNameLower}-main-model.ts"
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

        private async Task<string> GenerateModelTs(List_SelectModel_Entity entity , List<List_SelectModel_EntityField> entityFields)
        {


            var generalTools = new GeneralTools(_request);

            var entityClassName = $"{entity.EntityEnName}MainModel";

            var publicMainModelProperties = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase)
    {
        "recordID",
        "rowNum",
        "showIndex",
        "isActive",
        "description",

        "modifyByRecordID",
        "createByRecordID",
        "createByName",
        "modifyByName",

        "createByDate",
        "persianCreateByDate",
        "modifyByDate",
        "persianModifyByDate",

        "alwaysFilterName",
        "viewFilterName",
        "pageIndex",
        "pageSize",
        "sortColumn",
        "sortType",
        "totalCount",
        "searchValue",
        "elementType",
        "refrenceRecordID",

        "userCode",
        "fromDate",
        "toDate",
        "persianFromDate",
        "persianToDate",

        "gridRowColor",
        "gridRowTitle"
    };

            var ts = new StringBuilder();

            ts.AppendLine(
                "import { PublicMainModel } from \"../../../../shared/public-models\";");

            ts.AppendLine();

            ts.AppendLine(
                $"export class {entityClassName} extends PublicMainModel {{");

            foreach (var field in entityFields ?? [])
            {
                var fieldName =
                    field.EntityFieldEnNameLower;

                // فیلدهایی که از PublicMainModel به ارث می‌رسند
                if (publicMainModelProperties.Contains(fieldName))
                    continue;

                var tsType = GetTypeScriptType(field);

                ts.AppendLine(
                    $"  public {fieldName}: {tsType} = null;");
            }

            ts.AppendLine("  constructor() {");
            ts.AppendLine("    super();");
            ts.AppendLine("  }");

            ts.AppendLine("}");

            return ts.ToString();
        }


        private string GetTypeScriptType(List_SelectModel_EntityField field)
        {
            return field.ElementTypeInfoName switch
            {
                "IntegerBox" => "number | null",

                "DecimalBox" => "number | null",

                "Progress" => "number | null",

                "StarRating" => "number | null",

                "Switch" => "boolean | null",

                "RadioGroup" => "string | null",

                "SelectBox" => "string | null",

                "MultiSelect" => "string[] | null",

                "DateBoxDay" => "string | null",

                "DateBoxMonth" => "string | null",

                "ColorPicker" => "string | null",

                "FileUpload" => "string | null",

                "MapPicker" => "string | null",

                "Mobile" => "string | null",

                "EmailBox" => "string | null",

                "PasswordBox" => "string | null",

                "UrlBox" => "string | null",

                "TextArea" => "string | null",

                "TextBox" => "string | null",

                "Sheba" => "string | null",

                "CardNumber" => "string | null",

                "NationalCode" => "string | null",

                "RelationshipField" => "string | null",

                _ => "string | null"
            };
        }
    }

}
