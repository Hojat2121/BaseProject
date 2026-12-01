import { ChangeDetectorRef, Component, EventEmitter, Input, OnInit, Output, ViewChild } from '@angular/core';
import { SfnDataGridComponent } from '../../../../../shared/components/sfn-data-grid/sfn-data-grid.component';
import { AnbarService } from '../../services/anbar.service';
import { AnbarMainModel } from '../../models/anbar-main-model';
import { SfnToolbarComponent } from '../../../../../shared/components/sfn-toolbar/sfn-toolbar.component';
import { SfnSearchBoxComponent } from '../../../../../shared/components/sfn-search-box/sfn-search-box.component';
import { ResponseHandlerService } from '../../../../../shared/public-service/sfnResponseHandlerService';
import { SlideInOutAnimation } from '../../../../../shared/public-animations/animationSlideInOut';
import { FormsModule } from '@angular/forms';
import { SfnReportService } from '../../../../../shared/public-service/sfnReport.service';
import { BrowserStorageService } from '../../../../../shared/public-service/security/browser-storage.service';
import { AnbarKalaMainModel } from '../../../anbarKala/models/anbarKala-main-model';
                    import { AnbarKalaService } from '../../../anbarKala/services/anbarKala.service';

@Component({
  selector: 'anbar-list',
  standalone: true,
  imports: [
    FormsModule,
    SfnDataGridComponent,
    SfnToolbarComponent,
    SfnSearchBoxComponent
  ],
  animations: [SlideInOutAnimation],
  templateUrl: './anbar-list.component.html'
})
export class AnbarListComponent implements OnInit {

  constructor(
    private anbarService: AnbarService,
    private responseHandler: ResponseHandlerService,
    private cdr: ChangeDetectorRef,
    private sfnReportService: SfnReportService,
    private cookieService: BrowserStorageService,
    private anbarKalaService: AnbarKalaService,
) { }

  @ViewChild(SfnDataGridComponent) dataGrid!: SfnDataGridComponent;

  @Input() mainModel: AnbarMainModel = new AnbarMainModel();
  @Output() mainModelChange = new EventEmitter();
  @Output() rowSelected = new EventEmitter<any>();
  @Output() onSelectedRowsChange = new EventEmitter<any>();

  @Input() parentList: any;

  @Input() filterModel: AnbarMainModel = new AnbarMainModel();
  apiUrl: string | null = '';
  selectedRow: AnbarMainModel| null = null;
  filterIsRed: boolean = false;

  @Input() isCollapsedLinkDiv: boolean = true;
  @Input() showCheckbox: boolean = false;
  @Input() selectedRows: any[] = [];

  filterDivShowState: string | null = 'out';
  linkDivShowState: string | null = 'left';

  toolbars: any[] = [];

  linksBtn = [                 
  {
      title: 'کالا',
      icon: 'fas fa-filter',
      iconColor: null,
      hidden: false,
      onClick: () => {
        let anbarKalaMainModel: AnbarKalaMainModel = new AnbarKalaMainModel();
        anbarKalaMainModel.anbarRecordID = this.selectedRow?.recordID ?? null;
        anbarKalaMainModel.anbarKalaName = this.selectedRow?.anbarName ?? null;
        this.anbarKalaService.showListAppendKala(anbarKalaMainModel, null, false);
      }
    }
  ];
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
          this.filterModel = new AnbarMainModel();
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

  columns = [
    { field: 'anbarName', headerName: 'نام', width: 150 },
    { field: 'description', headerName: 'توضیحات', flex: 1, minWidth: 200 },
    //{ field: 'kala', headerName: 'کالا', width: 150 },
    //{ field: 'createByDate', headerName: 'تاریخ ایجاد', width: 150 },
    //{ field: 'modifyByDate', headerName: 'تاریخ ویرایش', width: 150 },
    //{ field: 'modifyByName', headerName: 'نام ویرایش کننده', width: 150 },
    //{ field: 'createByName', headerName: 'نام ایجاد کننده', width: 150 },
    //{ field: 'showIndex', headerName: 'اولویت نمایش', width: 150 },
    //{ field: 'isActive', headerName: 'وضعیت فعال', width: 150 },
    //{ field: 'numberCode', headerName: 'کد انبار', width: 150 },
    //{ field: 'anbarEnName', headerName: 'کد لاتین انبار', width: 150 },
    //{ field: 'anbarName', headerName: 'نام انبار', width: 150 },
    //{ field: 'recordID', headerName: 'رکورد آی دی', width: 150 },
  ];

  ngOnInit(): void {
    const U_Model: any = this.cookieService.getObject('U_Model');

    this.apiUrl = this.anbarService.listUrl;
    this.toolbars = [
      {
        title: 'جدید',
        icon: 'fas fa-plus',
        iconColor: null,
        onClick: () => {
          this.anbarService.showForm({ ...this.filterModel, isActive: true }, this.dataGrid, false);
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

          this.anbarService.showForm(this.selectedRow, this.dataGrid, false);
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

          let res: any | null = await this.anbarService.deleteAnbar(this.selectedRow.recordID);

          this.responseHandler.handleResponse(res);
          this.dataGrid.loadData();
        }
      },
      {
        title: 'چاپ لیست',
        icon: 'fas fa-print',
        onClick: async () => {

          let result: any | null = await this.anbarService.getViewReportTokenForFormList(this.filterModel);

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

          let result: any | null = await this.anbarService.getViewReportTokenForFormList(this.filterModel);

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

          let result: any | null = await this.anbarService.getViewReportTokenForFormList(this.filterModel);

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
    this.anbarService.showForm(row, this.dataGrid, false);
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