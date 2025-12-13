import { ChangeDetectorRef, Component, EventEmitter, Input, OnInit, Output, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { SfnDataGridComponent } from '../../../../../shared/components/sfn-data-grid/sfn-data-grid.component';
import { RoleUsersService } from '../../services';
import { RoleUsersMainModel } from '../../models';
import { SfnToolbarComponent } from '../../../../../shared/components/sfn-toolbar/sfn-toolbar.component';
import { SfnSearchBoxComponent } from '../../../../../shared/components/sfn-search-box/sfn-search-box.component';
import { ResponseHandlerService } from '../../../../../shared/public-service/sfnResponseHandlerService';
import { SlideInOutAnimation } from '../../../../../shared/public-animations/animationSlideInOut';
import { FormsModule } from '@angular/forms';
import { SfnReportService } from '../../../../../shared/public-service/sfnReport.service';
import { BrowserStorageService } from '../../../../../shared/public-service/security/browser-storage.service';
import { UsersService } from '../../../../security/users/services';
import { UsersMainModel } from '../../../../security/users/models';

@Component({
  selector: 'roleUsers-list',
  standalone: true,
  imports: [FormsModule, CommonModule, SfnDataGridComponent, SfnToolbarComponent, SfnSearchBoxComponent],
  animations: [SlideInOutAnimation],
  templateUrl: './roleUsers-list.component.html'
})
export class RoleUsersListComponent implements OnInit {
  constructor(
    private roleUsersService: RoleUsersService,
    private usersService: UsersService,
    private responseHandler: ResponseHandlerService,
    private cdr: ChangeDetectorRef,
    private sfnReportService: SfnReportService,
    private cookieService: BrowserStorageService,


  ) { }
  @ViewChild(SfnDataGridComponent) dataGrid!: SfnDataGridComponent;

  ngOnInit(): void {
    const U_Model: any = this.cookieService.getObject('U_Model');

    this.apiUrl = this.roleUsersService.listUrl;
    this.filterModel = new RoleUsersMainModel();
    this.toolbars = [
      {
        title: 'جدید',
        icon: 'fas fa-plus',
        iconColor: null,
        onClick: () => {
          this.roleUsersService.showForm(null, this.dataGrid, false);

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
          this.roleUsersService.showForm(this.selectedRow, this.dataGrid, false);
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

          let res: any | null = await this.roleUsersService.deleteRoleUsers(this.selectedRow.recordID);
          this.responseHandler.handleResponse(res);
          this.dataGrid.loadData();

        }
      },
      {
        title: 'چاپ لیست'
        , icon: 'fas fa-print',
        onClick: async () => {
          let result: any | null = await this.roleUsersService.getViewReportTokenForFormList(this.filterModel);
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
          let result: any | null = await this.roleUsersService.getViewReportTokenForFormList(this.filterModel);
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
          let result: any | null = await this.roleUsersService.getViewReportTokenForFormList(this.filterModel);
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

  @Input() mainModel: RoleUsersMainModel = new RoleUsersMainModel();
  @Output() mainModelChange = new EventEmitter();

  @Input() parentList: any;


  filterModel: RoleUsersMainModel = new RoleUsersMainModel();
  apiUrl: string | null = '';
  selectedRow: RoleUsersMainModel = new RoleUsersMainModel();
  filterIsRed: boolean = false;
  isCollapsedLinkDiv: boolean = true;



  filterDivShowState: string | null = 'out';
  linkDivShowState: string | null = 'left';

  //--------------------------- linksBtn
  toolbars: any[] = [];
  //linksBtn = [];
  linksBtn = [
    {
      title: 'کاربران'
      , icon: 'fas fa-filter'
      , iconColor: null
      , hidden: false
      , onClick: () => {
        if (!this.selectedRow.recordID) {
          alert('لطفا یک رکورد را برای نمایش کاربران انتخاب کنید.');
          return;
        }
        let userModel: UsersMainModel = new UsersMainModel();
        userModel.alwaysFilterName = 'GetUsersNotInRoleUsers';
        userModel.refrenceRecordID = this.selectedRow.recordID
        this.usersService.showList(userModel,'کاربران', false);
      }
    }]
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
          this.filterModel = new RoleUsersMainModel();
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
          this.filterToolbars[1].hidden = false;
        }
        else {
          this.filterDivShowState = 'out';
          toolbar.icon = 'fas fa-chevron-down';
          toolbar.title = 'بازکردن قسمت فیلتر';
          this.filterToolbars[1].hidden = true;
        }
      }
    }

    , {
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
  ]
  columns = [
    { field: 'roleName', headerName: 'نام گروه', width: 150 },
    { field: 'usersName', headerName: 'کاربر منتصب', width: 150 },
    { field: 'modifyByName', headerName: 'کاربر ویرایش کننده', width: 150 },
    { field: 'recordID', headerName: 'کد گروه', width: 150 },
    { field: '_Description', headerName: 'توضیحات', flex: 1, minWidth: 200 },
    { field: 'createByName', headerName: 'کاربر ایجاد کننده', width: 150 },
    { field: 'showIndex', headerName: 'ردیف نمایش', width: 150 },
    { field: 'createByRecordID', headerName: 'کد ایجاد کننده', width: 150 },
    { field: 'persianCreateByDate', headerName: 'تاریخ ایجاد', width: 150 },
    { field: 'modifyByRecordID', headerName: 'کد ویرایش کننده', width: 150 },
  ];


  onRowSelected(row: any) {
    this.selectedRow = row;
  }

  onSearchChanged(value: string | null) {
    this.filterModel.searchValue = value;
    this.dataGrid.loadData(); // متدی که توی sfn-data-grid برای خواندن مجدد دیتا داری
  }

  onRowDoubleClicked(row: any) {
    this.roleUsersService.showForm(row, this.dataGrid, false);
  }

}
