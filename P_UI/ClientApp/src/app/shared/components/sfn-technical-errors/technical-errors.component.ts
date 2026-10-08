import { Component, Inject } from '@angular/core';

import { NzCollapseModule } from 'ng-zorro-antd/collapse';
import { NZ_MODAL_DATA, NzModalRef } from 'ng-zorro-antd/modal';

@Component({
  selector: 'app-technical-errors',
  standalone: true,
  imports: [NzCollapseModule],
  template: `
    <div style="direction: rtl; text-align: right;">
      @if (data.messages?.length) {
        <div>
          @for (msg of data.messages; track msg) {
            <div>- {{ msg }}</div>
          }
        </div>
      }
    
      @if (data.technicalMessages?.length) {
        <nz-collapse [nzBordered]="false" style="margin-top:10px;">
          <nz-collapse-panel nzHeader="نمایش خطاهای فنی" [nzActive]="false" [nzShowArrow]="true">
            <div style="max-height:200px; overflow-y:auto;">
              @for (t of data.technicalMessages; track t) {
                <div>- {{ t }}</div>
              }
            </div>
          </nz-collapse-panel>
        </nz-collapse>
      }
    </div>
    `
})
export class TechnicalErrorsComponent {
  constructor(
    @Inject(NZ_MODAL_DATA) public data: { messages: string[]; technicalMessages: string[] },
    public modalRef: NzModalRef
  ) { }
}
