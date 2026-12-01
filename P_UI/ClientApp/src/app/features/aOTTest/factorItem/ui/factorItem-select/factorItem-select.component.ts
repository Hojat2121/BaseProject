import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FactorItemService } from '../../services/factorItem.service';
import { SfnSelectBoxComponent } from '../../../../../shared/components/sfn-select-box/sfn-select-box.component';

@Component({
  selector: 'factorItem-select',
  standalone: true,
  imports: [
    SfnSelectBoxComponent
  ],
  templateUrl: './factorItem-select.component.html',
  styleUrl: './factorItem-select.component.css'
})
export class FactorItemSelectComponent {

  constructor(
    private factorItemService: FactorItemService
  ) {
  }


  // ---------------------------------------------------------
  // Select
  // ---------------------------------------------------------

  @Input() displayExpr: string = 'factorItemName';

  @Input() valueExpr: string = 'recordID';

  @Input() ngModelValue: any = null;

  @Output() ngModelValueChange = new EventEmitter<any>();


  // fast filter with attr

  // ---------------------------------------------------------
  // Filter
  // ---------------------------------------------------------

  /**
   * فیلتر اولیه برای Add
   *
   * مثال:
   * {
   *   ...
   * }
   */
  @Input() filterModel: any = {};


  // ---------------------------------------------------------
  // State
  // ---------------------------------------------------------

  @Input() disabled: boolean = false;

  apiUrl: string = '';

  /**
   * آخرین رکورد انتخاب شده
   *
   * onselected از SfnSelectBoxComponent
   * کل object رکورد را برمی‌گرداند.
   */
  selectedItem: any = null;


  // ---------------------------------------------------------
  // Events
  // ---------------------------------------------------------

  @Output() onSelected = new EventEmitter<object>();


  // ---------------------------------------------------------
  // Init
  // ---------------------------------------------------------

  ngOnInit(): void {

    this.apiUrl = this.factorItemService.listUrl;

  }


  // ---------------------------------------------------------
  // Select Event
  // ---------------------------------------------------------

  onselectedInner(item: any): void {

    this.selectedItem = item ?? null;

    this.onSelected.emit(item);

  }


  // ---------------------------------------------------------
  // Edit
  // ---------------------------------------------------------

  edit(): void {
    debugger;

    if (this.ngModelValue == null) {
      return;
    }


    const mainModelFilter = {
      recordID: this.ngModelValue
    };


    this.factorItemService
      .getFactorItemList(mainModelFilter)
      .then((data: any) => {
        if (data?.selectedList?.length > 0) {
          this.factorItemService.showForm(
            data.selectedList[0],
            null,false
          );
        }
      });

  }


  // ---------------------------------------------------------
  // Add
  // ---------------------------------------------------------

  add(): void {
    debugger;
    /**
     * کپی مستقل از filterModel
     * تا object اصلی parent تغییر نکند.
     */
    const mainModelFilter = {
      ...this.filterModel
    };


    this.factorItemService.showForm(
      mainModelFilter,
      null,false
    );

  }

}
