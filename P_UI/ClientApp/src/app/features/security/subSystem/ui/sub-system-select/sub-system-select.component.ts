import { Component, EventEmitter, Input, Output } from '@angular/core';
import { SfnSelectBoxComponent } from 'src/app/shared/components/sfn-select-box/sfn-select-box.component';
import { SubSystemService } from '../../services';

@Component({
  selector: 'app-sub-system-select',
  imports: [SfnSelectBoxComponent],
  templateUrl: './sub-system-select.component.html',
  styleUrl: './sub-system-select.component.css',
  standalone: true
})
export class SubSystemSelectComponent {
  constructor(private subSystemService: SubSystemService) {
  }
  @Input() displayExpr: string  = 'subSystemName';
  @Input() valueExpr: string  = 'recordID';
  @Output() onselected = new EventEmitter<object>();

  apiUrl: string = '';
  ngOnInit() {
    this.apiUrl = this.subSystemService.listUrl;
  }


}
