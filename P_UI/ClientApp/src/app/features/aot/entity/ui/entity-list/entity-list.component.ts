import { ChangeDetectorRef, Component, EventEmitter, Input, OnInit, Output, ViewChild } from '@angular/core';

import { SfnDataGridComponent } from '../../../../../shared/components/sfn-data-grid/sfn-data-grid.component';
import { EntityService } from '../../services/entity.service';
import { EntityMainModel } from '../../models/entity-main-model';
import { SfnToolbarComponent } from '../../../../../shared/components/sfn-toolbar/sfn-toolbar.component';
import { SfnSearchBoxComponent } from '../../../../../shared/components/sfn-search-box/sfn-search-box.component';
import { ResponseHandlerService } from '../../../../../shared/public-service/sfnResponseHandlerService';
import { SlideInOutAnimation } from '../../../../../shared/public-animations/animationSlideInOut';
import { FormsModule } from '@angular/forms';
import { SfnReportService } from '../../../../../shared/public-service/sfnReport.service';
import { BrowserStorageService } from '../../../../../shared/public-service/security/browser-storage.service';

@Component({
  selector: 'entity-list',
  standalone: true,
  imports: [FormsModule, SfnDataGridComponent, SfnToolbarComponent, SfnSearchBoxComponent],
  animations: [SlideInOutAnimation],
  templateUrl: './entity-list.component.html'
})
export class EntityListComponent implements OnInit {
  constructor(private entityService: EntityService,
    private responseHandler: ResponseHandlerService,
    private cdr: ChangeDetectorRef,
    private sfnReportService: SfnReportService,
    private cookieService: BrowserStorageService,


  ) { }
  @ViewChild(SfnDataGridComponent) dataGrid!: SfnDataGridComponent;

  ngOnInit(): void {
    const U_Model: any = this.cookieService.getObject('U_Model');

    this.apiUrl = this.entityService.listUrl;
    this.filterModel = new EntityMainModel();
    this.toolbars = [
      {
        title: 'جدید',
        icon: 'fas fa-plus',
        iconColor: null,
        onClick: () => {
          this.entityService.showForm(null, this.dataGrid, false);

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
          this.entityService.showForm(this.selectedRow, this.dataGrid, false);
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

          let delRes = await this.responseHandler.showDeleteYesNoModal();
          if (delRes) {
            let res: any | null = await this.entityService.deleteEntity(this.selectedRow.recordID);
            this.responseHandler.handleResponse(res);
            this.dataGrid.loadData();
          }

        }
      },
      {
        title: 'ساخت کد',
        icon: 'fas fa-trash-alt',
        iconColor: null,
        onClick: async () => {
          if (!this.selectedRow) {
            alert('لطفا یک رکورد را برای ویرایش انتخاب کنید.');
            return;
          }

          let delRes = await this.responseHandler.showYesNoModal('آیا برای ساخت کد مطمئن هستید ؟');
          if (delRes) {
            let res: any | null = await this.entityService.generateCode(this.selectedRow.recordID);
            this.responseHandler.handleResponse(res);
            this.dataGrid.loadData();
          }
        }
      },
      {
        title: 'چاپ لیست'
        , icon: 'fas fa-print',
        onClick: async () => {
          let result: any | null = await this.entityService.getViewReportTokenForFormList(this.filterModel);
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
          let result: any | null = await this.entityService.getViewReportTokenForFormList(this.filterModel);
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
          let result: any | null = await this.entityService.getViewReportTokenForFormList(this.filterModel);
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

  @Input() mainModel: EntityMainModel = new EntityMainModel();
  @Output() mainModelChange = new EventEmitter();

  @Input() parentList: any;


  filterModel: EntityMainModel = new EntityMainModel();
  apiUrl: string | null = '';
  selectedRow: any = null;
  filterIsRed: boolean = false;
  @Input() isCollapsedLinkDiv: boolean = true;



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
      title: 'حذف فیلتر',
      icon: 'fas fa-filter',
      iconColor: null as string | null,
      hidden: true,
      onClick: (toolbar: any) => {
        toolbar.iconColor = null;
        toolbar.hidden = true;

        if (this.mainModel == null)
          this.filterModel = new EntityMainModel();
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
    {
      field: 'entityName', headerName: 'نام موجودیت', width: 150
    },
    { field: 'persianCreateByDate', headerName: 'تاریخ ایجاد', width: 150 },
    { field: 'modifyByName', headerName: 'کاربر ویرایش کننده', width: 150 },
    { field: 'showIndex', headerName: 'ردیف نمایش', width: 150 },
    { field: 'persianModifyByDate', headerName: 'تاریخ ویرایش', width: 150 },
    { field: 'createByName', headerName: 'کاربر ایجاد کننده', width: 150 },
    { field: 'description', headerName: 'توضیحات', flex: 1, minWidth: 200 },
  ];


  onRowSelected(row: any) {
    this.selectedRow = row;
  }

  onSearchChanged(value: string | null) {
    this.filterModel.searchValue = value;
    this.dataGrid.loadData(); // متدی که توی sfn-data-grid برای خواندن مجدد دیتا داری
  }

  onRowDoubleClicked(row: any) {
    this.entityService.showForm(row, this.dataGrid, false);
  }

}
