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
    public class AngularListHtmlGenerator
    {

        private readonly RequestContext _request;
        public AngularListHtmlGenerator(RequestContext request)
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
                    $"{entity.EntityEnNameLower}-list"
                );

            // اگر پوشه وجود نداشت، ایجادش کن
            Directory.CreateDirectory(htmlPath);

            // تولید HTML
            string html = GenerateListHtml(entity);

            // مسیر فایل HTML
            string htmlFilePath =
                Path.Combine(
                    htmlPath,
                    $"{entity.EntityEnNameLower}-list.component.html"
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

        private string GenerateListHtml(List_SelectModel_Entity entity)
        {
            return """
<div class="sfn-entity-list">

  <div class="row list-filter-div"
       [@slideInOut]="filterDivShowState"
       style="transition: display 0.4s ease; color: #8b8b8b;">

    <div class="col-lg-4 col-md-6 col-sm-12">

    </div>

    <div class="col-lg-4 col-md-6 col-sm-12"></div>

    <div class="col-lg-4 col-md-6 col-sm-12"></div>

  </div>

  <div class="row">

    <div class="row list-toolbar-div"
         style="margin: 0px; padding: 0px; padding-bottom: 4px;">

      <div class="col-md-4 col-12">
        <sfn-toolbar [toolbars]="toolbars"></sfn-toolbar>
      </div>

      <div class="col-md-4 col-12"></div>

      <div class="col-md-4 col-12"
           style="display: flex; align-items: center;">

        <sfn-search-box
          [(searchValue)]="filterModel.searchValue"
          (searchValueChange)="onSearchChanged($event)"
          style="flex: 1;">
        </sfn-search-box>

        <sfn-toolbar
          [toolbars]="filterToolbars">
        </sfn-toolbar>

      </div>

    </div>

    @if (apiUrl) {

      <sfn-data-grid
        [filterModel]="filterModel"
        [columns]="columns"
        [linksBtn]="linksBtn"
        (rowSelected)="onRowSelected($event)"
        (rowDoubleClicked)="onRowDoubleClicked($event)"
        [apiUrl]="apiUrl"
        [isCollapsedLinkDiv]="isCollapsedLinkDiv"
        [showCheckbox]="showCheckbox"
        (selectedRowsChange)="innerSelectedRowsChange($event)"
        >
      </sfn-data-grid>

    }

  </div>

</div>
""";
        }
    }
}
