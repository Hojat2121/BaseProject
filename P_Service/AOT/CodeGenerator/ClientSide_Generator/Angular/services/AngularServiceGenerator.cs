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

            string mainPath =
                @"G:\SafahanProject\Project2025\AOT2025";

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

        private string GenerateServiceTs(
            List_SelectModel_Entity entity)
        {
            /*
             * EntityEnName
             * -------------------------
             * Pol
             *
             * Entity Class
             * -------------------------
             * PolMainModel
             *
             * Service Class
             * -------------------------
             * PolService
             *
             * camelCase
             * -------------------------
             * pol
             *
             * Model variable
             * -------------------------
             * polMainModel
             *
             * Service variable
             * -------------------------
             * polService
             *
             * File name
             * -------------------------
             * pol
             */

            string entityEnName =
                entity.EntityEnName;

            // -----------------------------------------
            // PascalCase / Class Name
            // Pol
            // -----------------------------------------
            string entityClassName = entity.EntityEnNameUpper;

            // -----------------------------------------
            // Class
            // PolMainModel
            // -----------------------------------------
            string modelClassName =
                $"{entityClassName}MainModel";

            // -----------------------------------------
            // Class
            // PolService
            // -----------------------------------------
            string serviceClassName =
                $"{entityClassName}Service";

            // -----------------------------------------
            // camelCase
            // pol
            // -----------------------------------------
 

            // -----------------------------------------
            // kebab-case
            // pol
            // -----------------------------------------
            string fileName =
                entity.EntityEnNameLower;

            // -----------------------------------------
            // Variable
            // polMainModel
            // -----------------------------------------
            string modelVariableName =
                $"{entity.EntityEnNameLower}MainModel";

            var ts = new StringBuilder();

            // =========================================================
            // Imports
            // =========================================================

            ts.AppendLine(
                "import { Injectable } from '@angular/core';");

            ts.AppendLine(
                $"import {{ {modelClassName} }} " +
                $"from '../models/{fileName}-main-model';");

            ts.AppendLine(
                "import { EntityShowManagmentService } " +
                "from '../../../../shared/components/sfn-tab-container/sfn-entity-show-managment-service';");

            ts.AppendLine(
                "import { SfnServerPortService } " +
                "from '../../../../shared/public-service';");

            ts.AppendLine(
                "import { ResponseModel } " +
                "from '../../../../shared/public-models';");

            ts.AppendLine();

            // =========================================================
            // Injectable
            // =========================================================

            ts.AppendLine("@Injectable({");
            ts.AppendLine("  providedIn: 'root'");
            ts.AppendLine("})");

            // =========================================================
            // Class
            // =========================================================

            ts.AppendLine(
                $"export class {serviceClassName} {{");

            ts.AppendLine();

            // =========================================================
            // Constructor
            // =========================================================

            ts.AppendLine("  constructor(");

            ts.AppendLine(
                "    private sfnServerPortService: SfnServerPortService,");

            ts.AppendLine(
                "    private entityShowManagmentService: EntityShowManagmentService,");

            ts.AppendLine("  ) { }");

            ts.AppendLine();

            // =========================================================
            // URLs
            // =========================================================

            ts.AppendLine(
                $"  public listUrl = " +
                $"'api/{entity.ModuleFolderNameLower}/{fileName}/List{entityClassName}';");

            ts.AppendLine(
                $"  public comboBoxListUrl = " +
                $"'api/{entity.ModuleFolderNameLower}/{fileName}/List{entityClassName}ForComboBox';");

            ts.AppendLine();

            // =========================================================
            // Report
            // =========================================================

            ts.AppendLine(
                $"  getViewReportTokenForFormList(" +
                $"{modelVariableName}: {modelClassName}) {{");

            ts.AppendLine(
                "    return this.sfnServerPortService.post(");

            ts.AppendLine(
                $"      'api/{entity.ModuleFolderNameLower}/{fileName}/ViewReportList',");

            ts.AppendLine(
                $"      {modelVariableName}");

            ts.AppendLine(
                "    );");

            ts.AppendLine("  }");

            ts.AppendLine();

            // =========================================================
            // Show Form
            // =========================================================

            ts.AppendLine("  /**");
            ts.AppendLine(
                $"   * نمایش فرم {entity.EntityName}");
            ts.AppendLine("   */");

            ts.AppendLine();

            ts.AppendLine("  async showForm(");

            ts.AppendLine(
                $"    {modelVariableName}: {modelClassName} | null,");

            ts.AppendLine(
                "    parentList: any,");

            ts.AppendLine(
                "    isShowInTab: boolean = true");

            ts.AppendLine("  ) {");

            ts.AppendLine();

            ts.AppendLine(
                $"    let modalTitle = '{entity.EntityName} جدید';");

            ts.AppendLine();

            // Edit
            ts.AppendLine(
                $"    if ({modelVariableName}?.recordID) {{");

            ts.AppendLine();

            ts.AppendLine(
                "      const responseModel: ResponseModel | null =");

            ts.AppendLine(
                $"        await this.get{entityClassName}List({{");

            ts.AppendLine(
                $"          recordID: {modelVariableName}.recordID");

            ts.AppendLine(
                "        });");

            ts.AppendLine();

            ts.AppendLine(
                "      if (responseModel?.selectedList?.length) {");

            ts.AppendLine();

            ts.AppendLine(
                $"        {modelVariableName} = " +
                "responseModel.selectedList[0];");

            ts.AppendLine();

            ts.AppendLine(
                $"        modalTitle = 'ویرایش ' + " +
                $"({modelVariableName}?.{entity.EntityEnNameLower}Name ?? '');");

            ts.AppendLine(
                "      }");

            ts.AppendLine();

            ts.AppendLine("    }");
            ts.AppendLine("    else {");

            ts.AppendLine();

            ts.AppendLine(
                $"      if (!{modelVariableName}) {{");

            ts.AppendLine(
                $"        {modelVariableName} = " +
                "this.getDefaultModel();");

            ts.AppendLine(
                "      }");

            ts.AppendLine(
                "    }");

            ts.AppendLine();

            // Show modal/tab
            ts.AppendLine(
                "    this.entityShowManagmentService.showTabOrModal({");

            ts.AppendLine(
                "      isShowInTab: isShowInTab,");

            ts.AppendLine(
                "      title: modalTitle,");

            ts.AppendLine(
                $"      componentName: '{fileName}-form',");

            ts.AppendLine(
                "      parentList: parentList,");

            ts.AppendLine(
                $"      mainModel: {modelVariableName} ?? " +
                "this.getDefaultModel()");

            ts.AppendLine(
                "    });");

            ts.AppendLine();

            ts.AppendLine(
                "  }");

            ts.AppendLine();

            // =========================================================
            // List
            // =========================================================

            ts.AppendLine("  /**");
            ts.AppendLine(
                $"   * دریافت لیست {entity.EntityName} ها");
            ts.AppendLine("   */");

            ts.AppendLine();

            ts.AppendLine(
                $"  get{entityClassName}List(" +
                $"{modelVariableName}: Partial<{modelClassName}>) {{");

            ts.AppendLine();

            ts.AppendLine(
                "    return this.sfnServerPortService.post(");

            ts.AppendLine(
                $"      'api/{entity.ModuleFolderNameLower}/{fileName}/List{entityClassName}',");

            ts.AppendLine(
                $"      {modelVariableName}");

            ts.AppendLine(
                "    );");

            ts.AppendLine(
                "  }");

            ts.AppendLine();

            // =========================================================
            // Delete
            // =========================================================

            ts.AppendLine("  /**");
            ts.AppendLine(
                $"   * حذف {entity.EntityName}");
            ts.AppendLine("   */");

            ts.AppendLine();

            ts.AppendLine(
                $"  delete{entityClassName}(" +
                "recordID: string | null) {");

            ts.AppendLine();

            ts.AppendLine(
                "    return this.sfnServerPortService.post(");

            ts.AppendLine(
                $"      'api/{entity.ModuleFolderNameLower}/{fileName}/" +
                $"Delete{entityClassName}',");

            ts.AppendLine(
                "      { recordID: recordID }");

            ts.AppendLine(
                "    );");

            ts.AppendLine(
                "  }");

            ts.AppendLine();

            // =========================================================
            // Update
            // =========================================================

            ts.AppendLine("  /**");
            ts.AppendLine(
                $"   * بروزرسانی {entity.EntityName}");
            ts.AppendLine("   */");

            ts.AppendLine();

            ts.AppendLine(
                $"  update{entityClassName}(" +
                $"{modelVariableName}: Partial<{modelClassName}>) {{");

            ts.AppendLine();

            ts.AppendLine(
                $"    let req: ResponseModel = " +
                $"this.validateModel({modelVariableName});");

            ts.AppendLine();

            ts.AppendLine(
                "    if (req.resultTypeCode != 0) return req;");

            ts.AppendLine();

            ts.AppendLine(
                "    return this.sfnServerPortService.post(");

            ts.AppendLine(
                $"      'api/{entity.ModuleFolderNameLower}/{fileName}/" +
                $"Update{entityClassName}',");

            ts.AppendLine(
                $"      {modelVariableName}");

            ts.AppendLine(
                "    );");

            ts.AppendLine(
                "  }");

            ts.AppendLine();

            // =========================================================
            // Insert
            // =========================================================

            ts.AppendLine("  /**");
            ts.AppendLine(
                $"   * درج {entity.EntityName} جدید");
            ts.AppendLine("   */");

            ts.AppendLine();

            ts.AppendLine(
                $"  insert{entityClassName}(" +
                $"{modelVariableName}: Partial<{modelClassName}>) {{");

            ts.AppendLine();

            ts.AppendLine(
                $"    let req: ResponseModel = " +
                $"this.validateModel({modelVariableName});");

            ts.AppendLine();

            ts.AppendLine(
                "    if (req.resultTypeCode != 0) return req;");

            ts.AppendLine();

            ts.AppendLine(
                "    return this.sfnServerPortService.post(");

            ts.AppendLine(
                $"      'api/{entity.ModuleFolderNameLower}/{fileName}/" +
                $"Insert{entityClassName}',");

            ts.AppendLine(
                $"      {modelVariableName}");

            ts.AppendLine(
                "    );");

            ts.AppendLine(
                "  }");

            ts.AppendLine();

            // =========================================================
            // Default Model
            // =========================================================

            ts.AppendLine("  /**");
            ts.AppendLine("   * مدل پیش‌فرض");
            ts.AppendLine("   */");

            ts.AppendLine();

            ts.AppendLine(
                $"  getDefaultModel(): {modelClassName} {{");

            // IMPORTANT:
            // Variable = camelCase
            // Class = PascalCase
            //
            // Pol:
            // const polMainModel = new PolMainModel();

            ts.AppendLine(
                $"    const {modelVariableName} = " +
                $"new {modelClassName}();");

            ts.AppendLine();

            ts.AppendLine(
                $"    {modelVariableName}.isActive = true;");

            ts.AppendLine();

            ts.AppendLine(
                $"    return {modelVariableName};");

            ts.AppendLine(
                "  }");

            ts.AppendLine();

            // =========================================================
            // Validate
            // =========================================================

            ts.AppendLine("  /**");
            ts.AppendLine("   * اعتبارسنجی مدل");
            ts.AppendLine("   */");

            ts.AppendLine();

            ts.AppendLine(
                $"  validateModel(" +
                $"mainModel: Partial<{modelClassName}>): ResponseModel {{");

            ts.AppendLine();

            ts.AppendLine(
                "    const responseModel = new ResponseModel();");

            ts.AppendLine();

            ts.AppendLine(
                "    responseModel.resultMessageList.push(" +
                "'عملیات باموفقیت انجام گردید.');");

            ts.AppendLine();

            ts.AppendLine(
                "    responseModel.resultTypeCode = 0;");

            ts.AppendLine();

            ts.AppendLine(
                "    // اعتبارسنجی فیلدهای اجباری این Entity");

            ts.AppendLine();

            ts.AppendLine(
                "    if (responseModel.resultTypeCode !== 0) {");

            ts.AppendLine();

            ts.AppendLine(
                "      responseModel.resultMessageList[0] = " +
                "'عملیات انجام نگرفت';");

            ts.AppendLine();

            ts.AppendLine(
                "    }");

            ts.AppendLine();

            ts.AppendLine(
                "    return responseModel;");

            ts.AppendLine(
                "  }");

            ts.AppendLine();

            // =========================================================
            // End Class
            // =========================================================

            ts.AppendLine("}");

            return ts.ToString();
        }

        // =============================================================
        // Name Helpers
        // =============================================================

    }
}