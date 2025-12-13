import { Component, EventEmitter, Input, Output } from '@angular/core';
import { RoleService } from '../../services';
import { SfnSelectBoxComponent } from '../../../../../shared/components/sfn-select-box/sfn-select-box.component';

@Component({
  selector: 'role-select',
  imports: [SfnSelectBoxComponent,],
  templateUrl: './role-select.component.html',
  styleUrl: './role-select.component.css',
  standalone: true
})
export class RoleSelectComponent {
  constructor(private roleService: RoleService) {
  }
  @Input() displayExpr: string  = 'roleName';
  @Input() valueExpr: string = 'recordID';

  @Input() ngModelValue: any = null;
  @Output() ngModelValueChange = new EventEmitter();

  @Output() onselected = new EventEmitter<object>();

  apiUrl: string = '';
  ngOnInit() {
    this.apiUrl = this.roleService.listUrl;
  }


}
