using P_DAL;
using P_Model;
using P_Service.GeneralService;
using P_Service.Report.Entity;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace P_Service.AOT.CodeGenerator.ClientSide_Generator.Angular.services
{
    internal class AngularServiceGenerator
    {
        private readonly RequestContext _request;

        public AngularServiceGenerator(RequestContext request)
        {
            DapperDALObj = new DapperDAL(request);
            GeneralToolsObj = new GeneralTools(request);
            _request = request;
        }

        private DapperDAL DapperDALObj;
        private GeneralTools GeneralToolsObj;

        internal async Task<mdlResponse<List_SelectModel_Entity>> GeneratCode(
            List_SelectModel_Entity entity, List<List_SelectModel_EntityField> entityFields)
        {

            string mainPath = await GeneralToolsObj.GetProjectPath();

            string servicePath =
                Path.Combine(
                    mainPath,
                    "P_UI",
                    "ClientApp",
                    "src",
                    "app",
                    "features",
                    entity.ModuleFolderNameLower,
                    entity.EntityEnNameLower,
                    "services"
                );

            Directory.CreateDirectory(servicePath);

            // تولید TypeScript Service
            string serviceCode =
                GenerateServiceTs(entity);

            // مثال:
            // PolService
            // pol.service.ts
            string serviceFilePath =
                Path.Combine(
                    servicePath,
                    $"{entity.EntityEnNameLower}.service.ts"
                );

            await File.WriteAllTextAsync(
                serviceFilePath,
                serviceCode,
                Encoding.UTF8
            );

            return new mdlResponse<List_SelectModel_Entity>()
            {
                ResultTypeCode = 0,

                SelectedList =
                    new List<List_SelectModel_Entity>()
                    {
                        entity
                    }
            };
        }



        public string GenerateServiceTs(List_SelectModel_Entity entity)
        {




            string entityClassName = entity.EntityEnNameUpper;
            string modelClassName = $"{entityClassName}MainModel";
            string serviceClassName = $"{entityClassName}Service";
            string fileName = entity.EntityEnNameLower;
            string modelVariableName = $"{fileName}MainModel";
            string moduleName = entity.ModuleFolderNameLower;


            // متدهای مخصوص جدول واسط
            string linkTableMethods = string.Empty;
            if (entity.IsLinkTable == true)
            {
                linkTableMethods = $$"""

insertByAppend{{entity.LinkEntity1EnNameUpper}}(appendModel: MdlEntityAppend) {
  return this.sfnServerPortService.post(
    'api/{{entity.ModuleFolderNameLower}}/{{entity.EntityEnNameLower}}/InsertByAppend{{entity.LinkEntity1EnNameLower}}',
    appendModel
  );
}

insertByAppend{{entity.LinkEntity2EnNameUpper}}(appendModel: MdlEntityAppend) {
  return this.sfnServerPortService.post(
    'api/{{entity.ModuleFolderNameLower}}/{{entity.EntityEnNameLower}}/InsertByAppend{{entity.LinkEntity2EnNameLower}}',
    appendModel
  );
}


deleteByDisAppend(disAppendModel: MdlEntityAppend) {
  return this.sfnServerPortService.post(
    'api/{{entity.ModuleFolderNameLower}}/{{entity.EntityEnNameLower}}/DeleteByDisAppend',
    disAppendModel
  );
}


async showListAppend{{entity.LinkEntity1EnNameUpper}}(
  {{entity.EntityEnNameLower}}MainModel: {{entity.EntityEnNameUpper}}MainModel | null,
  parentList: any,
  isShowInTab: boolean = true
) {
  debugger;
  this.entityShowManagmentService.showTabOrModal({
    isShowInTab: isShowInTab,
    title: '{{entity.LinkEntity1Name}}' + ' منتصب به ' + ({{entity.EntityEnNameLower}}MainModel?.{{entity.EntityEnNameLower}}Name ?? ''),
    componentName: '{{entity.EntityEnNameLower}}-list-append-{{entity.LinkEntity1EnNameLower}}',
    parentList: parentList,
    mainModel: {{entity.EntityEnNameLower}}MainModel ?? this.getDefaultModel()
  });

}


async showListAppend{{entity.LinkEntity2EnNameUpper}}(
  {{entity.EntityEnNameLower}}MainModel: {{entity.EntityEnNameUpper}}MainModel | null,
  parentList: any,
  isShowInTab: boolean = true
) {
  debugger;
  this.entityShowManagmentService.showTabOrModal({
    isShowInTab: isShowInTab,
    title: '{{entity.LinkEntity2Name}}' + ' منتصب به ' + ({{entity.EntityEnNameLower}}MainModel?.{{entity.EntityEnNameLower}}Name ?? ''),
    componentName: '{{entity.EntityEnNameLower}}-list-append-{{entity.LinkEntity2EnNameLower}}',
    parentList: parentList,
    mainModel: {{entity.EntityEnNameLower}}MainModel ?? this.getDefaultModel()
  });

}

""";
            }

            return $$"""
import { Injectable } from '@angular/core';
import { {{modelClassName}} } from '../models/{{fileName}}-main-model';
import { EntityShowManagmentService } from '../../../../shared/components/sfn-tab-container/sfn-entity-show-managment-service';
import { SfnServerPortService } from '../../../../shared/public-service';
import { {{(entity.IsLinkTable ? "MdlEntityAppend, " : "")}}ResponseModel } from '../../../../shared/public-models';

@Injectable({
  providedIn: 'root'
})
export class {{serviceClassName}} {

  constructor(
    private sfnServerPortService: SfnServerPortService,
    private entityShowManagmentService: EntityShowManagmentService,
  ) { }

  {{linkTableMethods}}

  public listUrl = 'api/{{moduleName}}/{{fileName}}/List{{entityClassName}}';
  public comboBoxListUrl = 'api/{{moduleName}}/{{fileName}}/List{{entityClassName}}ForComboBox';

  getViewReportTokenForFormList({{modelVariableName}}: {{modelClassName}}) {
    return this.sfnServerPortService.post(
      'api/{{moduleName}}/{{fileName}}/ViewReportList',
      {{modelVariableName}}
    );
  }

  /**
   * نمایش فرم {{entity.EntityName}}
   */

  async showForm(
    {{modelVariableName}}: {{modelClassName}} | null,
    parentList: any,
    isShowInTab: boolean = true
  ) {

    let modalTitle = '{{entity.EntityName}} جدید';

    if ({{modelVariableName}}?.recordID) {

      const responseModel: ResponseModel | null =
        await this.get{{entityClassName}}List({
          recordID: {{modelVariableName}}.recordID
        });

      if (responseModel?.selectedList?.length) {

        {{modelVariableName}} =
          responseModel.selectedList[0];

        modalTitle = 'ویرایش ' +
          ({{modelVariableName}}?.{{fileName}}Name ?? '');

      }

    }
    else {

      if (!{{modelVariableName}}) {
        {{modelVariableName}} = this.getDefaultModel();
      }

    }

    this.entityShowManagmentService.showTabOrModal({
      isShowInTab: isShowInTab,
      title: modalTitle,
      componentName: '{{fileName}}-form',
      parentList: parentList,
      mainModel: {{modelVariableName}} ?? this.getDefaultModel()
    });

  }

 /**
   * نمایش لیست {{entity.EntityName}}
   */

  async showList(
    {{modelVariableName}}: {{modelClassName}} | null,
    parentList: any,
    isShowInTab: boolean = true
  ) {

    let modalTitle = '{{entity.EntityName}} لیست';

    if ({{modelVariableName}}?.recordID) {

      const responseModel: ResponseModel | null =
        await this.get{{entityClassName}}List({
          recordID: {{modelVariableName}}.recordID
        });

      if (responseModel?.selectedList?.length) {

        {{modelVariableName}} =
          responseModel.selectedList[0];

        modalTitle = ' های ' +
          ({{modelVariableName}}?.{{fileName}}Name ?? '');

      }

    }
    else {

      if (!{{modelVariableName}}) {
        {{modelVariableName}} = this.getDefaultModel();
      }

    }

    this.entityShowManagmentService.showTabOrModal({
      isShowInTab: isShowInTab,
      title: modalTitle,
      componentName: '{{fileName}}-list',
      parentList: parentList,
      mainModel: {{modelVariableName}} ?? this.getDefaultModel()
    });

  }

  /**
   * دریافت لیست {{entity.EntityName}} ها
   */

  get{{entityClassName}}List({{modelVariableName}}: Partial<{{modelClassName}}>) {

    return this.sfnServerPortService.post(
      'api/{{moduleName}}/{{fileName}}/List{{entityClassName}}',
      {{modelVariableName}}
    );
  }

  /**
   * حذف {{entity.EntityName}}
   */

  delete{{entityClassName}}(recordID: string | null) {

    return this.sfnServerPortService.post(
      'api/{{moduleName}}/{{fileName}}/Delete{{entityClassName}}',
      { recordID: recordID }
    );
  }

  /**
   * بروزرسانی {{entity.EntityName}}
   */

  update{{entityClassName}}({{modelVariableName}}: Partial<{{modelClassName}}>) {

    let req: ResponseModel =
      this.validateModel({{modelVariableName}});

    if (req.resultTypeCode != 0) return req;

    return this.sfnServerPortService.post(
      'api/{{moduleName}}/{{fileName}}/Update{{entityClassName}}',
      {{modelVariableName}}
    );
  }

  /**
   * درج {{entity.EntityName}} جدید
   */

  insert{{entityClassName}}({{modelVariableName}}: Partial<{{modelClassName}}>) {

    let req: ResponseModel =
      this.validateModel({{modelVariableName}});

    if (req.resultTypeCode != 0) return req;

    return this.sfnServerPortService.post(
      'api/{{moduleName}}/{{fileName}}/Insert{{entityClassName}}',
      {{modelVariableName}}
    );
  }

  /**
   * مدل پیش‌فرض
   */

  getDefaultModel(): {{modelClassName}} {

    const {{modelVariableName}} = new {{modelClassName}}();

    {{modelVariableName}}.isActive = true;

    return {{modelVariableName}};
  }

  /**
   * اعتبارسنجی مدل
   */

  validateModel(mainModel: Partial<{{modelClassName}}>): ResponseModel {

    const responseModel = new ResponseModel();

    responseModel.resultMessageList.push(
      'عملیات باموفقیت انجام گردید.');

    responseModel.resultTypeCode = 0;

    // اعتبارسنجی فیلدهای اجباری این Entity

    if (responseModel.resultTypeCode !== 0) {

      responseModel.resultMessageList[0] =
        'عملیات انجام نگرفت';

    }

    return responseModel;
  }

}
""";
        }


        // =============================================================
        // Name Helpers
        // =============================================================

    }
}
