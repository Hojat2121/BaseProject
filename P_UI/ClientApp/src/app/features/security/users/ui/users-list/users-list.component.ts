import { ChangeDetectorRef, Component, EventEmitter, Input, OnInit, Output, ViewChild } from '@angular/core';

import { SfnDataGridComponent } from '../../../../../shared/components/sfn-data-grid/sfn-data-grid.component';
import { UsersService } from '../../services';
import { UsersMainModel } from '../../models';
import { SfnToolbarComponent } from '../../../../../shared/components/sfn-toolbar/sfn-toolbar.component';
import { SfnSearchBoxComponent } from '../../../../../shared/components/sfn-search-box/sfn-search-box.component';
import { ResponseHandlerService } from '../../../../../shared/public-service/sfnResponseHandlerService';
import { SlideInOutAnimation } from '../../../../../shared/public-animations/animationSlideInOut';
import { FormsModule } from '@angular/forms';
import { SfnReportService } from '../../../../../shared/public-service/sfnReport.service';
import { BrowserStorageService } from '../../../../../shared/public-service/security/browser-storage.service';

@Component({
  selector: 'users-list',
  standalone: true,
  imports: [FormsModule, SfnDataGridComponent, SfnToolbarComponent, SfnSearchBoxComponent],
  animations: [SlideInOutAnimation],
  templateUrl: './users-list.component.html'
})
export class UsersListComponent implements OnInit {
  constructor(private usersService: UsersService,
    private responseHandler: ResponseHandlerService,
    private cdr: ChangeDetectorRef,
    private sfnReportService: SfnReportService,
    private cookieService: BrowserStorageService,
  ) { }
  @ViewChild(SfnDataGridComponent) dataGrid!: SfnDataGridComponent;

