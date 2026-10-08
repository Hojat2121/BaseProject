import {
  ChangeDetectionStrategy,
  Component,
  Input,
  TemplateRef,
  ViewChild
} from '@angular/core';

@Component({
  selector: 'sfn-tab',
  standalone: true,
  template: `
    <ng-template #contentTemplate>
      <ng-content></ng-content>
    </ng-template>
  `,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class SfnTabComponent {

  @Input() title = '';

  @ViewChild('contentTemplate', {
    static: true
  })
  contentTemplate!: TemplateRef<unknown>;

}
