import { Component, EventEmitter, Input, Optional, Output, SimpleChanges } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { InfoMainModel } from '../../models/info-main-model';
import { InfoService } from '../../services/info.service';
import { NzModalRef } from 'ng-zorro-antd/modal';
import { ResponseHandlerService } from '../../../../../shared/public-service/sfnResponseHandlerService';
import { ResponseModel } from '../../../../../shared/public-models';
import { AppConfigService } from '../../../../../shared/public-service/sfnAppConfigService';
import { SFN_FORM_ELEMENTS } from '../../../../../shared/components/sfn-form-elements';

@Component({
  selector: 'info-form',
  standalone: true,
  imports: [
    FormsModule,
    NzTabsModule,
    SFN_FORM_ELEMENTS,
],
  templateUrl: './info-form.component.html',
  styleUrls: ['./info-form.component.css']
})
export class InfoFormComponent {
  @Input() mainModel: InfoMainModel = new InfoMainModel();
  @Output() mainModelChange = new EventEmitter<InfoMainModel>();

  @Input() parentList: any;

  position: any;
  nzType: any;
  theme: any;

  constructor(
    private config: AppConfigService,
    private infoService: InfoService,
    private responseHandler: ResponseHandlerService,
    @Optional() private modalRef?: NzModalRef<InfoFormComponent>
  ) {
    this.position = this.config.tabPosition;
    this.nzType = this.config.nzType;
    this.theme = this.config.currentTheme;
  }

  ngOnInit() {
    this.mainModel = this.mainModel ?? new InfoMainModel();
  }

  ngOnChanges(changes: SimpleChanges) {
    // اگر لازم بود تغییرات را مدیریت کن
  }

  async save() {
    let res: ResponseModel<any> | null;
    if (this.mainModel.recordID == null)
      res = await this.infoService.insertInfo(this.mainModel);
    else
      res = await this.infoService.updateInfo(this.mainModel);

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
      let res: ResponseModel | null = await this.infoService.deleteInfo(this.mainModel.recordID);
      if (res?.resultTypeCode == 0) {
        this.modalRef?.close();
      }
      this.responseHandler.handleResponse(res);
      this.parentList.loadData();
    }

  }
}
