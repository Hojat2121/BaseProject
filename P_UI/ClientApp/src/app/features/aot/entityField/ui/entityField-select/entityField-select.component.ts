import { Component, EventEmitter, Input, Output } from '@angular/core';
import { EntityFieldService } from '../../services/entityField.service';
import { SfnSelectBoxComponent } from '../../../../../shared/components/sfn-select-box/sfn-select-box.component';

@Component({
  selector: 'entityField-select',
  imports: [SfnSelectBoxComponent,],
  templateUrl: './entityField-select.component.html',
  styleUrl: './entityField-select.component.css',
  standalone: true
})
export class EntityFieldSelectComponent {
  constructor(private entityFieldService: EntityFieldService) {
  }
  @Input() displayExpr: string  = 'entityFieldName';
  @Input() valueExpr: string = 'recordID';

  @Input() ngModelValue: any = null;
  @Output() ngModelValueChange = new EventEmitter();

  @Output() onSelected = new EventEmitter<object>();

  apiUrl: string = '';
  ngOnInit() {
    this.apiUrl = this.entityFieldService.listUrl;
  }


}
