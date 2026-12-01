using P_DAL;
using P_Model;
using P_Service.GeneralService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_Service.AOT.CodeGenerator.ClientSide_Generator.Angular.append1
{
    public class AngularAppend1TSGenerator
    {
        private readonly RequestContext _request;
        public AngularAppend1TSGenerator(RequestContext request)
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
                    $"{entity.EntityEnNameLower}-list-append-{entity.LinkEntity1EnNameLower}"
                );

            // اگر پوشه وجود نداشت، ایجادش کن
            Directory.CreateDirectory(htmlPath);

            // تولید HTML
            string html = GenerateListHtml(entity);

            // مسیر فایل HTML
            string htmlFilePath =
                Path.Combine(
                    htmlPath,
                    $"{entity.EntityEnNameLower}-list-append-{entity.LinkEntity1EnNameLower}.component.ts"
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
            return $$"""

import { ChangeDetectorRef, Component, EventEmitter, Input, OnInit, Output, ViewChild } from '@angular/core';
import { SfnDataGridComponent } from '../../../../../shared/components/sfn-data-grid/sfn-data-grid.component';
import { {{entity.EntityEnNameUpper}}Service } from '../../services/{{entity.EntityEnNameLower}}.service';
import { {{entity.EntityEnNameUpper}}MainModel } from '../../models/{{entity.EntityEnNameLower}}-main-model';
import { ResponseHandlerService } from '../../../../../shared/public-service/sfnResponseHandlerService';
import { SlideInOutAnimation } from '../../../../../shared/public-animations/animationSlideInOut';
import { FormsModule } from '@angular/forms';
import { SfnReportService } from '../../../../../shared/public-service/sfnReport.service';
import { BrowserStorageService } from '../../../../../shared/public-service/security/browser-storage.service';
import { {{entity.LinkEntity1EnNameUpper}}ListComponent } from '../../../../{{entity.LinkModuleFolder1NameLower}}/{{entity.LinkEntity1EnNameLower}}/ui/{{entity.LinkEntity1EnNameLower}}-list/{{entity.LinkEntity1EnNameLower}}-list.component';
import { {{entity.LinkEntity2EnNameUpper}}ListComponent } from '../../../../{{entity.LinkModuleFolder2NameLower}}/{{entity.LinkEntity2EnNameLower}}/ui/{{entity.LinkEntity2EnNameLower}}-list/{{entity.LinkEntity2EnNameLower}}-list.component';
import { SFN_FORM_ELEMENTS } from '../../../../../shared/components/sfn-form-elements';
import { {{entity.EntityEnNameUpper}}ListComponent } from '../{{entity.EntityEnNameLower}}-list/{{entity.EntityEnNameLower}}-list.component';
import { {{entity.LinkEntity1EnNameUpper}}MainModel } from '../../../../{{entity.LinkModuleFolder1NameLower}}/{{entity.LinkEntity1EnNameLower}}/models/{{entity.LinkEntity1EnNameLower}}-main-model';
import { MdlEntityAppend } from '../../../../../shared/public-models';

@Component({
  selector: '{{entity.EntityEnNameLower}}-list-append-{{entity.LinkEntity1EnNameLower}}',
  standalone: true,
  imports: [
    FormsModule,
    {{entity.LinkEntity1EnNameUpper}}ListComponent,
    {{entity.LinkEntity2EnNameUpper}}ListComponent,
    {{entity.EntityEnNameUpper}}ListComponent,
    SFN_FORM_ELEMENTS,

  ],
  animations: [SlideInOutAnimation],
  templateUrl: './{{entity.EntityEnNameLower}}-list-append-{{entity.LinkEntity1EnNameUpper}}.component.html',
  styleUrls: ['./{{entity.EntityEnNameLower}}-list-append-{{entity.LinkEntity1EnNameUpper}}.component.css']
})
export class {{entity.EntityEnNameUpper}}ListAppend{{entity.LinkEntity1EnNameUpper}}Component implements OnInit {

  constructor(
    private {{entity.EntityEnNameLower}}Service: {{entity.EntityEnNameUpper}}Service,
    private responseHandler: ResponseHandlerService,
    private cdr: ChangeDetectorRef,
    private sfnReportService: SfnReportService,
    private cookieService: BrowserStorageService
  ) { }

  @ViewChild(SfnDataGridComponent) dataGrid!: SfnDataGridComponent;

  @ViewChild({{entity.EntityEnNameUpper}}ListComponent)
  {{entity.EntityEnNameLower}}ListComponent!: {{entity.EntityEnNameUpper}}ListComponent;

  @ViewChild({{entity.LinkEntity1EnNameUpper}}ListComponent)
  {{entity.LinkEntity1EnNameLower}}ListComponent!: {{entity.LinkEntity1EnNameUpper}}ListComponent;

  @Input() mainModel: {{entity.EntityEnNameUpper}}MainModel = new {{entity.EntityEnNameUpper}}MainModel();
  @Output() mainModelChange = new EventEmitter();

  @Input() parentList: any;

  @Input() filterModel: {{entity.EntityEnNameUpper}}MainModel = new {{entity.EntityEnNameUpper}}MainModel();
  @Input() {{entity.LinkEntity1EnNameLower}}filterModel: {{entity.LinkEntity1EnNameUpper}}MainModel = new {{entity.LinkEntity1EnNameUpper}}MainModel();

  {{entity.EntityEnNameLower}}SelectedRows: {{entity.EntityEnNameUpper}}MainModel[] = [];
  {{entity.LinkEntity1EnNameLower}}SelectedRows: {{entity.LinkEntity1EnNameUpper}}MainModel[] = [];
  filterIsRed: boolean = false;
  @Input() isCollapsedLinkDiv: boolean = true;

  filterDivShowState: string | null = 'out';
  linkDivShowState: string | null = 'left';

  toolbars: any[] = [];
  ngOnInit(): void {
    const U_Model: any = this.cookieService.getObject('U_Model');
    this.filterModel.{{entity.LinkEntity2EnNameLower}}RecordID = this.mainModel.{{entity.LinkEntity2EnNameLower}}RecordID;
    this.{{entity.LinkEntity1EnNameLower}}filterModel.refrenceRecordID = this.mainModel.{{entity.LinkEntity2EnNameLower}}RecordID;
    this.{{entity.LinkEntity1EnNameLower}}filterModel.alwaysFilterName = 'UseIn{{entity.EntityEnNameUpper}}Append';

  }

  append(): void {

    const appendModel: MdlEntityAppend = new MdlEntityAppend();

    appendModel.selectedRecordIDs = this.{{entity.LinkEntity1EnNameLower}}SelectedRows.map(x => x.recordID);
    appendModel.recordID = this.mainModel.{{entity.LinkEntity2EnNameLower}}RecordID;

    this.{{entity.EntityEnNameLower}}Service.insertByAppend{{entity.LinkEntity1EnNameUpper}}(appendModel).then(() => {

      this.refreshLists();

      this.{{entity.LinkEntity1EnNameLower}}SelectedRows = [];
      this.{{entity.EntityEnNameLower}}SelectedRows = [];

    });
  }


  disAppend(): void {

    const disAppendModel: MdlEntityAppend = new MdlEntityAppend();

    disAppendModel.selectedRecordIDs = this.{{entity.EntityEnNameLower}}SelectedRows.map(x => x.recordID);

    this.{{entity.EntityEnNameLower}}Service.deleteByDisAppend(disAppendModel).then(() => {

      this.refreshLists();

      this.{{entity.LinkEntity1EnNameLower}}SelectedRows = [];
      this.{{entity.EntityEnNameLower}}SelectedRows = [];

    });
  }


  refreshLists(): void {
    this.{{entity.EntityEnNameLower}}ListComponent.loadData();
    this.{{entity.LinkEntity1EnNameLower}}ListComponent.loadData();
  }

  selectedRowsChange(ss: any) {
  }
}


""";
        }
    }
}
