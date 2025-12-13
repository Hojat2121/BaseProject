import { Component, Input, Output, EventEmitter, OnInit } from '@angular/core';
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

  @Input() displayExpr: string = 'subSystemName';
  @Input() valueExpr: string = 'recordID';

  /** مقدار پیشفرض */
  @Input() ngModelValue: any = null;
  @Output() ngModelValueChange = new EventEmitter();

  @Output() modelChange = new EventEmitter<string>();
  @Output() onchanged = new EventEmitter<string>();
  @Output() onselected = new EventEmitter<object>();

  listOfOptions: Array<{ label: string; value: string; data: object }> = [];
  loading = false;
  pageIndex = 1;
  hasMore = true;
  searchValue = '';

  filterModel: any = {
    pageIndex: 1,
    pageSize: 10,
    sortColumn: 'recordId',
    sortType: 'desc',
    searchValue: null,
    elementType: 'selectBox'
  };

  constructor(
    private sfnServerPortService: SfnServerPortService
  ) { }

  ngOnInit(): void {
    if (this.ngModelValue) {
      this.loadInitialValue();
    } else {
      this.loadData();
    }
  }

  private loadInitialValue(): void {
    this.loading = true;
    this.sfnServerPortService.post(this.apiUrl, {
      ...this.filterModel,
      recordID: this.ngModelValue,
      pageIndex: 0,
      pageSize: 1
    }).then((res: ResponseModel | null) => {
      const item = res?.selectedList?.map((x: any) => ({
        label: x[this.displayExpr],
        value: x[this.valueExpr],
        data: x
      }))[0];

      if (item) {
        this.listOfOptions = [item];
        this.onValueChange(this.ngModelValue);
      }

      this.loading = false;
    }).catch(() => {
      this.loading = false;
    });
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
    this.ngModelValue = value;
    this.modelChange.emit(value);
    this.ngModelValueChange.emit(value);
    this.onchanged.emit(value);

    const selectedItem = this.listOfOptions.find(x => x.value === value);
    if (selectedItem) {
      this.onselected.emit(selectedItem.data);
    }
  }

  private loadData(): void {
    this.loading = true;

    this.filterModel.pageIndex = this.pageIndex - 1;
    this.filterModel.pageSize = this.pageSize;
    this.filterModel.searchValue = this.searchValue;

    this.sfnServerPortService.post(this.apiUrl, this.filterModel).then((res: ResponseModel | null) => {
      const items = res?.selectedList?.map((x: any) => ({
        label: x[this.displayExpr],
        value: x[this.valueExpr],
        data: x
      })) ?? [];

      if (this.pageIndex === 1) {
        this.listOfOptions = items;
      } else {
        this.listOfOptions = [...this.listOfOptions, ...items];
      }

      this.hasMore = items.length === this.pageSize;
      this.loading = false;
    }).catch(() => {
      this.loading = false;
    });
  }
}
