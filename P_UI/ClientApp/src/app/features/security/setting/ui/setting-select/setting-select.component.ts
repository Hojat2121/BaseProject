import {Component, EventEmitter, Input, Output, OnInit} from '@angular/core';
import {SettingService} from '../../services/setting.service';
import {SfnSelectBoxComponent} from '../../../../../shared/components/sfn-select-box/sfn-select-box.component';

@Component({
  selector: 'setting-select',
  standalone: true,
  imports: [SfnSelectBoxComponent],
  templateUrl: './setting-select.component.html',
  styleUrl: './setting-select.component.css'
})
export class SettingSelectComponent implements OnInit {

  constructor(
    private settingService: SettingService
  ) {}

  // ---------------------------------------------------------
  // Select
  // ---------------------------------------------------------

  @Input() displayExpr: string = 'settingName';
  @Input() valueExpr: string = 'recordID';
  @Input() ngModelValue: any = null;

  @Output() ngModelValueChange = new EventEmitter<any>();

  // ---------------------------------------------------------
  // Filter
  // ---------------------------------------------------------

  /**
   * فیلتر اولیه برای Add
   */
  @Input() filterModel: any = {};

  // ---------------------------------------------------------
  // State
  // ---------------------------------------------------------

  @Input() disabled: boolean = false;

  apiUrl: string = '';

  selectedItem: any = null;

  // ---------------------------------------------------------
  // Events
  // ---------------------------------------------------------

  @Output() onSelected = new EventEmitter<object>();
  @Output() onChanged = new EventEmitter<object>();

  // ---------------------------------------------------------
  // Init
  // ---------------------------------------------------------

  ngOnInit(): void {
    this.apiUrl = this.settingService.listUrl;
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

    this.settingService
      .getSettingList(mainModelFilter)
      .then((data: any) => {
        if (data?.selectedList?.length > 0) {
          this.settingService.showForm(
            data.selectedList[0],
            null,
            false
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

    this.settingService.showForm(
      mainModelFilter,
      null,
      false
    );
  }

}
