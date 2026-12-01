import { Component, EventEmitter, Input, Output } from '@angular/core';
import { RoleUsersService } from '../../services';
import { SfnSelectBoxComponent } from '../../../../../shared/components/sfn-select-box/sfn-select-box.component';

@Component({
  selector: 'roleUsers-select',
  imports: [SfnSelectBoxComponent,],
  templateUrl: './roleUsers-select.component.html',
  styleUrl: './roleUsers-select.component.css',
  standalone: true
})
export class RoleUsersSelectComponent {
  constructor(private roleUsersService: RoleUsersService) {
  }
  @Input() displayExpr: string  = 'roleUsersName';
  @Input() valueExpr: string = 'recordID';

  @Input() ngModelValue: any = null;
  @Output() ngModelValueChange = new EventEmitter();

  @Output() onSelected = new EventEmitter<object>();

  apiUrl: string = '';
  ngOnInit() {
    this.apiUrl = this.roleUsersService.listUrl;
  }


}
