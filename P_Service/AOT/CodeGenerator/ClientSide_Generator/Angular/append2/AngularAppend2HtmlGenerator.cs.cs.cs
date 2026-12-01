using P_DAL;
using P_Model;
using P_Service.GeneralService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_Service.AOT.CodeGenerator.ClientSide_Generator.Angular.append2
{
    public class AngularAppend2HtmlGenerator
    {
        private readonly RequestContext _request;
        public AngularAppend2HtmlGenerator(RequestContext request)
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
                    $"{entity.EntityEnNameLower}-list-append-{entity.LinkEntity2EnNameLower}"
                );

            // اگر پوشه وجود نداشت، ایجادش کن
            Directory.CreateDirectory(htmlPath);

            // تولید HTML
            string html = GenerateListHtml(entity);

            // مسیر فایل HTML
            string htmlFilePath =
                Path.Combine(
                    htmlPath,
                    $"{entity.EntityEnNameLower}-list-append-{entity.LinkEntity2EnNameLower}.component.html"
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
            return $"""

<div class="sfn-entity-list user-assignment">

  <div class="row g-3">

    <!-- {entity.LinkEntity2Name} انتصاب داده شده -->
    <div class="col-lg-6 col-md-12">
      <div class="assignment-card assigned-card">

        <div class="assignment-header">
          <div class="assignment-title">
            <span>{entity.LinkEntity2Name} انتصاب داده شده</span>
          </div>
          <span class="assignment-badge">انتصاب‌ها</span>
        </div>

        <div class="assignment-content">
          <{entity.EntityEnNameLower}-list [isCollapsedLinkDiv]="false"
                             [filterModel]="filterModel"
                             (onSelectedRowsChange)="{entity.EntityEnNameLower}SelectedRows = $event"
                             [showCheckbox]="true"
                             >
          </{entity.EntityEnNameLower}-list>
        </div>

        <div class="assignment-footer">
          <sfn-button btnTitle="حذف از انتصاب"
                      icon="fontawesome"
                      iconClass="fas fa-user-minus"
                      (onClick)="disAppend()"
                      btnType="delete"
                      class="btn-small sfn-form-btn"
                      >
          </sfn-button>
        </div>

      </div>
    </div>

    <!-- {entity.LinkEntity2EnName} -->
    <div class="col-lg-6 col-md-12">
      <div class="assignment-card available-card">

        <div class="assignment-header">
          <div class="assignment-title">
            <span>{entity.LinkEntity2Name}</span>
          </div>
          <span>{entity.LinkEntity2Name} انتصاب داده نشده</span>
        </div>

        <div class="assignment-content">
          <{entity.LinkEntity2EnNameLower}-list [isCollapsedLinkDiv]="false"
                       [filterModel]="{entity.LinkEntity2EnNameLower}filterModel"
                       (onSelectedRowsChange)="{entity.LinkEntity2EnNameLower}SelectedRows = $event"
                       [showCheckbox]="true"

                      >
          </{entity.LinkEntity2EnNameLower}-list>
        </div>

        <div class="assignment-footer">
          <sfn-button btnTitle="انتصاب {entity.LinkEntity2Name}"
                      icon="fontawesome"
                      iconClass="fas fa-user-plus"
                      (onClick)="append()"
                      btnType="save"
                      class="btn-small sfn-form-btn">
          </sfn-button>
        </div>

      </div>
    </div>

  </div>
</div>

""";
        }
    }
}
