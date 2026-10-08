import {
  ChangeDetectionStrategy,
  Component,
  ContentChildren,
  Input,
  QueryList
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { NzTabsModule } from 'ng-zorro-antd/tabs';

import { SfnTabComponent } from '../sfn-tab/sfn-tab.component';

@Component({
  selector: 'sfn-tabs',
  standalone: true,
  imports: [
    CommonModule,
    NzTabsModule
  ],
  templateUrl: './sfn-tabs.component.html',
  styleUrls: ['./sfn-tabs.component.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class SfnTabsComponent {

  @Input() position:
    | 'top'
    | 'right'
    | 'bottom'
    | 'left' = 'top';

  @Input() type:
    | 'line'
    | 'card' = 'line';

  @Input() selectedIndex = 0;

  @ContentChildren(SfnTabComponent)
  tabList!: QueryList<SfnTabComponent>;

}
