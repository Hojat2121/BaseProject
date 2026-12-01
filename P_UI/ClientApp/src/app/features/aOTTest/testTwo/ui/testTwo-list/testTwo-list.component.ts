import { ChangeDetectorRef, Component, EventEmitter, Input, OnInit, Output, ViewChild } from '@angular/core';
import { SfnDataGridComponent } from '../../../../../shared/components/sfn-data-grid/sfn-data-grid.component';
import { TestTwoService } from '../../services/testTwo.service';
import { TestTwoMainModel } from '../../models/testTwo-main-model';
import { SfnToolbarComponent } from '../../../../../shared/components/sfn-toolbar/sfn-toolbar.component';
import { SfnSearchBoxComponent } from '../../../../../shared/components/sfn-search-box/sfn-search-box.component';
import { ResponseHandlerService } from '../../../../../shared/public-service/sfnResponseHandlerService';
import { SlideInOutAnimation } from '../../../../../shared/public-animations/animationSlideInOut';
import { FormsModule } from '@angular/forms';
import { SfnReportService } from '../../../../../shared/public-service/sfnReport.service';
import { BrowserStorageService } from '../../../../../shared/public-service/security/browser-storage.service';
import { UsersTestTwoService } from '../../../usersTestTwo/services/usersTestTwo.service';
import { UsersTestTwoMainModel } from '../../../usersTestTwo/models/usersTestTwo-main-model';

@Component({
  selector: 'testTwo-list',
  standalone: true,
  imports: [
    FormsModule,
    SfnDataGridComponent,
    SfnToolbarComponent,
    SfnSearchBoxComponent
  ],
  animations: [SlideInOutAnimation],
  templateUrl: './testTwo-list.component.html'
})
export class TestTwoListComponent implements OnInit {

  constructor(
    private testTwoService: TestTwoService,
    private responseHandler: ResponseHandlerService,
    private cdr: ChangeDetectorRef,
    private sfnReportService: SfnReportService,
    private cookieService: BrowserStorageService,
    private usersTestTwoService: UsersTestTwoService,

  ) { }

  @ViewChild(SfnDataGridComponent) dataGrid!: SfnDataGridComponent;

  @Input() mainModel: TestTwoMainModel = new TestTwoMainModel();
  @Output() mainModelChange = new EventEmitter();
  @Output() rowSelected = new EventEmitter<any>();
  @Output() selectedRowsChange = new EventEmitter<any[]>();

  @Input() parentList: any;

  @Input() filterModel: TestTwoMainModel = new TestTwoMainModel();
  apiUrl: string | null = '';
  selectedRow: TestTwoMainModel | null = null;
  filterIsRed: boolean = false;

  @Input() isCollapsedLinkDiv: boolean = true;
  @Input() showCheckbox: boolean = false;
  selectedRows: any[] = [];

  filterDivShowState: string | null = 'out';
  linkDivShowState: string | null = 'left';

  toolbars: any[] = [];

  linksBtn: any[] = [
    {
      title: 'لینک',
      icon: 'fas fa-filter',
      iconColor: null,
      hidden: false,
      onClick: () => {
      }
    }
    ,
    {
      title: 'کاربران',
      icon: 'fas fa-filter',
      iconColor: null,
      hidden: false,
      onClick: () => {
        debugger;
        let usersTestTwoMainModel: UsersTestTwoMainModel = new UsersTestTwoMainModel();
        usersTestTwoMainModel.testTwoRecordID = this.selectedRow?.recordID ?? null;
        usersTestTwoMainModel.usersTestTwoName = this.selectedRow?.testTwoName ?? null;
        this.usersTestTwoService.showListAppendUsers(usersTestTwoMainModel, null, false);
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
          this.filterModel = new TestTwoMainModel();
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
    { field: 'testTwoName', headerName: 'نام', width: 150 },
    { field: 'description', headerName: 'توضیحات', flex: 1, minWidth: 200 },    //{ field: 'moduleFolderName', headerName: 'نام ماژول های دسته بندی', width: 150 },    //{ field: 'createByDate', headerName: 'تاریخ ایجاد', width: 150 },    //{ field: 'modifyByDate', headerName: 'تاریخ ویرایش', width: 150 },    //{ field: 'modifyByName', headerName: 'نام ویرایش کننده', width: 150 },    //{ field: 'createByName', headerName: 'نام ایجاد کننده', width: 150 },    //{ field: 'showIndex', headerName: 'اولویت نمایش', width: 150 },    //{ field: 'isActive', headerName: 'وضعیت فعال', width: 150 },    //{ field: 'numberCode', headerName: 'کد تست دوم', width: 150 },    //{ field: 'testTwoEnName', headerName: 'کد لاتین تست دوم', width: 150 },    //{ field: 'testTwoName', headerName: 'نام تست دوم', width: 150 },    //{ field: 'recordID', headerName: 'رکورد آی دی', width: 150 },
  ];

  ngOnInit(): void {

    if (this.isCollapsedLinkDiv) this.isCollapsedLinkDiv = this.linksBtn.length > 0;


    const U_Model: any = this.cookieService.getObject('U_Model');

    this.apiUrl = this.testTwoService.listUrl;
    this.toolbars = [
      {
        title: 'جدید',
        icon: 'fas fa-plus',
        iconColor: null,
        onClick: () => {
          this.testTwoService.showForm({ ...this.filterModel, isActive: true }, this.dataGrid, false);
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

          this.testTwoService.showForm(this.selectedRow, this.dataGrid, false);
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

          let res: any | null = await this.testTwoService.deleteTestTwo(this.selectedRow.recordID);

          this.responseHandler.handleResponse(res);
          this.dataGrid.loadData();
        }
      },
      {
        title: 'چاپ لیست',
        icon: 'fas fa-print',
        onClick: async () => {

          let result: any | null = await this.testTwoService.getViewReportTokenForFormList(this.filterModel);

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

          let result: any | null = await this.testTwoService.getViewReportTokenForFormList(this.filterModel);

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

          let result: any | null = await this.testTwoService.getViewReportTokenForFormList(this.filterModel);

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
    this.testTwoService.showForm(row, this.dataGrid, false);
  }

  onSelectedRowsChange(rows: any[]): void {
    this.selectedRows = rows;
    this.selectedRowsChange.emit(rows);
  }


  getSelectedRows(): any[] {
    return this.dataGrid.getSelectedRows();
  }
}
