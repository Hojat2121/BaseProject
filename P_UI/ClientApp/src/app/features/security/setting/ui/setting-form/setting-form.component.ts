import { Component, EventEmitter, Input, Optional, Output, SimpleChanges } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { SettingMainModel } from '../../models/setting-main-model';
import { SettingService } from '../../services/setting.service';
import { NzModalRef } from 'ng-zorro-antd/modal';
import { ResponseHandlerService } from '../../../../../shared/public-service/sfnResponseHandlerService';
import { ResponseModel } from '../../../../../shared/public-models';
import { AppConfigService } from '../../../../../shared/public-service/sfnAppConfigService';
import { SFN_FORM_ELEMENTS } from '../../../../../shared/components/sfn-form-elements';



@Component({
  selector: 'setting-form',
  standalone: true,
  imports: [
    FormsModule,
    NzTabsModule,
    SFN_FORM_ELEMENTS,

   

  ],
  templateUrl: './setting-form.component.html',
  styleUrls: ['./setting-form.component.css']
})
export class SettingFormComponent {

  @Input() mainModel: SettingMainModel = new SettingMainModel();
  @Output() mainModelChange = new EventEmitter<SettingMainModel>();

  @Input() parentList: any;

  position: any;
  nzType: any;
  theme: any;






  constructor(
    private config: AppConfigService,
    private settingService: SettingService,
    private responseHandler: ResponseHandlerService,
    @Optional() private modalRef?: NzModalRef<SettingFormComponent>
  ) {
    this.position = this.config.tabPosition;
    this.nzType = this.config.nzType;
    this.theme = this.config.currentTheme;
  }

  ngOnInit() {
    this.mainModel = this.mainModel ?? new SettingMainModel();
  }

  ngOnChanges(changes: SimpleChanges) {
    // اگر لازم بود تغییرات را مدیریت کن
  }

  async save() {
    let res: ResponseModel<any> | null;

    if (this.mainModel.recordID == null)
      res = await this.settingService.insertSetting(this.mainModel);
    else
      res = await this.settingService.updateSetting(this.mainModel);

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
        await this.settingService.deleteSetting(this.mainModel.recordID);

      if (res?.resultTypeCode == 0) {
        this.modalRef?.close();
      }

      this.responseHandler.handleResponse(res);
      this.parentList?.loadData();
    }

  }
    
}
