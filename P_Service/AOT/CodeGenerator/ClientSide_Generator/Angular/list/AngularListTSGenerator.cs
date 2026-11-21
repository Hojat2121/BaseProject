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
    public class AngularListTSGenerator
    {

        private readonly RequestContext _request;
        public AngularListTSGenerator(RequestContext request)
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
                    $"{entity.EntityEnNameLower}-list"
                );

            // اگر پوشه وجود نداشت، ایجادش کن
            Directory.CreateDirectory(htmlPath);

            // تولید HTML
            string html =await  GenerateListTs(entity, entityFields);

            // مسیر فایل HTML
            string htmlFilePath =
                Path.Combine(
                    htmlPath,
                    $"{entity.EntityEnNameLower}-list.component.ts"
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



        private async Task<string> GenerateListTs(
            List_SelectModel_Entity entity,
            List<List_SelectModel_EntityField> entityFields)
        {
            string entityName = entity.EntityEnNameLower;
            string entityNameUpper = entity.EntityEnNameUpper;
            string modelName = $"{entityNameUpper}MainModel";
            string serviceName = $"{entityNameUpper}Service";
            string componentName = $"{entityNameUpper}ListComponent";

            var ts = new StringBuilder();

            ts.Append(
                $$"""
        import { ChangeDetectorRef, Component, EventEmitter, Input, OnInit, Output, ViewChild } from '@angular/core';
        import { SfnDataGridComponent } from '../../../../../shared/components/sfn-data-grid/sfn-data-grid.component';
        import { {{serviceName}} } from '../../services/{{entityName}}.service';
        import { {{modelName}} } from '../../models/{{entityName}}-main-model';
        import { SfnToolbarComponent } from '../../../../../shared/components/sfn-toolbar/sfn-toolbar.component';
        import { SfnSearchBoxComponent } from '../../../../../shared/components/sfn-search-box/sfn-search-box.component';
        import { ResponseHandlerService } from '../../../../../shared/public-service/sfnResponseHandlerService';
        import { SlideInOutAnimation } from '../../../../../shared/public-animations/animationSlideInOut';
        import { FormsModule } from '@angular/forms';
        import { SfnReportService } from '../../../../../shared/public-service/sfnReport.service';
        import { BrowserStorageService } from '../../../../../shared/public-service/security/browser-storage.service';

        @Component({
          selector: '{{entityName}}-list',
          standalone: true,
          imports: [
            FormsModule,
            SfnDataGridComponent,
            SfnToolbarComponent,
            SfnSearchBoxComponent
          ],
          animations: [SlideInOutAnimation],
          templateUrl: './{{entityName}}-list.component.html'
        })
        export class {{componentName}} implements OnInit {

          constructor(
            private {{entityName}}Service: {{serviceName}},
            private responseHandler: ResponseHandlerService,
            private cdr: ChangeDetectorRef,
            private sfnReportService: SfnReportService,
            private cookieService: BrowserStorageService
          ) { }

          @ViewChild(SfnDataGridComponent) dataGrid!: SfnDataGridComponent;

          @Input() mainModel: {{modelName}} = new {{modelName}}();
          @Output() mainModelChange = new EventEmitter();

          @Input() parentList: any;

          @Input() filterModel: {{modelName}} = new {{modelName}}();
          apiUrl: string | null = '';
          selectedRow: any = null;
          filterIsRed: boolean = false;
          isCollapsedLinkDiv: boolean = true;

          filterDivShowState: string | null = 'out';
          linkDivShowState: string | null = 'left';

          toolbars: any[] = [];

          linksBtn = [
            {
              title: 'لینک',
              icon: 'fas fa-filter',
              iconColor: null,
              hidden: false,
              onClick: () => {
              }
            }
          ];

        """
            ); 

            GenerateFilterToolbars(ts, entity);

            ts.AppendLine();

           await  GenerateColumns(ts, entity, entityFields);

            ts.Append(
                $$"""

          ngOnInit(): void {
            const U_Model: any = this.cookieService.getObject('U_Model');

            this.apiUrl = this.{{entityName}}Service.listUrl;

        """
            );

            GenerateListToolbars(ts, entity);

            ts.Append(
                """

          }

          onRowSelected(row: any): void {
            this.selectedRow = row;
          }

          onSearchChanged(value: string | null): void {
            this.filterModel.searchValue = value;
            this.dataGrid.loadData();
          }

          onRowDoubleClicked(row: any): void {
            this.
        """
            );

            ts.Append(entityName);
            ts.Append(
                """
        Service.showForm(row, this.dataGrid, false);
          }
        }
        """
            );

            return ts.ToString();
        }


        private void GenerateListToolbars(
    StringBuilder ts,
    List_SelectModel_Entity entity)
        {


            ts.AppendLine("    this.toolbars = [");

            // New
            ts.AppendLine("""
      {
        title: 'جدید',
        icon: 'fas fa-plus',
        iconColor: null,
        onClick: () => {
""");

            ts.AppendLine(
                $$"""          this.{{entity.EntityEnNameLower}}Service.showForm({ ...this.filterModel, isActive: true }, this.dataGrid, false);"""
                
                );

            ts.AppendLine("""
        }
      },
""");

            // Edit
            ts.AppendLine("""
      {
        title: 'ویرایش',
        icon: 'fas fa-pen',
        iconColor: null,
        onClick: () => {
          if (!this.selectedRow) {
            alert('لطفا یک رکورد را برای ویرایش انتخاب کنید.');
            return;
          }
""");

            ts.AppendLine(
                $"          this.{entity.EntityEnNameLower}Service.showForm(this.selectedRow, this.dataGrid, false);");

            ts.AppendLine("""
        }
      },
""");

            // Delete
            ts.AppendLine("""
      {
        title: 'حذف',
        icon: 'fas fa-trash-alt',
        iconColor: null,
        onClick: async () => {

          if (!this.selectedRow) {
            alert('لطفا یک رکورد را برای حذف انتخاب کنید.');
            return;
          }

""");

            ts.AppendLine(
                $"          let res: any | null = await this.{entity.EntityEnNameLower}Service.delete{entity.EntityEnNameUpper}(this.selectedRow.recordID);");

            ts.AppendLine("""
          this.responseHandler.handleResponse(res);
          this.dataGrid.loadData();
        }
      },
""");

            // Print
            ts.AppendLine("""
      {
        title: 'چاپ لیست',
        icon: 'fas fa-print',
        onClick: async () => {

""");

            ts.AppendLine(
                $"          let result: any | null = await this.{entity.EntityEnNameLower}Service.getViewReportTokenForFormList(this.filterModel);");

            ts.AppendLine("""
          if (result.resultTypeCode != 0)
            this.responseHandler.handleResponse(result);
          else
            this.sfnReportService.showReportViewer(
              result.selectedList[0].reportToken
            );
        }
      },
""");

            // Report designer
            ts.AppendLine("""
      {
        title: 'طراحی چاپ',
        icon: 'fas fa-pencil-ruler',
        hidden: U_Model.isSystem == false,
        onClick: async () => {

""");

            ts.AppendLine(
                $"          let result: any | null = await this.{entity.EntityEnNameLower}Service.getViewReportTokenForFormList(this.filterModel);");

            ts.AppendLine("""
          if (result.resultTypeCode != 0)
            this.responseHandler.handleResponse(result);
          else
            this.sfnReportService.showReportDesigner(
              result.selectedList[0].reportToken,
              result.selectedList[0].reportDesignRecordID
            );
        }
      },
""");

            // Excel
            ts.AppendLine("""
      {
        title: 'دریافت فایل اکسل',
        icon: 'fas fa-file-excel',
        onClick: async () => {

""");

            ts.AppendLine(
                $"          let result: any | null = await this.{entity.EntityEnNameLower}Service.getViewReportTokenForFormList(this.filterModel);");

            ts.AppendLine("""
          if (result.resultTypeCode != 0)
            this.responseHandler.handleResponse(result);
          else
            this.sfnReportService.exportToExcel(
              result.selectedList[0].reportToken
            );
        }
      },
""");

            // Refresh
            ts.AppendLine("""
      {
        title: 'بارگزاری',
        icon: 'fas fa-sync-alt',
        iconColor: null,
        onClick: () => {
          this.dataGrid.loadData();
        }
      }

""");

            ts.AppendLine("    ];");
        }

        private void GenerateFilterToolbars(StringBuilder ts, List_SelectModel_Entity entity)
        {
            ts.AppendLine($$"""
  filterToolbars = [
    {
      title: 'حذف فیلتر',
      icon: 'fas fa-filter',
      iconColor: null as string | null,
      hidden: true,
      onClick: (toolbar: any) => {

        toolbar.iconColor = null;
        toolbar.hidden = true;

        if (this.mainModel == null)
          this.filterModel = new {{entity.EntityEnNameUpper}}MainModel();
        else
          this.filterModel = { ...this.mainModel };

        this.filterIsRed = false;

        this.cdr.detectChanges();

        this.dataGrid.loadData();
      }
    },

    {
      title: 'اعمال فیلتر',
      icon: 'fas fa-check',
      hidden: true,
      onClick: (toolbar: any) => {

        this.filterToolbars[0].iconColor = 'red';
        this.filterToolbars[0].hidden = false;

        this.filterIsRed = true;

        this.cdr.detectChanges();

        this.dataGrid.loadData();
      }
    },

    {
      title: 'باز کردن قسمت فیلتر',
      icon: 'fas fa-chevron-down',
      onClick: (toolbar: any) => {

        toolbar.title = 'icon';

        if (this.filterDivShowState === 'out') {

          this.filterDivShowState = 'in';

          toolbar.icon = 'fas fa-chevron-up';
          toolbar.title = 'بستن قسمت فیلتر';

          this.filterToolbars[1].hidden = false;

        }
        else {

          this.filterDivShowState = 'out';

          toolbar.icon = 'fas fa-chevron-down';
          toolbar.title = 'بازکردن قسمت فیلتر';

          this.filterToolbars[1].hidden = true;
        }
      }
    },

    {
      title: 'بستن کردن قسمت لینک',
      icon: 'fas fa-chevron-left',
      hidden: this.linksBtn?.length === 0,
      onClick: (toolbar: any) => {

        toolbar.title = 'icon';

        if (this.isCollapsedLinkDiv === true) {

          this.isCollapsedLinkDiv = false;

          toolbar.icon = 'fas fa-chevron-right';
          toolbar.title = 'بازکردن قسمت لینک';

        }
        else {

          this.isCollapsedLinkDiv = true;

          toolbar.icon = 'fas fa-chevron-left';
          toolbar.title = 'بستن قسمت لینک';
        }
      }
    }
  ];
""");
        }


        private async Task GenerateColumns(StringBuilder ts, List_SelectModel_Entity entity, List<List_SelectModel_EntityField> entityFields)
        {

            var generalTools = new GeneralTools(_request);



            ts.AppendLine("  columns = [");

            // ستون اصلی Entity
            ts.AppendLine(
                $"    {{ field: '{entity.EntityEnNameLower}Name', " +
                $"headerName: 'نام', width: 150 }},");

            // ستون توضیحات
            ts.AppendLine(
                "    { field: 'description', headerName: 'توضیحات', flex: 1, minWidth: 200 },");

            // سایر ستون‌ها به صورت کامنت
            foreach (var field in entityFields ?? [])
            {


                // ستون اصلی و توضیحات دوباره اضافه نشوند
                if (field.EntityFieldEnNameLower == "description" || field.IsRelationship || field.EntityFieldEnName.IndexOf("RecordID") > 0)
                {
                    continue;
                }

                ts.AppendLine(
                    $"    //{{ field: '{field.EntityFieldEnNameLower}', " +
                    $"headerName: '{field.EntityFieldName}', width: 150 }},");
            }

            ts.AppendLine("  ];");
        }


    }
}
