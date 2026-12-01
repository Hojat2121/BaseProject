using P_DAL;
using P_Model;
using P_Service.GeneralService;
using P_Service.Report.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static P_Model.FormDesignerModel;

namespace P_Service.AOT.CodeGenerator.ClientSide_Generator.Angular
{
    public class AngularSelectHtmlGenerator
    {

        private readonly RequestContext _request;
        public AngularSelectHtmlGenerator(RequestContext request)
        {
            DapperDALObj = new DapperDAL(request);
            GeneralToolsObj = new GeneralTools(request);
            _request = request;
        }
        DapperDAL DapperDALObj;
        GeneralTools GeneralToolsObj;

        public async Task<mdlResponse<List_SelectModel_Entity>> Generat(List_SelectModel_Entity entity, List<List_SelectModel_EntityField> entityFields)
        {
            string mainPath = await GeneralToolsObj.GetProjectPath();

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
            string html = GenerateSelectBox(entity);

            // مسیر فایل HTML
            string htmlFilePath =
                Path.Combine(
                    htmlPath,
                    $"{entity.EntityEnNameLower}-select.component.html"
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

        private string GenerateSelectBox(

  List_SelectModel_Entity entity)
        {
            StringBuilder html = new StringBuilder();
            html.AppendLine($@"
<div class=""sfh-selectBoxDiv"">

  <!-- SelectBox -->
  <app-sfn-select-box [apiUrl]=""apiUrl""
                      [displayExpr]=""displayExpr""
                      [valueExpr]=""valueExpr""
                      [disabled]=""disabled""
                      [filterModel]=""filterModel""
                      [(ngModelValue)]=""ngModelValue""
                      (ngModelValueChange)=""ngModelValueChange.emit($event)""
                      (onChanged)=""onChanged.emit($event)""
                      (onSelected)=""onSelected.emit($event)"">
  </app-sfn-select-box>


  <!-- Toolbar -->
  <div class=""selectBoxToolbarDiv"" [hidden]=""disabled"">

    <!-- ویرایش -->
    <i class=""fas fa-pen selectBoxEditIcon base-color-hover""
       [hidden]=""ngModelValue == null""
       (click)=""edit()"">
    </i>

    <!-- افزودن -->
    <i class=""fas fa-plus selectBoxPlusIcon base-color-hover""
       (click)=""add()"">
    </i>

  </div>

</div>
");

            return html.ToString();
        }
    }
}
