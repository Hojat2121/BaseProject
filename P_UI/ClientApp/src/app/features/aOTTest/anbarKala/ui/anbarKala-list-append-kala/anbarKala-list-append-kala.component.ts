
import { ChangeDetectorRef, Component, EventEmitter, Input, OnInit, Output, ViewChild } from '@angular/core';
import { SfnDataGridComponent } from '../../../../../shared/components/sfn-data-grid/sfn-data-grid.component';
import { AnbarKalaService } from '../../services/anbarKala.service';
import { AnbarKalaMainModel } from '../../models/anbarKala-main-model';
import { ResponseHandlerService } from '../../../../../shared/public-service/sfnResponseHandlerService';
import { SlideInOutAnimation } from '../../../../../shared/public-animations/animationSlideInOut';
import { FormsModule } from '@angular/forms';
import { SfnReportService } from '../../../../../shared/public-service/sfnReport.service';
import { BrowserStorageService } from '../../../../../shared/public-service/security/browser-storage.service';
import { KalaListComponent } from '../../../../aOTTest/kala/ui/kala-list/kala-list.component';
import { AnbarListComponent } from '../../../../aOTTest/anbar/ui/anbar-list/anbar-list.component';
import { SFN_FORM_ELEMENTS } from '../../../../../shared/components/sfn-form-elements';
import { AnbarKalaListComponent } from '../anbarKala-list/anbarKala-list.component';
import { KalaMainModel } from '../../../../aOTTest/kala/models/kala-main-model';
import { MdlEntityAppend } from '../../../../../shared/public-models';

@Component({
  selector: 'anbarKala-list-append-kala',
  standalone: true,
  imports: [
    FormsModule,
    KalaListComponent,
    AnbarListComponent,
    AnbarKalaListComponent,
    SFN_FORM_ELEMENTS,

  ],
  animations: [SlideInOutAnimation],
  templateUrl: './anbarKala-list-append-Kala.component.html',
  styleUrls: ['./anbarKala-list-append-Kala.component.css']
})
export class AnbarKalaListAppendKalaComponent implements OnInit {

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

  @ViewChild(KalaListComponent)
  kalaListComponent!: KalaListComponent;

  @Input() mainModel: AnbarKalaMainModel = new AnbarKalaMainModel();
  @Output() mainModelChange = new EventEmitter();

  @Input() parentList: any;

  @Input() filterModel: AnbarKalaMainModel = new AnbarKalaMainModel();
  @Input() kalafilterModel: KalaMainModel = new KalaMainModel();

  anbarKalaSelectedRows: AnbarKalaMainModel[] = [];
  kalaSelectedRows: KalaMainModel[] = [];
  filterIsRed: boolean = false;
  @Input() isCollapsedLinkDiv: boolean = true;

  filterDivShowState: string | null = 'out';
  linkDivShowState: string | null = 'left';

  toolbars: any[] = [];
  ngOnInit(): void {
    const U_Model: any = this.cookieService.getObject('U_Model');
    this.filterModel.anbarRecordID = this.mainModel.anbarRecordID;
    this.kalafilterModel.refrenceRecordID = this.mainModel.anbarRecordID;
    this.kalafilterModel.alwaysFilterName = 'UseInAnbarKalaAppend';

  }

  append(): void {

    const appendModel: MdlEntityAppend = new MdlEntityAppend();

    appendModel.selectedRecordIDs = this.kalaSelectedRows.map(x => x.recordID);
    appendModel.recordID = this.mainModel.anbarRecordID;

    this.anbarKalaService.insertByAppendKala(appendModel).then(() => {

      this.refreshLists();

      this.kalaSelectedRows = [];
      this.anbarKalaSelectedRows = [];

    });
  }


  disAppend(): void {

    const disAppendModel: MdlEntityAppend = new MdlEntityAppend();

    disAppendModel.selectedRecordIDs = this.anbarKalaSelectedRows.map(x => x.recordID);

    this.anbarKalaService.deleteByDisAppend(disAppendModel).then(() => {

      this.refreshLists();

      this.kalaSelectedRows = [];
      this.anbarKalaSelectedRows = [];

    });
  }


  refreshLists(): void {
    this.anbarKalaListComponent.loadData();
    this.kalaListComponent.loadData();
  }

  selectedRowsChange(ss: any) {
  }
}

