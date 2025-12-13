import { Component, EventEmitter, Input, Output } from '@angular/core';
import { MenuService } from '../../services';
import { SfnSelectBoxComponent } from '../../../../../shared/components/sfn-select-box/sfn-select-box.component';

@Component({
  selector: 'menu-select',
  imports: [SfnSelectBoxComponent,],
  templateUrl: './menu-select.component.html',
  styleUrl: './menu-select.component.css',
  standalone: true
})
export class MenuSelectComponent {
  constructor(private menuService: MenuService) {
  }
  @Input() displayExpr: string  = 'menuName';
  @Input() valueExpr: string = 'recordID';

  @Input() ngModelValue: any = null;
  @Output() ngModelValueChange = new EventEmitter();

  @Output() onselected = new EventEmitter<object>();

  apiUrl: string = '';
  ngOnInit() {
    this.apiUrl = this.menuService.listUrl;
  }


}
