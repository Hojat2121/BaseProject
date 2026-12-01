import {Component, EventEmitter, Input, Output, OnInit} from '@angular/core';
import {KalaService} from '../../services/kala.service';
import {SfnSelectBoxComponent} from '../../../../../shared/components/sfn-select-box/sfn-select-box.component';

@Component({
  selector: 'kala-select',
  standalone: true,
  imports: [SfnSelectBoxComponent],
  templateUrl: './kala-select.component.html',
  styleUrl: './kala-select.component.css'
})
export class KalaSelectComponent implements OnInit {

  constructor(
    private kalaService: KalaService
  ) {}

  // ---------------------------------------------------------
  // Select
  // ---------------------------------------------------------

  @Input() displayExpr: string = 'kalaName';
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
    this.apiUrl = this.kalaService.listUrl;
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

    this.kalaService
      .getKalaList(mainModelFilter)
      .then((data: any) => {
        if (data?.selectedList?.length > 0) {
          this.kalaService.showForm(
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

    this.kalaService.showForm(
      mainModelFilter,
      null,
      false
    );
  }

}
