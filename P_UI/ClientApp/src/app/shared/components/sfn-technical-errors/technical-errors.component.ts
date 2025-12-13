import { Component, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NzCollapseModule } from 'ng-zorro-antd/collapse';
import { NZ_MODAL_DATA, NzModalRef } from 'ng-zorro-antd/modal';

@Component({
  selector: 'app-technical-errors',
  standalone: true,
  imports: [CommonModule, NzCollapseModule],
  template: `
    <div style="direction: rtl; text-align: right;">
      <div *ngIf="data.messages?.length">
        <div *ngFor="let msg of data.messages">- {{ msg }}</div>
      </div>

      <nz-collapse *ngIf="data.technicalMessages?.length" [nzBordered]="false" style="margin-top:10px;">
        <nz-collapse-panel nzHeader="نمایش خطاهای فنی" [nzActive]="false" [nzShowArrow]="true">
          <div style="max-height:200px; overflow-y:auto;">
            <div *ngFor="let t of data.technicalMessages">- {{ t }}</div>
          </div>
        </nz-collapse-panel>
      </nz-collapse>
    </div>
  `
})
export class TechnicalErrorsComponent {
  constructor(
    @Inject(NZ_MODAL_DATA) public data: { messages: string[]; technicalMessages: string[] },
    public modalRef: NzModalRef
  ) { }
}
