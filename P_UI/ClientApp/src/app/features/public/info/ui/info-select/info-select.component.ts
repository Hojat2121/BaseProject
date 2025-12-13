import { Component, EventEmitter, Input, Output } from '@angular/core';
import { InfoService } from '../../services';
import { SfnSelectBoxComponent } from '../../../../../shared/components/sfn-select-box/sfn-select-box.component';

@Component({
  selector: 'info-select',
  imports: [SfnSelectBoxComponent,],
  templateUrl: './info-select.component.html',
  styleUrl: './info-select.component.css',
  standalone: true
})
export class InfoSelectComponent {
  constructor(private infoService: InfoService) {
  }
  @Input() displayExpr: string  = 'infoName';
  @Input() valueExpr: string = 'recordID';

  @Input() ngModelValue: any = null;
  @Output() ngModelValueChange = new EventEmitter();

  @Output() onselected = new EventEmitter<object>();

  apiUrl: string = '';
  ngOnInit() {
    this.apiUrl = this.infoService.listUrl;
  }


}
