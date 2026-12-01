
import { Component, Input, Output, EventEmitter, OnInit } from '@angular/core';

import { NzSelectModule } from 'ng-zorro-antd/select';
import { FormsModule } from '@angular/forms';
import { SfnServerPortService } from '../../public-service';
import { ResponseModel } from '../../public-models';

@Component({
  selector: 'app-sfn-select-box',
  templateUrl: './sfn-select-box.component.html',
  styleUrls: ['./sfn-select-box.component.css'],
  standalone: true,
  imports: [NzSelectModule, FormsModule]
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
  @Output() ngModelValueChange = new EventEmitter<any>();

  @Output() modelChange = new EventEmitter<any>();
  @Output() onChanged = new EventEmitter<any>();
  @Output() onSelected = new EventEmitter<any>();

  @Input() filterModel: any = {
    pageIndex: 1,
    pageSize: 10,
    sortColumn: 'recordId',
    sortType: 'desc',
    searchValue: null,
    elementType: 'selectBox'
  };

  listOfOptions: Array<{
    label: string;
    value: string;
    data: object;
  }> = [];

  loading = false;
  pageIndex = 1;
  hasMore = true;
  searchValue = '';

  constructor(
    private sfnServerPortService: SfnServerPortService
  ) { }

  ngOnInit(): void {

    if (this.ngModelValue) {
      // اگر مقدار اولیه داریم،
      // فقط اطلاعات همان رکورد را دریافت می‌کنیم.
      this.loadInitialValue();
    } else {
      // در غیر این صورت لیست عادی را دریافت می‌کنیم.
      this.loadData();
    }
  }

  /**
   * دریافت مقدار اولیه
   *
   * نکته:
   * اینجا دیگر onValueChange را صدا نمی‌زنیم.
   * چون این تغییر توسط برنامه انجام شده و کاربر انتخابی انجام نداده است.
   */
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

        // فقط گزینه اولیه را به لیست اضافه می‌کنیم
        this.listOfOptions = [item];

        // مقدار ngModel را تنظیم می‌کنیم
        this.ngModelValue = item.value;
      }

      this.loading = false;

    }).catch(() => {
      this.loading = false;
    });
  }

  /**
   * رسیدن به انتهای Select
   */
  onScrollToEnd(): void {

    if (this.hasMore && !this.loading) {
      this.pageIndex++;
      this.loadData();
    }
  }

  /**
   * جستجو
   */
  onSearch(value: any): void {

    this.pageIndex = 1;
    this.searchValue = value;

    this.listOfOptions = [];
    this.hasMore = true;

    this.loadData();
  }

  /**
   * تغییر مقدار توسط کاربر
   *
   * این متد فقط از طریق:
   *
   * (ngModelChange)="onValueChange($event)"
   *
   * فراخوانی می‌شود.
   */
  onValueChange(value: any): void {


    this.ngModelValue = value;

    // اطلاع تغییر مقدار
    this.modelChange.emit(value);

    // پشتیبانی از [(ngModelValue)]
    this.ngModelValueChange.emit(value);

    // پیدا کردن آیتم انتخاب‌شده
    const selectedItem = this.listOfOptions.find(
      x => x.value === value
    );

    this.onChanged.emit(selectedItem?.data);
    // تغییر انتخاب

    // اگر آیتم وجود داشت، اطلاعات اصلی آن را ارسال کن
    if (selectedItem) {
      this.onSelected.emit(selectedItem.data);
    }
  }

  /**
   * دریافت اطلاعات Select
   */
  private loadData(): void {

    this.loading = true;

    this.filterModel.pageIndex = this.pageIndex - 1;
    //this.filterModel.pageSize = this.pageSize;
    this.filterModel.searchValue = this.searchValue;

    this.sfnServerPortService
      .post(this.apiUrl, this.filterModel)
      .then((res: ResponseModel | null) => {

        const items = res?.selectedList?.map((x: any) => ({
          label: x[this.displayExpr],
          value: x[this.valueExpr],
          data: x
        })) ?? [];

        if (this.pageIndex === 1) {
          this.listOfOptions = items;
        } else {
          this.listOfOptions = [
            ...this.listOfOptions,
            ...items
          ];
        }

        // اگر تعداد دریافتی کمتر از pageSize باشد
        // یعنی رکورد بیشتری وجود ندارد.
        this.hasMore = items.length === this.pageSize;

        this.loading = false;

      })
      .catch(() => {
        this.loading = false;
      });
  }
}
