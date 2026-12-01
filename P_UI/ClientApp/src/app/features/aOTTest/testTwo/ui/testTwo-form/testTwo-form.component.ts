import { Component, EventEmitter, Input, Optional, Output, SimpleChanges } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { TestTwoMainModel } from '../../models/testTwo-main-model';
import { TestTwoService } from '../../services/testTwo.service';
import { NzModalRef } from 'ng-zorro-antd/modal';
import { ResponseHandlerService } from '../../../../../shared/public-service/sfnResponseHandlerService';
import { ResponseModel } from '../../../../../shared/public-models';
import { AppConfigService } from '../../../../../shared/public-service/sfnAppConfigService';
import { SFN_FORM_ELEMENTS } from '../../../../../shared/components/sfn-form-elements';

import { ModuleFolderSelectComponent } from '../../../../aot/moduleFolder/ui/moduleFolder-select/moduleFolder-select.component';
import { ModuleFolderMainModel } from '../../../../aot/moduleFolder/models/moduleFolder-main-model';



@Component({
  selector: 'testTwo-form',
  standalone: true,
  imports: [
    FormsModule,
    NzTabsModule,
    SFN_FORM_ELEMENTS,

     ModuleFolderSelectComponent,

  ],
  templateUrl: './testTwo-form.component.html',
  styleUrls: ['./testTwo-form.component.css']
})
export class TestTwoFormComponent {

  @Input() mainModel: TestTwoMainModel = new TestTwoMainModel();
  @Output() mainModelChange = new EventEmitter<TestTwoMainModel>();

  @Input() parentList: any;

  position: any;
  nzType: any;
  theme: any;






  constructor(
    private config: AppConfigService,
    private testTwoService: TestTwoService,
    private responseHandler: ResponseHandlerService,
    @Optional() private modalRef?: NzModalRef<TestTwoFormComponent>
  ) {
    this.position = this.config.tabPosition;
    this.nzType = this.config.nzType;
    this.theme = this.config.currentTheme;
  }

  ngOnInit() {
    this.mainModel = this.mainModel ?? new TestTwoMainModel();
  }

  ngOnChanges(changes: SimpleChanges) {
    // اگر لازم بود تغییرات را مدیریت کن
  }

  async save() {
    let res: ResponseModel<any> | null;

    if (this.mainModel.recordID == null)
      res = await this.testTwoService.insertTestTwo(this.mainModel);
    else
      res = await this.testTwoService.updateTestTwo(this.mainModel);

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
        await this.testTwoService.deleteTestTwo(this.mainModel.recordID);

      if (res?.resultTypeCode == 0) {
        this.modalRef?.close();
      }

      this.responseHandler.handleResponse(res);
      this.parentList?.loadData();
    }

  }
    
onModuleFolderChange(value: any): void {
     const moduleFolderModel = value as ModuleFolderMainModel;

}
}
