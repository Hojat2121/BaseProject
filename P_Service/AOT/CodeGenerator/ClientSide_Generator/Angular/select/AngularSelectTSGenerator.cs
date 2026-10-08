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

namespace P_Service.AOT.CodeGenerator.ClientSide_Generator.Angular
{
    public class AngularSelectTSGenerator
    {

        private readonly RequestContext _request;
        public AngularSelectTSGenerator(RequestContext request)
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
            string html = GenerateSelectTs(entity);

            // مسیر فایل HTML
            string htmlFilePath =
                Path.Combine(
                    htmlPath,
                    $"{entity.EntityEnNameLower}-select.component.ts"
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


        private string GenerateSelectTs(List_SelectModel_Entity entity)
        {
            var generalTools = new GeneralTools(_request);

            //var entityName = entity.EntityEnName;                         // Info
            //var entityNameCamel = generalTools.ToCamelCase(entityName);   // info
            //var entityNameKebab = generalTools.ToCamelCase(entityName);   // info
            var entityClassName = $"{entity.EntityEnNameUpper}SelectComponent";         // InfoSelectComponent
            var serviceClassName = $"{entity.EntityEnNameUpper}Service";                // InfoService

            var ts = new StringBuilder();

            ts.AppendLine("import { Component, EventEmitter, Input, Output } from '@angular/core';");
            ts.AppendLine(
                $"import {{ {serviceClassName} }} from '../../services/{entity.EntityEnNameLower}.service';");
            ts.AppendLine(
                "import { SfnSelectBoxComponent } from '../../../../../shared/components/sfn-select-box/sfn-select-box.component';");

            ts.AppendLine();

            ts.AppendLine("@Component({");
            ts.AppendLine($"  selector: '{entity.EntityEnNameLower}-select',");
            ts.AppendLine("  standalone: true,");
            ts.AppendLine("  imports: [");
            ts.AppendLine("    SfnSelectBoxComponent");
            ts.AppendLine("  ],");
            ts.AppendLine($"  templateUrl: './{entity.EntityEnNameLower}-select.component.html',");
            ts.AppendLine($"  styleUrl: './{entity.EntityEnNameLower}-select.component.css'");
            ts.AppendLine("})");

            ts.AppendLine($"export class {entityClassName} {{");
            ts.AppendLine();

            ts.AppendLine("  constructor(");
            ts.AppendLine($"    private {entity.EntityEnNameLower}Service: {serviceClassName}");
            ts.AppendLine("  ) {");
            ts.AppendLine("  }");

            ts.AppendLine();
            ts.AppendLine();
            ts.AppendLine("  // ---------------------------------------------------------");
            ts.AppendLine("  // Select");
            ts.AppendLine("  // ---------------------------------------------------------");
            ts.AppendLine();

            ts.AppendLine(
                $"  @Input() displayExpr: string = '{entity.EntityEnNameLower}Name';");

            ts.AppendLine();
            ts.AppendLine(
                "  @Input() valueExpr: string = 'recordID';");

            ts.AppendLine();
            ts.AppendLine(
                "  @Input() ngModelValue: any = null;");

            ts.AppendLine();
            ts.AppendLine(
                "  @Output() ngModelValueChange = new EventEmitter<any>();");

            ts.AppendLine();
            ts.AppendLine();
            ts.AppendLine("  // fast filter with attr");
            ts.AppendLine();
            ts.AppendLine("  // ---------------------------------------------------------");
            ts.AppendLine("  // Filter");
            ts.AppendLine("  // ---------------------------------------------------------");
            ts.AppendLine();

            ts.AppendLine("  /**");
            ts.AppendLine("   * فیلتر اولیه برای Add");
            ts.AppendLine("   *");
            ts.AppendLine("   * مثال:");
            ts.AppendLine("   * {");
            ts.AppendLine("   *   ...");
            ts.AppendLine("   * }");
            ts.AppendLine("   */");
            ts.AppendLine(
                "  @Input() filterModel: any = {};");

            ts.AppendLine();
            ts.AppendLine();
            ts.AppendLine("  // ---------------------------------------------------------");
            ts.AppendLine("  // State");
            ts.AppendLine("  // ---------------------------------------------------------");
            ts.AppendLine();

            ts.AppendLine(
                "  @Input() disabled: boolean = false;");

            ts.AppendLine();
            ts.AppendLine(
                "  apiUrl: string = '';");

            ts.AppendLine();
            ts.AppendLine("  /**");
            ts.AppendLine("   * آخرین رکورد انتخاب شده");
            ts.AppendLine("   *");
            ts.AppendLine("   * onselected از SfnSelectBoxComponent");
            ts.AppendLine("   * کل object رکورد را برمی‌گرداند.");
            ts.AppendLine("   */");
            ts.AppendLine(
                "  selectedItem: any = null;");

            ts.AppendLine();
            ts.AppendLine();
            ts.AppendLine("  // ---------------------------------------------------------");
            ts.AppendLine("  // Events");
            ts.AppendLine("  // ---------------------------------------------------------");
            ts.AppendLine();

            ts.AppendLine(
                "  @Output() onselected = new EventEmitter<object>();");

            ts.AppendLine();
            ts.AppendLine();
            ts.AppendLine("  // ---------------------------------------------------------");
            ts.AppendLine("  // Init");
            ts.AppendLine("  // ---------------------------------------------------------");
            ts.AppendLine();

            ts.AppendLine("  ngOnInit(): void {");
            ts.AppendLine();
            ts.AppendLine(
                $"    this.apiUrl = this.{entity.EntityEnNameLower}Service.listUrl;");
            ts.AppendLine();
            ts.AppendLine("  }");

            ts.AppendLine();
            ts.AppendLine();
            ts.AppendLine("  // ---------------------------------------------------------");
            ts.AppendLine("  // Select Event");
            ts.AppendLine("  // ---------------------------------------------------------");
            ts.AppendLine();

            ts.AppendLine("  onselectedInner(item: any): void {");
            ts.AppendLine();
            ts.AppendLine(
                "    this.selectedItem = item ?? null;");
            ts.AppendLine();
            ts.AppendLine(
                "    this.onselected.emit(item);");
            ts.AppendLine();
            ts.AppendLine("  }");

            ts.AppendLine();
            ts.AppendLine();
            ts.AppendLine("  // ---------------------------------------------------------");
            ts.AppendLine("  // Edit");
            ts.AppendLine("  // ---------------------------------------------------------");
            ts.AppendLine();

            ts.AppendLine("  edit(): void {");
            ts.AppendLine("    debugger;");
            ts.AppendLine();
            ts.AppendLine("    if (this.ngModelValue == null) {");
            ts.AppendLine("      return;");
            ts.AppendLine("    }");
            ts.AppendLine();
            ts.AppendLine();
            ts.AppendLine("    const mainModelFilter = {");
            ts.AppendLine("      recordID: this.ngModelValue");
            ts.AppendLine("    };");
            ts.AppendLine();
            ts.AppendLine();
            ts.AppendLine($"    this.{entity.EntityEnNameLower}Service");
            ts.AppendLine("      .get" + entity.EntityEnNameUpper + "List(mainModelFilter)");
            ts.AppendLine("      .then((data: any) => {");
            ts.AppendLine("        if (data?.selectedList?.length > 0) {");
            ts.AppendLine($"          this.{entity.EntityEnNameLower}Service.showForm(");
            ts.AppendLine("            data.selectedList[0],");
            ts.AppendLine("            null,false");
            ts.AppendLine("          );");
            ts.AppendLine("        }");
            ts.AppendLine("      });");
            ts.AppendLine();
            ts.AppendLine("  }");

            ts.AppendLine();
            ts.AppendLine();
            ts.AppendLine("  // ---------------------------------------------------------");
            ts.AppendLine("  // Add");
            ts.AppendLine("  // ---------------------------------------------------------");
            ts.AppendLine();

            ts.AppendLine("  add(): void {");
            ts.AppendLine("    debugger;");
            ts.AppendLine("    /**");
            ts.AppendLine("     * کپی مستقل از filterModel");
            ts.AppendLine("     * تا object اصلی parent تغییر نکند.");
            ts.AppendLine("     */");
            ts.AppendLine("    const mainModelFilter = {");
            ts.AppendLine("      ...this.filterModel");
            ts.AppendLine("    };");
            ts.AppendLine();
            ts.AppendLine();
            ts.AppendLine($"    this.{entity.EntityEnNameLower}Service.showForm(");
            ts.AppendLine("      mainModelFilter,");
            ts.AppendLine("      null,false");
            ts.AppendLine("    );");
            ts.AppendLine();
            ts.AppendLine("  }");

            ts.AppendLine();
            ts.AppendLine("}");

            return ts.ToString();
        }

    }
}
