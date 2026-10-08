import { Component, EventEmitter, Input, Output } from '@angular/core';
import { MizService } from '../../services/miz.service';
import { SfnSelectBoxComponent } from '../../../../../shared/components/sfn-select-box/sfn-select-box.component';

@Component({
  selector: 'miz-select',
  standalone: true,
  imports: [
    SfnSelectBoxComponent
  ],
  templateUrl: './miz-select.component.html',
  styleUrl: './miz-select.component.css'
})
export class MizSelectComponent {

  constructor(
    private mizService: MizService
  ) {
  }


  // ---------------------------------------------------------
  // Select
  // ---------------------------------------------------------

  @Input() displayExpr: string = 'mizName';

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

  @Output() onselected = new EventEmitter<object>();


  // ---------------------------------------------------------
  // Init
  // ---------------------------------------------------------

  ngOnInit(): void {

    this.apiUrl = this.mizService.listUrl;

  }


  // ---------------------------------------------------------
  // Select Event
  // ---------------------------------------------------------

  onselectedInner(item: any): void {

    this.selectedItem = item ?? null;

    this.onselected.emit(item);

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


    this.mizService
      .getMizList(mainModelFilter)
      .then((data: any) => {
        if (data?.selectedList?.length > 0) {
          this.mizService.showForm(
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


    this.mizService.showForm(
      mainModelFilter,
      null,false
    );

  }

}
