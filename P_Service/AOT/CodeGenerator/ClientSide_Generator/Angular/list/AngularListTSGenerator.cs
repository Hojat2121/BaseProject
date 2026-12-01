using P_DAL;
using P_Model;
using P_Service.GeneralService;
using P_Service.Report.Entity;
using P_Service.Report.EntityField;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_Service.AOT.CodeGenerator.ClientSide_Generator.Angular
{
    public class AngularListTSGenerator
    {
        private readonly RequestContext _request;

        private DapperDAL DapperDALObj;
        private GeneralTools GeneralToolsObj;

        public AngularListTSGenerator(RequestContext request)
        {
            DapperDALObj = new DapperDAL(request);
            GeneralToolsObj = new GeneralTools(request);
            _request = request;
        }

        public async Task<mdlResponse<List_SelectModel_Entity>> Generat(
            List_SelectModel_Entity entity,
            List<List_SelectModel_EntityField> entityFields)
        {
            string mainPath = await GeneralToolsObj.GetProjectPath();

            string htmlPath = Path.Combine(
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

            Directory.CreateDirectory(htmlPath);

            string html = await GenerateListTs(entity, entityFields);

            string htmlFilePath = Path.Combine(
                htmlPath,
                $"{entity.EntityEnNameLower}-list.component.ts"
            );

            await File.WriteAllTextAsync(
                htmlFilePath,
                html,
                Encoding.UTF8
            );


            if(entity.IsLinkTable)
            {
                string importCode = $$"""
                    import { {{entity.EntityEnNameUpper}}MainModel } from '../../../{{entity.EntityEnNameLower}}/models/{{entity.EntityEnNameLower}}-main-model';
                    import { {{entity.EntityEnNameUpper}}Service } from '../../../{{entity.EntityEnNameLower}}/services/{{entity.EntityEnNameLower}}.service';
""";


                string constructorCode = $$"""
                     private {{entity.EntityEnNameLower}}Service: {{entity.EntityEnNameUpper}}Service
""";



                string buttonCode = $$"""
                            {
                              title: '{{entity.LinkEntity1Name}}',
                              icon: 'fas fa-filter',
                              iconColor: null,
                              hidden: false,
                              onClick: () => {
                                let {{entity.EntityEnNameLower}}MainModel: {{entity.EntityEnNameUpper}}MainModel = new {{entity.EntityEnNameUpper}}MainModel();
                                {{entity.EntityEnNameLower}}MainModel.{{entity.LinkEntity2EnNameLower}}RecordID = this.selectedRow?.recordID ?? null;
                                {{entity.EntityEnNameLower}}MainModel.{{entity.EntityEnNameLower}}Name = this.selectedRow?.{{entity.LinkEntity2EnNameLower}}Name ?? null;
                                this.{{entity.EntityEnNameLower}}Service.showListAppend{{entity.LinkEntity1EnNameUpper}}({{entity.EntityEnNameLower}}MainModel, null, false);
                              }
                            }
                        """;


                string filePath = Path.Combine(
                                mainPath,
                                "P_UI",
                                "ClientApp",
                                "src",
                                "app",
                                "features",
                                entity.LinkModuleFolder2NameLower,
                                entity.LinkEntity2EnNameLower,
                                "ui",
                                $"{entity.LinkEntity2EnNameLower}-list",
                                $"{entity.LinkEntity2EnNameLower}-list.component.ts"

                            );
                AddCodeToComponent(filePath, importCode, constructorCode, buttonCode);




                //-----------------------------------------------------------------------------------

                buttonCode = $$"""
                            {
                              title: '{{entity.LinkEntity2Name}}',
                              icon: 'fas fa-filter',
                              iconColor: null,
                              hidden: false,
                              onClick: () => {
                                let {{entity.EntityEnNameLower}}MainModel: {{entity.EntityEnNameUpper}}MainModel = new {{entity.EntityEnNameUpper}}MainModel();
                                {{entity.EntityEnNameLower}}MainModel.{{entity.LinkEntity1EnNameLower}}RecordID = this.selectedRow?.recordID ?? null;
                                {{entity.EntityEnNameLower}}MainModel.{{entity.EntityEnNameLower}}Name = this.selectedRow?.{{entity.LinkEntity1EnNameLower}}Name ?? null;
                                this.{{entity.EntityEnNameLower}}Service.showListAppend{{entity.LinkEntity2EnNameUpper}}({{entity.EntityEnNameLower}}MainModel, null, false);
                              }
                            }
                        """;


                     filePath = Path.Combine(
                                mainPath,
                                "P_UI",
                                "ClientApp",
                                "src",
                                "app",
                                "features",
                                entity.LinkModuleFolder1NameLower,
                                entity.LinkEntity1EnNameLower,
                                "ui",
                                $"{entity.LinkEntity1EnNameLower}-list",
                                $"{entity.LinkEntity1EnNameLower}-list.component.ts"
                            );
                AddCodeToComponent(filePath, importCode, constructorCode, buttonCode);
            }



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
                    private cookieService: BrowserStorageService,
                  ) { }

                  @ViewChild(SfnDataGridComponent) dataGrid!: SfnDataGridComponent;

                  @Input() mainModel: {{modelName}} = new {{modelName}}();
                  @Output() mainModelChange = new EventEmitter();
                  @Output() rowSelected = new EventEmitter<any>();
                  @Output() onSelectedRowsChange = new EventEmitter<any>();
                
                  @Input() parentList: any;

                  @Input() filterModel: {{modelName}} = new {{modelName}}();
                  apiUrl: string | null = '';
                  selectedRow: {{modelName}}| null = null;
                  filterIsRed: boolean = false;

                  @Input() isCollapsedLinkDiv: boolean = true;
                  @Input() showCheckbox: boolean = false;
                  @Input() selectedRows: any[] = [];

                  filterDivShowState: string | null = 'out';
                  linkDivShowState: string | null = 'left';

                  toolbars: any[] = [];

                  linksBtn = [                 
                  ];

                """
            );

            GenerateFilterToolbars(ts, entity);

            ts.Append('\n');

            GenerateColumns(ts, entity, entityFields);

            ts.Append(
                $$"""

                  ngOnInit(): void {
                    const U_Model: any = this.cookieService.getObject('U_Model');

                    this.apiUrl = this.{{entityName}}Service.listUrl;

                """
            );

            GenerateListToolbars(ts, entity);

            ts.Append(
                $$"""

                  }

                  onRowSelected(row: any): void {
                    this.selectedRow = row;
                    this.rowSelected.emit(row);
                  }

                  onSearchChanged(value: string | null): void {
                    this.filterModel.searchValue = value;
                    this.dataGrid.loadData();
                  }

                  onRowDoubleClicked(row: any): void {
                    this.{{entityName}}Service.showForm(row, this.dataGrid, false);
                  }

                innerSelectedRowsChange(rows: any[]): void {
                  this.selectedRows = rows;
                  this.onSelectedRowsChange.emit(rows);
                }


                getSelectedRows(): any[] {
                  return this.dataGrid.getSelectedRows();
                }

                loadData() {
                  this.dataGrid.loadData();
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
            ts.Append(
                $$"""
                    this.toolbars = [
                      {
                        title: 'جدید',
                        icon: 'fas fa-plus',
                        iconColor: null,
                        onClick: () => {
                          this.{{entity.EntityEnNameLower}}Service.showForm({ ...this.filterModel, isActive: true }, this.dataGrid, false);
                        }
                      },
                      {
                        title: 'ویرایش',
                        icon: 'fas fa-pen',
                        iconColor: null,
                        onClick: () => {
                          if (!this.selectedRow) {
                            alert('لطفا یک رکورد را برای ویرایش انتخاب کنید.');
                            return;
                          }

                          this.{{entity.EntityEnNameLower}}Service.showForm(this.selectedRow, this.dataGrid, false);
                        }
                      },
                      {
                        title: 'حذف',
                        icon: 'fas fa-trash-alt',
                        iconColor: null,
                        onClick: async () => {

                          if (!this.selectedRow) {
                            alert('لطفا یک رکورد را برای حذف انتخاب کنید.');
                            return;
                          }

                          let res: any | null = await this.{{entity.EntityEnNameLower}}Service.delete{{entity.EntityEnNameUpper}}(this.selectedRow.recordID);

                          this.responseHandler.handleResponse(res);
                          this.dataGrid.loadData();
                        }
                      },
                      {
                        title: 'چاپ لیست',
                        icon: 'fas fa-print',
                        onClick: async () => {

                          let result: any | null = await this.{{entity.EntityEnNameLower}}Service.getViewReportTokenForFormList(this.filterModel);

                          if (result.resultTypeCode != 0)
                            this.responseHandler.handleResponse(result);
                          else
                            this.sfnReportService.showReportViewer(
                              result.selectedList[0].reportToken
                            );
                        }
                      },
                      {
                        title: 'طراحی چاپ',
                        icon: 'fas fa-pencil-ruler',
                        hidden: U_Model.isSystem == false,
                        onClick: async () => {

                          let result: any | null = await this.{{entity.EntityEnNameLower}}Service.getViewReportTokenForFormList(this.filterModel);

                          if (result.resultTypeCode != 0)
                            this.responseHandler.handleResponse(result);
                          else
                            this.sfnReportService.showReportDesigner(
                              result.selectedList[0].reportToken,
                              result.selectedList[0].reportDesignRecordID
                            );
                        }
                      },
                      {
                        title: 'دریافت فایل اکسل',
                        icon: 'fas fa-file-excel',
                        onClick: async () => {

                          let result: any | null = await this.{{entity.EntityEnNameLower}}Service.getViewReportTokenForFormList(this.filterModel);

                          if (result.resultTypeCode != 0)
                            this.responseHandler.handleResponse(result);
                          else
                            this.sfnReportService.exportToExcel(
                              result.selectedList[0].reportToken
                            );
                        }
                      },
                      {
                        title: 'بارگزاری',
                        icon: 'fas fa-sync-alt',
                        iconColor: null,
                        onClick: () => {
                          this.dataGrid.loadData();
                        }
                      }
                    ];

                """
            );
        }

        private void GenerateFilterToolbars(
            StringBuilder ts,
            List_SelectModel_Entity entity)
        {
            ts.Append(
                $$"""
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

                """
            );
        }

        private void GenerateColumns(
            StringBuilder ts,
            List_SelectModel_Entity entity,
            List<List_SelectModel_EntityField> entityFields)
        {
            var generalTools = new GeneralTools(_request);

            if (entity.IsLinkTable)
            {
                ts.Append(
               $$"""
                  columns = [
                    { field: '{{entity.LinkEntity1EnNameLower}}Name', headerName: '{{entity.LinkEntity1Name}}', width: 150 },
                    { field: '{{entity.LinkEntity2EnNameLower}}Name', headerName: '{{entity.LinkEntity2Name}}', width: 150 },
                    { field: 'description', headerName: 'توضیحات', flex: 1, minWidth: 200 },
                """
                );
            }
            else
            {
                ts.Append(
               $$"""
                  columns = [
                    { field: '{{entity.EntityEnNameLower}}Name', headerName: 'نام', width: 150 },
                    { field: 'description', headerName: 'توضیحات', flex: 1, minWidth: 200 },
                """
                );
            }



            foreach (var field in entityFields ?? [])
            {
                // ستون اصلی و توضیحات دوباره اضافه نشوند
                if (field.EntityFieldEnNameLower == "description" ||
                    field.IsRelationship ||
                    field.EntityFieldEnName.IndexOf("RecordID") > 0)
                {
                    continue;
                }

                if(entity.IsLinkTable)
                {
                    if (field.EntityFieldEnNameLower == entity.LinkEntity1EnNameLower + "Name" || field.EntityFieldEnNameLower == entity.LinkEntity2EnNameLower + "Name")
                    {
                        continue;
                    }
                }



                ts.AppendLine();
                ts.Append(
                    $$"""
                        //{ field: '{{field.EntityFieldEnNameLower}}', headerName: '{{field.EntityFieldName}}', width: 150 },
                    """
                );
            }

            ts.Append(
                """

                  ];

                """
            );
        }




        //-------------------------------------------------------

        private void AddCodeToComponent(
            string filePath,
            string importCode,
            string constructorCode,
            string buttonCode)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("فایل کامپوننت پیدا نشد.", filePath);

            string content = File.ReadAllText(filePath);

            // ---------------------------------
            // 1. اضافه کردن Import
            // ---------------------------------

            if (!content.Contains(importCode.Trim()))
            {
                int lastImportIndex = content.LastIndexOf("import ");

                if (lastImportIndex == -1)
                    throw new Exception("قسمت Import در فایل پیدا نشد.");

                int importEndIndex = content.IndexOf(';', lastImportIndex);

                if (importEndIndex == -1)
                    throw new Exception("انتهای آخرین Import پیدا نشد.");

                content = content.Insert(
                    importEndIndex + 1,
                    Environment.NewLine + importCode.Trim()
                );
            }

            // ---------------------------------
            // 2. اضافه کردن به Constructor
            // ---------------------------------

            if (!content.Contains(constructorCode.Trim()))
            {
                int constructorStartIndex = content.IndexOf("constructor(");

                if (constructorStartIndex == -1)
                    throw new Exception("Constructor در فایل پیدا نشد.");

                int constructorEndIndex = content.IndexOf(") {", constructorStartIndex);

                if (constructorEndIndex == -1)
                    throw new Exception("انتهای پارامترهای Constructor پیدا نشد.");

                content = content.Insert(
                    constructorEndIndex,
                    "  " + constructorCode.Trim() + "," + Environment.NewLine
                );
            }

            // ---------------------------------
            // 3. اضافه کردن Button به linksBtn
            // ---------------------------------

            string startMarker = "linksBtn = [";

            int startIndex = content.IndexOf(startMarker);

            if (startIndex == -1)
                throw new Exception("آرایه linksBtn در فایل پیدا نشد.");

            if (!content.Contains(buttonCode.Trim()))
            {
                int endIndex = content.IndexOf("];", startIndex);

                if (endIndex == -1)
                    throw new Exception("انتهای آرایه linksBtn پیدا نشد.");

                // بررسی وجود دکمه قبلی در آرایه
                string linksContent = content.Substring(
                    startIndex + startMarker.Length,
                    endIndex - (startIndex + startMarker.Length)
                );

                string separator = string.IsNullOrWhiteSpace(linksContent)
                    ? ""
                    : "," + Environment.NewLine;

                content = content.Insert(
                    endIndex,
                    separator + buttonCode.Trim() + Environment.NewLine + "  "
                );
            }

            // ---------------------------------
            // 4. ذخیره فایل
            // ---------------------------------

            File.WriteAllText(filePath, content, new UTF8Encoding(false));
        }
    }
}