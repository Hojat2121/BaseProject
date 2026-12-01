import { Component, EventEmitter, Input, Output } from '@angular/core';
import { SubSystemService } from '../../services';
import { SfnSelectBoxComponent } from '../../../../../shared/components/sfn-select-box/sfn-select-box.component';

@Component({
  selector: 'sub-system-select',
  imports: [SfnSelectBoxComponent,],
  templateUrl: './sub-system-select.component.html',
  styleUrl: './sub-system-select.component.css',
  standalone: true
})
export class SubSystemSelectComponent {
  constructor(private subSystemService: SubSystemService) {
  }
  @Input() displayExpr: string  = 'subSystemName';
  @Input() valueExpr: string = 'recordID';

  @Input() ngModelValue: any = null;
  @Output() ngModelValueChange = new EventEmitter();

  @Output() onSelected = new EventEmitter<object>();

  apiUrl: string = '';
  ngOnInit() {
    this.apiUrl = this.subSystemService.listUrl;
  }


}
