
import {
  Component,
  Input,
  OnInit,
  OnDestroy,
  ChangeDetectorRef,
  Output,
  EventEmitter
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { AgGridModule } from 'ag-grid-angular';

import {
  ModuleRegistry,
  AllCommunityModule,
  GridApi,
  GridReadyEvent,
  GetRowIdParams
} from 'ag-grid-community';

import { SfnServerPortService } from '../../public-service';
import { ResponseModel } from '../../public-models';
import { Subscription } from 'rxjs';
import { AppConfigService } from '../../public-service/sfnAppConfigService';
import { SfnButtonComponent } from '../sfn-button/sfn-button.component';
import { toPersianDigits } from '../../public-service/persian-number.helper';

ModuleRegistry.registerModules([AllCommunityModule]);

@Component({
  selector: 'sfn-data-grid',
  standalone: true,
  imports: [CommonModule, AgGridModule, SfnButtonComponent],
  templateUrl: './sfn-data-grid.component.html',
  styleUrl: './sfn-data-grid.component.css',
})
export class SfnDataGridComponent implements OnInit, OnDestroy {

  constructor(
    private sfnServerPortService: SfnServerPortService,
    private appConfigService: AppConfigService,
    private cdr: ChangeDetectorRef
  ) { }

  @Input() columns: any[] = [];
  @Input() apiUrl!: string;
  @Input() showCheckbox = false;

  @Output() selectedRowsChange = new EventEmitter<any[]>();

  @Output() rowSelected = new EventEmitter<any>();
  @Output() rowDoubleClicked = new EventEmitter<any>();

  @Input() linksBtn: any = [];
  @Input() isCollapsedLinkDiv = true;

  @Input() defaultColDef: any;

  gridColumns: any[] = [];
  rowData: any[] = [];

  private gridApi!: GridApi;

  // مدل فیلتر
  private filterModel: any = {};

  @Input('filterModel')
  set filterModelInner(value: any) {

    this.filterModel = value ?? {};

    if (this.gridApi) {
      this.currentPage = 1;
      this.loadData();
    }
  }

  // نگهداری انتخاب رکوردها در تمام صفحات
  private selectedRowsMap = new Map<string, any>();

  // جلوگیری از اجرای منطق انتخاب هنگام بازیابی انتخاب‌ها
  private isRestoringSelection = false;

  // شناسه یکتای رکورد در AG Grid
  getRowId = (params: GetRowIdParams): string => {
    return String(params.data.recordID);
  };

  // تنظیمات قالب
  theme: 'light' | 'dark' = 'light';
  private themeSubscription?: Subscription;

  // تنظیمات صفحه‌بندی
  pageSize = 10;
  currentPage = 1;
  totalCount = 0;
  totalPages = 0;

  ngOnInit(): void {

    this.theme = this.appConfigService.currentTheme;

    this.themeSubscription = this.appConfigService.theme$.subscribe((theme) => {

      this.theme = theme;

      if (this.theme === 'dark') {
        this.theme = 'light';
        setTimeout(() => {
          this.theme = 'dark';
        }, 20);
      }
      else {
        this.theme = 'dark';
        setTimeout(() => {
          this.theme = 'light';
        }, 20);
      }

      this.cdr.detectChanges();

    });

    this.defaultColDef = {
      sortable: true,
      filter: false,
      resizable: true,
      suppressMenu: true,
      comparator: () => 0,
      cellRenderer: (params: any) => toPersianDigits(params.value),
      width: 150
    };

  }

  // آماده شدن گرید
  onGridReady(event: GridReadyEvent): void {

    this.gridApi = event.api;

    this.updateGridColumns();

    this.loadData();

  }

  // بارگذاری اطلاعات از سرور
  // بارگذاری اطلاعات از سرور
  loadData(pageIndex?: number): void {

    if (!this.apiUrl || !this.gridApi) return;

    const realPageIndex = pageIndex ?? this.currentPage - 1;

    const requestModel = {
      ...this.filterModel,
      pageIndex: realPageIndex,
      pageSize: this.pageSize
    };

    this.sfnServerPortService.post(this.apiUrl, requestModel, true)

      .then((data: ResponseModel | null) => {

        // جلوگیری از حذف انتخاب‌های قبلی هنگام تعویض صفحه
        this.isRestoringSelection = true;

        this.rowData = data?.selectedList ?? [];

        this.totalCount = data?.selectCount ?? 0;

        this.totalPages = Math.ceil(this.totalCount / this.pageSize);

        this.cdr.detectChanges();

        // پس از به‌روزرسانی گرید، انتخاب‌های قبلی را برگردان
        setTimeout(() => {

          this.restoreSelection();

          this.isRestoringSelection = false;

        }, 50);

      })

      .catch(() => {

        this.isRestoringSelection = false;

        this.rowData = [];

        if (this.theme === 'dark') {
          this.theme = 'light';
          setTimeout(() => {
            this.theme = 'dark';
          }, 20);
        }
        else {
          this.theme = 'dark';
          setTimeout(() => {
            this.theme = 'light';
          }, 20);
        }

        this.cdr.detectChanges();

      });

  }

  // بازیابی انتخاب‌های قبلی پس از بارگذاری صفحه
  // بازیابی انتخاب‌های قبلی پس از بارگذاری اطلاعات صفحه
  private restoreSelection(): void {

    if (!this.gridApi || !this.showCheckbox) return;

    this.gridApi.forEachNode((node) => {

      if (!node.data) return;

      const id = String(node.data.recordID);

      node.setSelected(this.selectedRowsMap.has(id));

    });

  }

  // ایجاد ستون‌های گرید
  private updateGridColumns(): void {

    if (this.showCheckbox) {

      this.gridColumns = [
        {
          headerName: '',
          width: 50,
          minWidth: 50,
          maxWidth: 50,
          pinned: 'right',
          sortable: false,
          resizable: false,
          filter: false,
          suppressMenu: true,

          // انتخاب همه رکوردهای صفحه جاری
          headerCheckboxSelection: true,

          // انتخاب تکی هر ردیف
          checkboxSelection: true
        },

        ...this.columns
      ];

    }
    else {

      this.gridColumns = [...this.columns];

    }

  }

  // تغییر وضعیت انتخاب رکوردها
  // تغییر وضعیت انتخاب رکوردها
  onSelectionChanged(event: any): void {

    if (this.isRestoringSelection) return;

    if (!this.showCheckbox) {
      this.selectedRowsChange.emit(event.api.getSelectedRows());
      return;
    }

    const selectedRows = event.api.getSelectedRows();

    // اگر کاربر با Check All سرستون، همه را از حالت انتخاب خارج کرد
    if (event.source === 'uiSelectAll' && selectedRows.length === 0) {

      // پاک کردن انتخاب‌های تمام صفحات
      this.selectedRowsMap.clear();

      this.selectedRowsChange.emit([]);

      return;
    }

    // شناسه رکوردهای انتخاب‌شده در صفحه جاری
    const selectedIDs = new Set(
      selectedRows.map((row: any) => String(row.recordID))
    );

    // به‌روزرسانی وضعیت رکوردهای همین صفحه
    this.rowData.forEach((row: any) => {

      const id = String(row.recordID);

      if (selectedIDs.has(id)) {
        this.selectedRowsMap.set(id, row);
      }
      else {
        this.selectedRowsMap.delete(id);
      }

    });

    // ارسال تمام رکوردهای انتخاب‌شده از همه صفحات
    this.selectedRowsChange.emit(
      Array.from(this.selectedRowsMap.values())
    );

  }

  // دریافت تمام ردیف‌های انتخاب‌شده از تمام صفحات
  getSelectedRows(): any[] {

    if (this.showCheckbox) {

      return Array.from(this.selectedRowsMap.values());

    }

    if (!this.gridApi) return [];

    return this.gridApi.getSelectedRows();

  }

  // انتخاب ردیف
  onRowClicked(event: any): void {

    if (event.data) {

      this.rowSelected.emit(event.data);

    }

  }

  // دوبار کلیک روی ردیف
  onRowDoubleClicked(event: any): void {

    if (event.data) {

      this.rowSelected.emit(event.data);

      this.rowDoubleClicked.emit(event.data);

    }

  }

  // مرتب‌سازی
  onSortChanged(event: any): void {

    if (!event || !event.api) return;

    const columnStates = event.api.getColumnState();

    const sortedColumn = columnStates.find(
      (c: any) => c.sort != null
    );

    if (sortedColumn) {

      this.filterModel.sortColumn = sortedColumn.colId;

      this.filterModel.sortType = sortedColumn.sort;

    }
    else {

      this.filterModel.sortColumn = null;

      this.filterModel.sortType = null;

    }

    this.currentPage = 1;

    this.loadData();

  }

  // صفحه بعد
  nextPage(): void {

    if (this.currentPage < this.totalPages) {

      this.currentPage++;

      this.loadData();

    }

  }

  // صفحه قبل
  prevPage(): void {

    if (this.currentPage > 1) {

      this.currentPage--;

      this.loadData();

    }

  }

  // رفتن به صفحه مشخص
  goToPage(page: string | number): void {

    const pageNumber = typeof page === 'string'
      ? parseInt(page, 10)
      : page;

    if (
      isNaN(pageNumber) ||
      pageNumber < 1 ||
      pageNumber > this.totalPages ||
      pageNumber === this.currentPage
    ) return;

    this.currentPage = pageNumber;

    this.loadData();

  }

  // پاک کردن تمام انتخاب‌ها
  clearSelection(): void {

    this.selectedRowsMap.clear();

    if (this.gridApi) {

      this.isRestoringSelection = true;

      this.gridApi.deselectAll();

      this.isRestoringSelection = false;

    }

    this.selectedRowsChange.emit([]);

  }

  ngOnDestroy(): void {

    this.themeSubscription?.unsubscribe();

  }

}
