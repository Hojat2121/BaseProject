
import { BrowserStorageService } from '../../../../../shared/public-service/security/browser-storage.service';
import { ChangeDetectorRef, Component, EventEmitter, Input, OnInit, Output, ViewChild } from '@angular/core';
import { SfnDataGridComponent } from '../../../../../shared/components/sfn-data-grid/sfn-data-grid.component';
import { ResponseHandlerService } from '../../../../../shared/public-service/sfnResponseHandlerService';
import { SlideInOutAnimation } from '../../../../../shared/public-animations/animationSlideInOut';
import { SfnReportService } from '../../../../../shared/public-service/sfnReport.service';
import { SFN_FORM_ELEMENTS } from '../../../../../shared/components/sfn-form-elements';
import { MdlEntityAppend } from '../../../../../shared/public-models';
import { FormsModule } from '@angular/forms';



import { AnbarKalaListComponent } from '../anbarKala-list/anbarKala-list.component';
import { AnbarKalaService } from '../../services/anbarKala.service';
import { AnbarKalaMainModel } from '../../models/anbarKala-main-model';

import { AnbarListComponent } from '../../../../aOTTest/anbar/ui/anbar-list/anbar-list.component';
import { AnbarMainModel } from '../../../../aOTTest/anbar/models/anbar-main-model';

@Component({
  selector: 'anbarKala-list-append-anbar',
  standalone: true,
  imports: [
    FormsModule,
    AnbarKalaListComponent,
    AnbarListComponent,
    SFN_FORM_ELEMENTS,

  ],
  animations: [SlideInOutAnimation],
  templateUrl: './anbarKala-list-append-anbar.component.html',
  styleUrls: ['./anbarKala-list-append-anbar.component.css']
})
export class AnbarKalaListAppendAnbarComponent implements OnInit {

  constructor(
    private anbarKalaService: AnbarKalaService,
    private responseHandler: ResponseHandlerService,
    private cdr: ChangeDetectorRef,
    private sfnReportService: SfnReportService,
    private cookieService: BrowserStorageService
  ) { }

  @ViewChild(SfnDataGridComponent) dataGrid!: SfnDataGridComponent;

  @ViewChild(AnbarKalaListComponent)
  anbarKalaListComponent!: AnbarKalaListComponent;

  @ViewChild(AnbarListComponent)
  anbarListComponent!: AnbarListComponent;

  @Input() mainModel: AnbarKalaMainModel = new AnbarKalaMainModel();
  @Output() mainModelChange = new EventEmitter();

  @Input() parentList: any;

  @Input() filterModel: AnbarKalaMainModel = new AnbarKalaMainModel();
  @Input() anbarfilterModel: AnbarMainModel = new AnbarMainModel();

  anbarKalaSelectedRows: AnbarKalaMainModel[] = [];
  anbarSelectedRows: AnbarMainModel[] = [];
  filterIsRed: boolean = false;
  @Input() isCollapsedLinkDiv: boolean = true;

  filterDivShowState: string | null = 'out';
  linkDivShowState: string | null = 'left';

  toolbars: any[] = [];
  ngOnInit(): void {
    const U_Model: any = this.cookieService.getObject('U_Model');
    this.filterModel.kalaRecordID = this.mainModel.kalaRecordID;
    this.anbarfilterModel.refrenceRecordID = this.mainModel.kalaRecordID;
    this.anbarfilterModel.alwaysFilterName = 'UseInAnbarKalaAppend';

  }

  append(): void {

    const appendModel: MdlEntityAppend = new MdlEntityAppend();

    appendModel.selectedRecordIDs = this.anbarSelectedRows.map(x => x.recordID);
    appendModel.recordID = this.mainModel.kalaRecordID;

    this.anbarKalaService.insertByAppendAnbar(appendModel).then(() => {

      this.refreshLists();

      this.anbarSelectedRows = [];
      this.anbarKalaSelectedRows = [];

    });
  }


  disAppend(): void {

    const disAppendModel: MdlEntityAppend = new MdlEntityAppend();

    disAppendModel.selectedRecordIDs = this.anbarKalaSelectedRows.map(x => x.recordID);

    this.anbarKalaService.deleteByDisAppend(disAppendModel).then(() => {

      this.refreshLists();

      this.anbarSelectedRows = [];
      this.anbarKalaSelectedRows = [];

    });
  }


  refreshLists(): void {
    this.anbarKalaListComponent.loadData();
    this.anbarListComponent.loadData();
  }

  selectedRowsChange(ss: any) {
  }
}

