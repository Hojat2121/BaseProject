import {Component, EventEmitter, Input, Output, OnInit} from '@angular/core';
import {AnbarKalaService} from '../../services/anbarKala.service';
import {SfnSelectBoxComponent} from '../../../../../shared/components/sfn-select-box/sfn-select-box.component';

@Component({
  selector: 'anbarKala-select',
  standalone: true,
  imports: [SfnSelectBoxComponent],
  templateUrl: './anbarKala-select.component.html',
  styleUrl: './anbarKala-select.component.css'
})
export class AnbarKalaSelectComponent implements OnInit {

  constructor(
    private anbarKalaService: AnbarKalaService
  ) {}

  // ---------------------------------------------------------
  // Select
  // ---------------------------------------------------------

  @Input() displayExpr: string = 'anbarKalaName';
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
    this.apiUrl = this.anbarKalaService.listUrl;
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

    this.anbarKalaService
      .getAnbarKalaList(mainModelFilter)
      .then((data: any) => {
        if (data?.selectedList?.length > 0) {
          this.anbarKalaService.showForm(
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

    this.anbarKalaService.showForm(
      mainModelFilter,
      null,
      false
    );
  }

}