  ngOnInit(): void {
    const U_Model: any = this.cookieService.getObject('U_Model');

    this.apiUrl = this.usersService.listUrl;
    this.toolbars = [
      {
        title: 'جدید',
        icon: 'fas fa-plus',
        iconColor: null,
        onClick: () => {
          this.usersService.showForm(null, this.dataGrid, false);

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
          this.usersService.showForm(this.selectedRow, this.dataGrid, false);
        }
      },
      {
        title: 'حذف',
        icon: 'fas fa-trash-alt',
        iconColor: null,
        onClick: async () => {
          if (!this.selectedRow) {
            alert('لطفا یک رکورد را برای ویرایش انتخاب کنید.');
            return;
          }

          let res: any | null = await this.usersService.deleteUsers(this.selectedRow.recordID);
          this.responseHandler.handleResponse(res);
          this.dataGrid.loadData();

        }
      },
      {
        title: 'چاپ لیست'
        , icon: 'fas fa-print',
        onClick: async () => {
          let result: any | null = await this.usersService.getViewReportTokenForFormList(this.filterModel);
          if (result.resultTypeCode != 0)
            this.responseHandler.handleResponse(result);
          else
            this.sfnReportService.showReportViewer(result.selectedList[0].reportToken);
        }
      },
      {
        title: 'طراحی چاپ'
        , icon: 'fas fa-pencil-ruler',
        hidden: U_Model.isSystem == false,
        onClick: async () => {
          let result: any | null = await this.usersService.getViewReportTokenForFormList(this.filterModel);
          if (result.resultTypeCode != 0)
            this.responseHandler.handleResponse(result);
          else
            this.sfnReportService.showReportDesigner(result.selectedList[0].reportToken, result.selectedList[0].reportDesignRecordID);
        }
      }
      ,
      {
        title: 'دریافت فایل اکسل'
        , icon: 'fas fa-file-excel',
        onClick: async () => {
          let result: any | null = await this.usersService.getViewReportTokenForFormList(this.filterModel);
          debugger;
          if (result.resultTypeCode != 0)
            this.responseHandler.handleResponse(result);
          else
            this.sfnReportService.exportToExcel(result.selectedList[0].reportToken);
        }
      }
      ,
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

  private _mainModel: UsersMainModel = new UsersMainModel();

  @Input()
  set mainModel(value: UsersMainModel) {
    if (value) {
      this._mainModel = value;
      // کپی مقادیر mainModel در filterModel
      this.filterModel = { ...value };
    }
  }

  get mainModel(): UsersMainModel {
    return this._mainModel;
  }

  @Input() filterModel: UsersMainModel = new UsersMainModel();

  @Output() mainModelChange = new EventEmitter();
  @Output() rowSelected = new EventEmitter<any>();
  @Output() onSelectedRowsChange = new EventEmitter<any>();

  
  @Input() parentList: any;


  apiUrl: string | null = '';
  selectedRow: any = null;
  filterIsRed: boolean = false;
  @Input() isCollapsedLinkDiv: boolean = true;

  @Input() showCheckbox: boolean = false;

  selectedRows: any[] = [];
  @Output() selectedRowsChange = new EventEmitter<UsersMainModel[]>();





  filterDivShowState: string | null = 'out';
  linkDivShowState: string | null = 'left';

  //--------------------------- linksBtn
  toolbars: any[] = [];
  //linksBtn = [];
  linksBtn = [
    {
      title: 'پرسنل ها'
      , icon: 'fas fa-filter'
      , iconColor: null
      , hidden: false
      , onClick: () => {

      }
    }]
  filterToolbars = [

    {
      title: 'بستن کردن قسمت لینک'
      , icon: 'fas fa-chevron-left'
      , hidden: this.linksBtn?.length === 0
      , onClick: (toolbar: any) => {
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
    , {
      title: 'باز کردن قسمت فیلتر'
      , icon: 'fas fa-chevron-down'
      , onClick: (toolbar: any) => {
        toolbar.title = 'icon';
        if (this.filterDivShowState === 'out') {
          this.filterDivShowState = 'in';
          toolbar.icon = 'fas fa-chevron-up';
          toolbar.title = 'بستن قسمت فیلتر';
          this.filterToolbars[2].hidden = false;
          this.filterToolbars = [...this.filterToolbars];
          this.cdr.detectChanges();
        }
        else {
          this.filterDivShowState = 'out';
          toolbar.icon = 'fas fa-chevron-down';
          toolbar.title = 'بازکردن قسمت فیلتر';
          this.filterToolbars[2].hidden = true;
          this.filterToolbars = [...this.filterToolbars];
          this.cdr.detectChanges();
        }
      }
    }
    ,
    {
      title: 'اعمال فیلتر',
      icon: 'fas fa-check',
      hidden: true,
      onClick: (toolbar: any) => {
        this.filterToolbars[3].iconColor = 'red';
        this.filterToolbars[3].hidden = false;
        this.filterIsRed = true;
        this.filterToolbars = [...this.filterToolbars];
        this.cdr.detectChanges();
        this.dataGrid.loadData();
      }
    }

    ,

    {
      title: 'حذف فیلتر',
      icon: 'fas fa-filter',
      iconColor: null as string | null,
      hidden: true,
      onClick: (toolbar: any) => {
        toolbar.iconColor = null;
        toolbar.hidden = true;
        this.filterModel = { ...this.mainModel };
        this.filterIsRed = false;
        this.filterToolbars = [...this.filterToolbars];
        this.cdr.detectChanges();
        this.dataGrid.loadData();
      }
    }




  ]


  columns = [
    { field: 'rowNum', headerName: 'ردیف', width: 70 }
    , { headerName: "نام کاربران", field: "usersName", width: 150 }
    , { headerName: "نام کاربری", field: "loginName", width: 150 }
    , { headerName: "موبایل", field: "mobile", width: 150 }
    , { headerName: "ردیف نمایش", field: "showIndex", width: 150 }
    , { headerName: "کاربر ویرایش کننده", field: "modifyByName", width: 150 },
    { headerName: "تاریخ ایجاد", field: "persianCreateByDate", width: 150 },
    { headerName: "تاریخ ویرایش", field: "persianModifyByDate", width: 150 },
    { headerName: "توضیحات", field: "description", width: 150 },
    { headerName: "گروه ها", field: "userGroupsName", width: 150 },
    { headerName: "کاربر ایجاد کننده", field: "createByName", width: 200 },
    { headerName: "وضعیت تایید کاربر", field: "isActive", width: 150 },
    { headerName: "نام کاربران", field: "usersName", width: 150 },
    { headerName: "نام کاربری", field: "loginName", width: 150 },
    { headerName: "موبایل", field: "mobile", width: 150 },
    { headerName: "ردیف نمایش", field: "showIndex", width: 150 },
    { headerName: "کاربر ویرایش کننده", field: "modifyByName", width: 150 },
  ];


  onRowSelected(row: any) {
    this.selectedRow = row;
    this.rowSelected.emit(row);
  }

  onSearchChanged(value: string | null) {
    this.filterModel.searchValue = value;
    this.dataGrid.loadData(); // متدی که توی sfn-data-grid برای خواندن مجدد دیتا داری
  }

  onRowDoubleClicked(row: any) {
    this.usersService.showForm(row, this.dataGrid, false);
  }



  SelectedRowsChange(rows: any[]): void {
    this.selectedRows = rows;
    this.onSelectedRowsChange.emit(this.selectedRows);
  }


  getSelectedRows(): any[] {
    return this.dataGrid.getSelectedRows();
  }

  loadData() {
    this.dataGrid.loadData();
  }

}
