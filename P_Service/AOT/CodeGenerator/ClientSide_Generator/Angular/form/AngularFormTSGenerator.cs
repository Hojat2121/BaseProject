using P_DAL;
using P_Model;
using P_Service.GeneralService;
using P_Service.Report.Entity;
using Stimulsoft.Blockly.Model;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace P_Service.AOT.CodeGenerator.ClientSide_Generator.Angular.form
{
    public class AngularFormTSGenerator
    {

        private readonly RequestContext _request;
        public AngularFormTSGenerator(RequestContext request)
        {
            DapperDALObj = new DapperDAL(request);
            GeneralToolsObj = new GeneralTools(request);
            _request = request;
        }
        DapperDAL DapperDALObj;
        GeneralTools GeneralToolsObj;
        List<FormDesignerModel.FormDesignerTabModel> tabs;
        List<List_SelectModel_EntityField> JoinedFields;
        List<List_SelectModel_EntityField> EntityFields;

        public async Task<mdlResponse<List_SelectModel_Entity>> Generat(List_SelectModel_Entity entity, List<List_SelectModel_EntityField> entityFields)
        {
            JoinedFields = entityFields.Where(field => field.IsRelationship).ToList();
            EntityFields = entityFields;

            tabs = DeserializeTabs(entity.FormDesigneJson);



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
                    $"{entity.EntityEnNameLower}-form"
                );

            // اگر پوشه وجود نداشت، ایجادش کن
            Directory.CreateDirectory(htmlPath);

            // تولید HTML
            string html = GenerateTs(entity);

            // مسیر فایل HTML
            string htmlFilePath =
                Path.Combine(
                    htmlPath,
                    $"{entity.EntityEnNameLower}-form.component.ts"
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

        private string GenerateTs(List_SelectModel_Entity entity)
        {

            string imports = string.Empty;
            string listsFilterModel = string.Empty;

            

            string entityModuleName = string.Empty;
            string onChangeMethods = string.Empty;





            tabs = DeserializeTabs(entity.FormDesigneJson);

            // نام موجودیت‌های مرتبطی که واقعاً در فرم استفاده شده‌اند
            var usedRelationshipEntityNames = tabs
                .SelectMany(tab => tab.Rows)
                .SelectMany(row => row.Columns)
                .SelectMany(column => column.Fields)
                .Select(field => field.EntityFieldEnNameUpper);

            foreach (var joinedField in JoinedFields
                .GroupBy(x => x.RelationshipEntityEnNameUpper)
                .Select(x => x.First())
                .Where(x => usedRelationshipEntityNames.Contains(x.EntityFieldEnNameUpper)))
            {
                imports += $$"""

        import { {{joinedField.RelationshipEntityEnNameUpper}}SelectComponent } from '../../../../{{joinedField.RelationshipModuleFolderNameLower}}/{{joinedField.RelationshipEntityEnNameLower}}/ui/{{joinedField.RelationshipEntityEnNameLower}}-select/{{joinedField.RelationshipEntityEnNameLower}}-select.component';
        import { {{joinedField.RelationshipEntityEnNameUpper}}MainModel } from '../../../../{{joinedField.RelationshipModuleFolderNameLower}}/{{joinedField.RelationshipEntityEnNameLower}}/models/{{joinedField.RelationshipEntityEnNameLower}}-main-model';
        
        """;

                entityModuleName +=
                    $"  {joinedField.RelationshipEntityEnNameUpper}SelectComponent,";

                onChangeMethods += $$"""

        on{{joinedField.RelationshipEntityEnNameUpper}}Change(value: any): void {
             const {{joinedField.RelationshipEntityEnNameLower}}Model = value as {{joinedField.RelationshipEntityEnNameUpper}}MainModel;

        }
        """;
            }




     //       foreach (var joinedField in JoinedFields
     //           .GroupBy(x => x.RelationshipEntityEnNameUpper)
     //           .Select(x => x.First()))
     //       {
     //           imports += $$"""

     //   import { {{joinedField.RelationshipEntityEnNameUpper}}SelectComponent } from '../../../../{{joinedField.RelationshipModuleFolderNameLower}}/{{joinedField.RelationshipEntityEnNameLower}}/ui/{{joinedField.RelationshipEntityEnNameLower}}-select/{{joinedField.RelationshipEntityEnNameLower}}-select.component';
     
     //""";

     //           entityModuleName +=
     //               $"  {joinedField.RelationshipEntityEnNameUpper}SelectComponent,";

     //           onChangeMethods += $$"""

     //                 on{{joinedField.RelationshipEntityEnNameUpper}}Change(value: any): void {
          

     //                  }
     //           """;

     //       }


            foreach (var joinedField in EntityFields
    .Where(x => x.ElementTypeInfoEnName == "InnerList")
    .GroupBy(x => x.RelationshipEntityEnNameUpper)
    .Select(x => x.First()))
            {
                imports += $$"""

        import { {{joinedField.RelationshipEntityEnNameUpper}}ListComponent } from '../../../../{{joinedField.RelationshipModuleFolderNameLower}}/{{joinedField.RelationshipEntityEnNameLower}}/ui/{{joinedField.RelationshipEntityEnNameLower}}-list/{{joinedField.RelationshipEntityEnNameLower}}-list.component';
        import { {{joinedField.RelationshipEntityEnNameUpper}}MainModel } from '../../../../{{joinedField.RelationshipModuleFolderNameLower}}/{{joinedField.RelationshipEntityEnNameLower}}/models/{{joinedField.RelationshipEntityEnNameLower}}-main-model';
      
      """;

                entityModuleName +=
                    $$"""
                     
                     {{joinedField.RelationshipEntityEnNameUpper}}ListComponent,

                    """;



                listsFilterModel +=
                    $$"""
                      
                    {{joinedField.RelationshipEntityEnNameLower}}filterModel: {{joinedField.RelationshipEntityEnNameUpper}}MainModel = new {{joinedField.RelationshipEntityEnNameUpper}}MainModel();

                    """;

            }

            string modelName = $"{entity.EntityEnNameUpper}MainModel";
            string serviceName = $"{entity.EntityEnNameUpper}Service";
            string componentName = $"{entity.EntityEnNameUpper}FormComponent";

            //string entityName = new GeneralTools(_request).ToCamelCase(entityEnName);
            //string fileName = new GeneralTools(_request).ToCamelCase(entityEnName);

            bool haveInnerListField = EntityFields.Any(x =>
    x.ElementTypeInfoEnName == "InnerList");

            var ts = new StringBuilder();

            ts.AppendLine($$"""
import { Component, EventEmitter, Input, Optional, Output, SimpleChanges } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { {{modelName}} } from '../../models/{{entity.EntityEnNameLower}}-main-model';
import { {{serviceName}} } from '../../services/{{entity.EntityEnNameLower}}.service';
import { NzModalRef } from 'ng-zorro-antd/modal';
import { ResponseHandlerService } from '../../../../../shared/public-service/sfnResponseHandlerService';
import { ResponseModel } from '../../../../../shared/public-models';
import { AppConfigService } from '../../../../../shared/public-service/sfnAppConfigService';
import { SFN_FORM_ELEMENTS } from '../../../../../shared/components/sfn-form-elements';
{{imports}}


@Component({
  selector: '{{entity.EntityEnNameLower}}-form',
  standalone: true,
  imports: [
    FormsModule,
    NzTabsModule,
    SFN_FORM_ELEMENTS,

   {{entityModuleName}}

  ],
  templateUrl: './{{entity.EntityEnNameLower}}-form.component.html',
  styleUrls: ['./{{entity.EntityEnNameLower}}-form.component.css']
})
export class {{componentName}} {

  @Input() mainModel: {{modelName}} = new {{modelName}}();
  @Output() mainModelChange = new EventEmitter<{{modelName}}>();

  @Input() parentList: any;

  position: any;
  nzType: any;
  theme: any;

{{listsFilterModel}}




  constructor(
    private config: AppConfigService,
    private {{entity.EntityEnNameLower}}Service: {{serviceName}},
    private responseHandler: ResponseHandlerService,
    @Optional() private modalRef?: NzModalRef<{{componentName}}>
  ) {
    this.position = this.config.tabPosition;
    this.nzType = this.config.nzType;
    this.theme = this.config.currentTheme;
  }

  ngOnInit() {
    this.mainModel = this.mainModel ?? new {{modelName}}();
  }

  ngOnChanges(changes: SimpleChanges) {
    // اگر لازم بود تغییرات را مدیریت کن
  }

  async save() {
    let res: ResponseModel<any> | null;

    if (this.mainModel.recordID == null)
      res = await this.{{entity.EntityEnNameLower}}Service.insert{{entity.EntityEnNameUpper}}(this.mainModel);
    else
      res = await this.{{entity.EntityEnNameLower}}Service.update{{entity.EntityEnNameUpper}}(this.mainModel);

    this.mainModel.recordID = res?.newRowRecordID ?? null;

    if (!(res?.resultTypeCode != 0 || ({{haveInnerListField.ToString().ToLower()}} && this.mainModel.recordID == null))) {
      this.modalRef?.close();
    }



    this.responseHandler.handleResponse(res);
    this.parentList?.loadData();
  }

  async onDelete() {
    if (!this.mainModel.recordID) return;

    let delRes = await this.responseHandler.showDeleteYesNoModal();

    if (delRes) {

      let res: ResponseModel | null =
        await this.{{entity.EntityEnNameLower}}Service.delete{{entity.EntityEnNameUpper}}(this.mainModel.recordID);

      if (res?.resultTypeCode == 0) {
        this.modalRef?.close();
      }

      this.responseHandler.handleResponse(res);
      this.parentList?.loadData();
    }

  }
    {{onChangeMethods}}
}
""");

            return ts.ToString();
        }


        public List<FormDesignerModel.FormDesignerTabModel> DeserializeTabs(
    string? json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<FormDesignerModel.FormDesignerTabModel>();
            }

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            try
            {
                json = json.Trim();

                // -----------------------------------------------------
                // JSON Array
                // -----------------------------------------------------

                if (json.StartsWith("["))
                {
                    return
                        JsonSerializer.Deserialize<
                            List<FormDesignerModel.FormDesignerTabModel>
                        >(
                            json,
                            options
                        )
                        ??
                        new List<FormDesignerModel.FormDesignerTabModel>();
                }

                // -----------------------------------------------------
                // JSON Object
                // -----------------------------------------------------

                if (json.StartsWith("{"))
                {
                    var formDesigner =
                        JsonSerializer.Deserialize<FormDesignerModel>(
                            json,
                            options
                        );

                    return
                        formDesigner?.Tabs
                        ??
                        new List<FormDesignerModel.FormDesignerTabModel>();
                }

                throw new JsonException(
                    "ساختار JSON فرم نامعتبر است."
                );
            }
            catch (JsonException ex)
            {
                throw new Exception(
                    "خطا در خواندن FormDesigner JSON.",
                    ex
                );
            }
        }

    }


}
