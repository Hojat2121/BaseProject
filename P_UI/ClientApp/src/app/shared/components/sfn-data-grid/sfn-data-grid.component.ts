import { Component, Input, OnInit, OnDestroy, ChangeDetectorRef, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AgGridModule } from 'ag-grid-angular';
import { ModuleRegistry, AllCommunityModule, GridApi, GridReadyEvent } from 'ag-grid-community';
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


  private filterModel: any = {};
  @Input('filterModel')
  set filterModelInner(value: any) {

    this.filterModel = value;

    // اگر Grid آماده است، اطلاعات را دوباره بخوان
    if (this.gridApi) {
      this.currentPage = 1;
      this.loadData();
    }
  }




  @Input() linksBtn: any = [];
  @Input() isCollapsedLinkDiv = true;

  @Output() rowSelected = new EventEmitter<any>();
  @Output() rowDoubleClicked = new EventEmitter<any>();

  rowData: any[] = [];
  private gridApi!: GridApi;

  @Input() defaultColDef: any;

  theme: 'light' | 'dark' = 'light';
  private themeSubscription?: Subscription;

  // تنظیمات صفحه‌بندی
  pageSize: number = 10;
  currentPage: number = 1;
  totalCount: number = 0;
  totalPages: number = 0;

  ngOnInit(): void {




    this.theme = this.appConfigService.currentTheme;
    this.themeSubscription = this.appConfigService.theme$.subscribe((theme) => {
      this.theme = theme;
      if (this.theme == 'dark') {
        this.theme = 'light'; setTimeout(() => { this.theme = 'dark' }, 20);

      }
      else {
        this.theme = 'dark'; setTimeout(() => { this.theme = 'light' }, 20);
      }

      this.cdr.detectChanges();
    });



    this.defaultColDef = {
      sortable: true,
      filter: false,
      resizable: true,
      suppressMenu: true, // اختیاری
      comparator: () => 0,
      cellRenderer: (params: any) => toPersianDigits(params.value),
      width: 150, // ✅ عرض ثابت اولیه
    };


  }

  onGridReady(event: GridReadyEvent) {
    this.gridApi = event.api;
    this.loadData(); // بارگذاری اولیه بعد از آماده شدن grid
  }

  // متد اصلی بارگذاری داده‌ها
  loadData(pageIndex?: number) {
    if (!this.apiUrl || !this.gridApi) return; // ایمن‌سازی

    const realPageIndex = pageIndex ?? this.currentPage - 1;
    const requestModel = { ...this.filterModel, pageIndex: realPageIndex * this.pageSize, pageSize: this.pageSize };
    this.sfnServerPortService.post(this.apiUrl, requestModel, true)
      .then((data: ResponseModel | null) => {
        this.rowData = data?.selectedList ?? [];
        this.totalCount = data?.selectCount ?? 0;
        this.totalPages = Math.ceil(this.totalCount / this.pageSize);

        this.cdr.detectChanges(); // به‌روزرسانی view
      })
      .catch(() => {
        this.rowData = [];


        if (this.theme == 'dark') {
          this.theme = 'light'; setTimeout(() => { this.theme = 'dark' }, 20);

        }
        else {
          this.theme = 'dark'; setTimeout(() => { this.theme = 'light' }, 20);
        }


        this.cdr.detectChanges();
      });
  }

  ngOnDestroy(): void {
    this.themeSubscription?.unsubscribe();
  }

  // کنترل صفحه‌بندی
  nextPage() {
    if (this.currentPage < this.totalPages) {
      this.currentPage++;
      this.loadData();
    }
  }

  prevPage() {
    if (this.currentPage > 1) {
      this.currentPage--;
      this.loadData();
    }
  }

  goToPage(page: string | number) {
    const pageNumber = typeof page === 'string' ? parseInt(page, 10) : page;
    if (isNaN(pageNumber) || pageNumber < 1 || pageNumber > this.totalPages || pageNumber === this.currentPage) return;

    this.currentPage = pageNumber;
    this.loadData();
  }

  // انتخاب ردیف
  onRowClicked(event: any) {
    if (event.data) {
      this.rowSelected.emit(event.data);
    }
  }

  onRowDoubleClicked(event: any) {
    if (event.data) {
      this.rowSelected.emit(event.data);
      this.rowDoubleClicked.emit(event.data);
    }
  }

  // مرتب‌سازی
  onSortChanged(event: any) {
    if (!event || !event.api) return;

    // وضعیت ستون‌ها (از جمله sort) رو می‌گیریم
    const columnStates = event.api.getColumnState();

    // پیدا کردن اولین ستونی که sort داره
    const sortedColumn = columnStates.find((c: any) => c.sort != null);

    if (sortedColumn) {
      this.filterModel.sortColumn = sortedColumn.colId;
      this.filterModel.sortType = sortedColumn.sort; // 'asc' یا 'desc'
    } else {
      this.filterModel.sortColumn = null;
      this.filterModel.sortType = null;
    }

    this.currentPage = 1;
    this.loadData();
  }
}
