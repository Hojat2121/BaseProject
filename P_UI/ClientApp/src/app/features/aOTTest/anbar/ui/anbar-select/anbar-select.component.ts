import {Component, EventEmitter, Input, Output, OnInit} from '@angular/core';
import {AnbarService} from '../../services/anbar.service';
import {SfnSelectBoxComponent} from '../../../../../shared/components/sfn-select-box/sfn-select-box.component';

@Component({
  selector: 'anbar-select',
  standalone: true,
  imports: [SfnSelectBoxComponent],
  templateUrl: './anbar-select.component.html',
  styleUrl: './anbar-select.component.css'
})
export class AnbarSelectComponent implements OnInit {

  constructor(
    private anbarService: AnbarService
  ) {}

  // ---------------------------------------------------------
  // Select
  // ---------------------------------------------------------

  @Input() displayExpr: string = 'anbarName';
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
    this.apiUrl = this.anbarService.listUrl;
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

    this.anbarService
      .getAnbarList(mainModelFilter)
      .then((data: any) => {
        if (data?.selectedList?.length > 0) {
          this.anbarService.showForm(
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

    this.anbarService.showForm(
      mainModelFilter,
      null,
      false
    );
  }

}
