import {
  ChangeDetectorRef,
  Component,
  EventEmitter,
  Input,
  OnInit,
  OnChanges,
  Output,
  ViewChild,
  SimpleChanges
} from '@angular/core';

import { SfnDataGridComponent } from '../../../../../shared/components/sfn-data-grid/sfn-data-grid.component';
import { EntityFieldService } from '../../services/entityField.service';
import { EntityFieldMainModel } from '../../models/entityField-main-model';
import { SfnToolbarComponent } from '../../../../../shared/components/sfn-toolbar/sfn-toolbar.component';
import { SfnSearchBoxComponent } from '../../../../../shared/components/sfn-search-box/sfn-search-box.component';
import { ResponseHandlerService } from '../../../../../shared/public-service/sfnResponseHandlerService';
import { SlideInOutAnimation } from '../../../../../shared/public-animations/animationSlideInOut';
import { FormsModule } from '@angular/forms';
import { SfnReportService } from '../../../../../shared/public-service/sfnReport.service';
import { BrowserStorageService } from '../../../../../shared/public-service/security/browser-storage.service';

@Component({
  selector: 'entityField-list',
  standalone: true,
  imports: [FormsModule, SfnDataGridComponent, SfnToolbarComponent, SfnSearchBoxComponent],
  animations: [SlideInOutAnimation],
  templateUrl: './entityField-list.component.html'
})
export class EntityFieldListComponent implements OnInit {
  constructor(private entityFieldService: EntityFieldService,
    private responseHandler: ResponseHandlerService,
    private cdr: ChangeDetectorRef,
    private sfnReportService: SfnReportService,
    private cookieService: BrowserStorageService,


  ) { }
  @ViewChild(SfnDataGridComponent) dataGrid!: SfnDataGridComponent;

  ngOnInit(): void {
    const U_Model: any = this.cookieService.getObject('U_Model');

    this.apiUrl = this.entityFieldService.listUrl;
    this.toolbars = [
      {
        title: 'جدید',
        icon: 'fas fa-plus',
        iconColor: null,
        onClick: () => {
          
          this.entityFieldService.showForm(JSON.parse(JSON.stringify(this.filterModel)), this.dataGrid, false);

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
          this.showSelectedRecord(this.selectedRow.recordID)
         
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

          const yesOrNo = await this.responseHandler.showDeleteYesNoModal();

          if (!yesOrNo) {
            return;
          }

          const result = await this.entityFieldService.deleteEntityField(this.selectedRow.recordID);
          this.responseHandler.handleResponse(result);

          this.dataGrid.loadData();
        }
      },
      {
        title: 'چاپ لیست'
        , icon: 'fas fa-print',
        onClick: async () => {
          let result: any | null = await this.entityFieldService.getViewReportTokenForFormList(this.filterModel);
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
          let result: any | null = await this.entityFieldService.getViewReportTokenForFormList(this.filterModel);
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
          let result: any | null = await this.entityFieldService.getViewReportTokenForFormList(this.filterModel);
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



  @Output() mainModelChange = new EventEmitter();

  @Input() entityRecordID: string | null = null;



  @Input() parentList: any;




  @Input() filterModel: EntityFieldMainModel = new EntityFieldMainModel();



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
    
    { field: 'rowNum', headerName: 'ردیف', width: 70},
    { field: 'entityFieldName', headerName: 'عنوان فارسی', width: 150},
    { field: 'entityFieldEnName', headerName: 'عنوان انگلیسی', width: 150 },
    { field: 'elementTypeInfoName', headerName: 'نوع نمایش', width: 150 },
    { field: 'isDisabled', headerName: 'نمایش غیر فعال', width: 150 },
    { field: 'isRelationship', headerName: 'فیلد رابط', width: 150 },
    { field: 'relationshipEntityName', headerName: 'جدول ارتباطی', flex: 1 },
  ];


  onRowSelected(row: any) {
    this.selectedRow = row;
  }

  onSearchChanged(value: string | null) {
    this.filterModel = {
      ...this.filterModel,
      searchValue: value
    };
  }

  onRowDoubleClicked(row: any) {
    this.showSelectedRecord(row.recordID);
  }

  showSelectedRecord(recordID: string | null) {
    this.entityFieldService
      .getEntityFieldList({ recordID: this.selectedRow.recordID })
      .then((data: any) => {
        if (data?.selectedList?.length > 0) {
          this.entityFieldService.showForm(
            data.selectedList[0],
            this.dataGrid, false
          );
        }
      });
  }

}
