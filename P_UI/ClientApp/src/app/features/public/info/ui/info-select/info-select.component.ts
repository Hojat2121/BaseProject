import { Component, EventEmitter, Input, Output } from '@angular/core';
import { InfoService } from '../../services/info.service';
import { SfnSelectBoxComponent } from '../../../../../shared/components/sfn-select-box/sfn-select-box.component';

@Component({
  selector: 'info-select',
  standalone: true,
  imports: [
    SfnSelectBoxComponent
  ],
  templateUrl: './info-select.component.html',
  styleUrl: './info-select.component.css'
})
export class InfoSelectComponent {

  constructor(
    private infoService: InfoService
  ) {
  }


  // ---------------------------------------------------------
  // Select
  // ---------------------------------------------------------

  @Input() displayExpr: string = 'infoName';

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
   *   infoTypeEnName: 'ProjectType'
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

    this.apiUrl = this.infoService.listUrl;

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


    this.infoService
      .getInfoList(mainModelFilter)
      .then((data: any) => {
        if (data?.selectedList?.length > 0) {
          this.infoService.showForm(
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


    this.infoService.showForm(
      mainModelFilter,
      null,false
    );

  }

}
