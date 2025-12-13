import { Component, EventEmitter, Input, Output } from '@angular/core';
import { EntityService } from '../../services';
import { SfnSelectBoxComponent } from '../../../../../shared/components/sfn-select-box/sfn-select-box.component';

@Component({
  selector: 'entity-select',
  imports: [SfnSelectBoxComponent,],
  templateUrl: './entity-select.component.html',
  styleUrl: './entity-select.component.css',
  standalone: true
})
export class EntitySelectComponent {
  constructor(private entityService: EntityService) {
  }
  @Input() displayExpr: string  = 'entityName';
  @Input() valueExpr: string = 'recordID';

  @Input() ngModelValue: any = null;
  @Output() ngModelValueChange = new EventEmitter();

  @Output() onselected = new EventEmitter<object>();

  apiUrl: string = '';
  ngOnInit() {
    this.apiUrl = this.entityService.listUrl;
  }


}
