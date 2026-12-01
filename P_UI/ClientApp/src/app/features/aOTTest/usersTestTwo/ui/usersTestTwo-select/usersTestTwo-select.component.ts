import {Component, EventEmitter, Input, Output, OnInit} from '@angular/core';
import {UsersTestTwoService} from '../../services/usersTestTwo.service';
import {SfnSelectBoxComponent} from '../../../../../shared/components/sfn-select-box/sfn-select-box.component';

@Component({
  selector: 'usersTestTwo-select',
  standalone: true,
  imports: [SfnSelectBoxComponent],
  templateUrl: './usersTestTwo-select.component.html',
  styleUrl: './usersTestTwo-select.component.css'
})
export class UsersTestTwoSelectComponent implements OnInit {

  constructor(
    private usersTestTwoService: UsersTestTwoService
  ) {}

  // ---------------------------------------------------------
  // Select
  // ---------------------------------------------------------

  @Input() displayExpr: string = 'usersTestTwoName';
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
    this.apiUrl = this.usersTestTwoService.listUrl;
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

    this.usersTestTwoService
      .getUsersTestTwoList(mainModelFilter)
      .then((data: any) => {
        if (data?.selectedList?.length > 0) {
          this.usersTestTwoService.showForm(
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

    this.usersTestTwoService.showForm(
      mainModelFilter,
      null,
      false
    );
  }

}
