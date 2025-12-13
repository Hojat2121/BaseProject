import { Component, EventEmitter, Input, Output } from '@angular/core';
import { UsersService } from '../../services';
import { SfnSelectBoxComponent } from '../../../../../shared/components/sfn-select-box/sfn-select-box.component';

@Component({
  selector: 'users-select',
  imports: [SfnSelectBoxComponent,],
  templateUrl: './users-select.component.html',
  styleUrl: './users-select.component.css',
  standalone: true
})
export class UsersSelectComponent {
  constructor(private usersService: UsersService) {
  }
  @Input() displayExpr: string  = 'usersName';
  @Input() valueExpr: string = 'recordID';

  @Input() ngModelValue: any = null;
  @Output() ngModelValueChange = new EventEmitter();

  @Output() onselected = new EventEmitter<object>();

  apiUrl: string = '';
  ngOnInit() {
    this.apiUrl = this.usersService.listUrl;
  }


}
