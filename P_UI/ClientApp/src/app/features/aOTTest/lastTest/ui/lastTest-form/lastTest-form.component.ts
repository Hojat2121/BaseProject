import { Component, EventEmitter, Input, Optional, Output, SimpleChanges } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { LastTestMainModel } from '../../models/lastTest-main-model';
import { LastTestService } from '../../services/lastTest.service';
import { NzModalRef } from 'ng-zorro-antd/modal';
import { ResponseHandlerService } from '../../../../../shared/public-service/sfnResponseHandlerService';
import { ResponseModel } from '../../../../../shared/public-models';
import { AppConfigService } from '../../../../../shared/public-service/sfnAppConfigService';
import { SFN_FORM_ELEMENTS } from '../../../../../shared/components/sfn-form-elements';

import { FilesSelectComponent } from '../../../../security/files/ui/files-select/files-select.component';



@Component({
  selector: 'lastTest-form',
  standalone: true,
  imports: [
    FormsModule,
    NzTabsModule,
    SFN_FORM_ELEMENTS,

     FilesSelectComponent,

  ],
  templateUrl: './lastTest-form.component.html',
  styleUrls: ['./lastTest-form.component.css']
})
export class LastTestFormComponent {

  @Input() mainModel: LastTestMainModel = new LastTestMainModel();
  @Output() mainModelChange = new EventEmitter<LastTestMainModel>();

  @Input() parentList: any;

  position: any;
  nzType: any;
  theme: any;






  constructor(
    private config: AppConfigService,
    private lastTestService: LastTestService,
    private responseHandler: ResponseHandlerService,
    @Optional() private modalRef?: NzModalRef<LastTestFormComponent>
  ) {
    this.position = this.config.tabPosition;
    this.nzType = this.config.nzType;
    this.theme = this.config.currentTheme;
  }

  ngOnInit() {
    this.mainModel = this.mainModel ?? new LastTestMainModel();
  }

  ngOnChanges(changes: SimpleChanges) {
    // اگر لازم بود تغییرات را مدیریت کن
  }

  async save() {
    let res: ResponseModel<any> | null;

    if (this.mainModel.recordID == null)
      res = await this.lastTestService.insertLastTest(this.mainModel);
    else
      res = await this.lastTestService.updateLastTest(this.mainModel);

    if (res?.resultTypeCode == 0) {
      this.modalRef?.close();
    }

    this.responseHandler.handleResponse(res);
    this.parentList?.loadData();
  }

  async onDelete() {
    if (!this.mainModel.recordID) return;

    let delRes = await this.responseHandler.showDeleteYesNoModal();

    if (delRes) {

      let res: ResponseModel | null =
        await this.lastTestService.deleteLastTest(this.mainModel.recordID);

      if (res?.resultTypeCode == 0) {
        this.modalRef?.close();
      }

      this.responseHandler.handleResponse(res);
      this.parentList?.loadData();
    }

  }
    
onFilesChange(value: any): void {

}
}
