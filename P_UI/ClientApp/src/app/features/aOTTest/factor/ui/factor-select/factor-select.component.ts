import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FactorService } from '../../services/factor.service';
import { SfnSelectBoxComponent } from '../../../../../shared/components/sfn-select-box/sfn-select-box.component';

@Component({
  selector: 'factor-select',
  standalone: true,
  imports: [
    SfnSelectBoxComponent
  ],
  templateUrl: './factor-select.component.html',
  styleUrl: './factor-select.component.css'
})
export class FactorSelectComponent {

  constructor(
    private factorService: FactorService
  ) {
  }


  // ---------------------------------------------------------
  // Select
  // ---------------------------------------------------------

  @Input() displayExpr: string = 'factorName';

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

    this.apiUrl = this.factorService.listUrl;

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


    this.factorService
      .getFactorList(mainModelFilter)
      .then((data: any) => {
        if (data?.selectedList?.length > 0) {
          this.factorService.showForm(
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


    this.factorService.showForm(
      mainModelFilter,
      null,false
    );

  }

}
