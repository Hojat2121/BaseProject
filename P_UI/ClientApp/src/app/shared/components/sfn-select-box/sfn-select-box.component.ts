import { Component, Input, Output, EventEmitter, OnInit } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { CommonModule } from '@angular/common';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { FormsModule } from '@angular/forms';
import { SfnServerPortService } from '../../public-service';
import { ResponseModel } from '../../public-models';

@Component({
  selector: 'app-sfn-select-box',
  templateUrl: './sfn-select-box.component.html',
  styleUrls: ['./sfn-select-box.component.css'],
  standalone: true,
  imports: [CommonModule, NzSelectModule, FormsModule]
})
export class SfnSelectBoxComponent implements OnInit {
  @Input() apiUrl: string = '';
  @Input() pageSize: number = 10;
  @Input() placeholder: string = 'انتخاب کنید';
  @Input() disabled: boolean = false;
  @Input() clearable: boolean = true;

  @Output() modelChange = new EventEmitter<string>();
  @Output() onchanged = new EventEmitter<string>();
  @Output() onselected = new EventEmitter<object>();

  listOfOptions: Array<{ label: string; value: string;data:object }> = [];
  value: string | null = null;
  loading = false;
  pageIndex = 1;
  hasMore = true;
  searchValue = '';

  @Input() displayExpr: string = 'subSystemName';
  @Input() valueExpr: string = 'recordID';

  @Input('filterModel')
  set filterModelInner(filterModelValue: any) {
    this.filterModel = filterModelValue;
    this.pageIndex = 1;    // اگر مدل فیلتر جدید وارد شد، صفحه را ریست کن
    this.listOfOptions = [];
    this.loadData();
  }

  filterModel: any = {
    pageIndex: 1,
    pageSize: 10,
    sortColumn: 'recordId',
    sortType: 'desc',
    searchValue: null,
    elementType: 'selectBox'
  };

  constructor(
    private http: HttpClient,
    private sfnServerPortService: SfnServerPortService
  ) { }

  ngOnInit(): void {
    this.loadData();
  }

  onScrollToEnd(): void {
    if (this.hasMore && !this.loading) {
      this.pageIndex++;
      this.loadData();
    }
  }

  onSearch(value: any): void {
    this.pageIndex = 1;
    this.searchValue = value;
    this.listOfOptions = [];
    this.hasMore = true;
    this.loadData();
  }

  onValueChange(value: any): void {
    this.value = value;
    this.modelChange.emit(value);
    this.onchanged.emit(value);

    const selectedItem = this.listOfOptions.find(x => x.value === value);
    if (selectedItem) {
      this.onselected.emit(selectedItem.data);
    }
  }

  private loadData(): void {
    this.loading = true;

    this.filterModel.pageIndex = this.pageIndex-1;
    this.filterModel.pageSize = this.pageSize;
    this.filterModel.searchValue = this.searchValue;

    this.sfnServerPortService.post(this.apiUrl, this.filterModel).then((res: ResponseModel | null) => {
      const items = res?.selectedList?.map((x: any) => ({
        label: x[this.displayExpr],
        value: x[this.valueExpr],
        data : x
      })) ?? [];

      if (this.pageIndex === 1) {
        this.listOfOptions = items; // ریست لیست برای صفحه اول و جستجو
      } else {
        this.listOfOptions = [...this.listOfOptions, ...items]; // اضافه کردن برای صفحات بعدی
      }

      this.hasMore = items.length === this.pageSize;
      this.loading = false;
    }).catch(() => {
      this.loading = false;
    });
  }
}
