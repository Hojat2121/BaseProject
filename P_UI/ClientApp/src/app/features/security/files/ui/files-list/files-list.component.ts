import { ChangeDetectorRef, Component, EventEmitter, Input, OnInit, Output, ViewChild } from '@angular/core';
import { SfnDataGridComponent } from '../../../../../shared/components/sfn-data-grid/sfn-data-grid.component';
import { FilesService } from '../../services/files.service';
import { FilesMainModel } from '../../models/files-main-model';
import { SfnToolbarComponent } from '../../../../../shared/components/sfn-toolbar/sfn-toolbar.component';
import { SfnSearchBoxComponent } from '../../../../../shared/components/sfn-search-box/sfn-search-box.component';
import { ResponseHandlerService } from '../../../../../shared/public-service/sfnResponseHandlerService';
import { SlideInOutAnimation } from '../../../../../shared/public-animations/animationSlideInOut';
import { FormsModule } from '@angular/forms';
import { SfnReportService } from '../../../../../shared/public-service/sfnReport.service';
import { BrowserStorageService } from '../../../../../shared/public-service/security/browser-storage.service';

@Component({
  selector: 'files-list',
  standalone: true,
  imports: [
    FormsModule,
    SfnDataGridComponent,
    SfnToolbarComponent,
    SfnSearchBoxComponent
  ],
  animations: [SlideInOutAnimation],
  templateUrl: './files-list.component.html'
})
export class FilesListComponent implements OnInit {

  constructor(
    private filesService: FilesService,
    private responseHandler: ResponseHandlerService,
    private cdr: ChangeDetectorRef,
    private sfnReportService: SfnReportService,
    private cookieService: BrowserStorageService
  ) { }

  @ViewChild(SfnDataGridComponent) dataGrid!: SfnDataGridComponent;

  @Input() mainModel: FilesMainModel = new FilesMainModel();
  @Output() mainModelChange = new EventEmitter();

  @Input() parentList: any;

  @Input() filterModel: FilesMainModel = new FilesMainModel();
  apiUrl: string | null = '';
  selectedRow: any = null;
  filterIsRed: boolean = false;
  @Input() isCollapsedLinkDiv: boolean = true;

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
          this.filterModel = new FilesMainModel();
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
    { field: 'filesName', headerName: 'نام', width: 150 },
    { field: 'description', headerName: 'توضیحات', flex: 1, minWidth: 200 },
    //{ field: 'base64', headerName: 'فایل کد شده', width: 150 },
    //{ field: 'baseTableName', headerName: 'نام جدول مرجع', width: 150 },
    //{ field: 'createByDate', headerName: 'تاریخ ایجاد', width: 150 },
    //{ field: 'modifyByDate', headerName: 'تاریخ ویرایش', width: 150 },
    //{ field: 'modifyByName', headerName: 'نام ویرایش کننده', width: 150 },
    //{ field: 'createByName', headerName: 'نام ایجاد کننده', width: 150 },
    //{ field: 'isActive', headerName: 'وضعیت فعال', width: 150 },
    //{ field: 'showIndex', headerName: 'اولویت نمایش', width: 150 },
    //{ field: 'numberCode', headerName: 'کد فایل', width: 150 },
    //{ field: 'filesName', headerName: 'نام فایل', width: 150 },
    //{ field: 'filesEnName', headerName: 'کد لاتین فایل', width: 150 },
    //{ field: 'recordID', headerName: 'رکورد آی دی', width: 150 },
  ];

  ngOnInit(): void {
    const U_Model: any = this.cookieService.getObject('U_Model');

    this.apiUrl = this.filesService.listUrl;
    this.toolbars = [
      {
        title: 'جدید',
        icon: 'fas fa-plus',
        iconColor: null,
        onClick: () => {
          this.filesService.showForm({ ...this.filterModel, isActive: true }, this.dataGrid, false);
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
          this.filesService.showForm(this.selectedRow, this.dataGrid, false);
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

          let res: any | null = await this.filesService.deleteFiles(this.selectedRow.recordID);
          this.responseHandler.handleResponse(res);
          this.dataGrid.loadData();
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
  }

  onSearchChanged(value: string | null): void {
    this.filterModel.searchValue = value;
    this.dataGrid.loadData();
  }

  onRowDoubleClicked(row: any): void {
    this.filesService.showForm(row, this.dataGrid, false);
  }
}
