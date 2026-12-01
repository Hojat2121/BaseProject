import { Component, EventEmitter, Input, Optional, Output, SimpleChanges } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { AnbarKalaMainModel } from '../../models/anbarKala-main-model';
import { AnbarKalaService } from '../../services/anbarKala.service';
import { NzModalRef } from 'ng-zorro-antd/modal';
import { ResponseHandlerService } from '../../../../../shared/public-service/sfnResponseHandlerService';
import { ResponseModel } from '../../../../../shared/public-models';
import { AppConfigService } from '../../../../../shared/public-service/sfnAppConfigService';
import { SFN_FORM_ELEMENTS } from '../../../../../shared/components/sfn-form-elements';



@Component({
  selector: 'anbarKala-form',
  standalone: true,
  imports: [
    FormsModule,
    NzTabsModule,
    SFN_FORM_ELEMENTS,

   

  ],
  templateUrl: './anbarKala-form.component.html',
  styleUrls: ['./anbarKala-form.component.css']
})
export class AnbarKalaFormComponent {

  @Input() mainModel: AnbarKalaMainModel = new AnbarKalaMainModel();
  @Output() mainModelChange = new EventEmitter<AnbarKalaMainModel>();

  @Input() parentList: any;

  position: any;
  nzType: any;
  theme: any;






  constructor(
    private config: AppConfigService,
    private anbarKalaService: AnbarKalaService,
    private responseHandler: ResponseHandlerService,
    @Optional() private modalRef?: NzModalRef<AnbarKalaFormComponent>
  ) {
    this.position = this.config.tabPosition;
    this.nzType = this.config.nzType;
    this.theme = this.config.currentTheme;
  }

  ngOnInit() {
    this.mainModel = this.mainModel ?? new AnbarKalaMainModel();
  }

  ngOnChanges(changes: SimpleChanges) {
    // اگر لازم بود تغییرات را مدیریت کن
  }

  async save() {
    let res: ResponseModel<any> | null;

    if (this.mainModel.recordID == null)
      res = await this.anbarKalaService.insertAnbarKala(this.mainModel);
    else
      res = await this.anbarKalaService.updateAnbarKala(this.mainModel);

    this.mainModel.recordID = res?.newRowRecordID ?? null;

    if (!(res?.resultTypeCode != 0 || (false && this.mainModel.recordID == null))) {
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
        await this.anbarKalaService.deleteAnbarKala(this.mainModel.recordID);

      if (res?.resultTypeCode == 0) {
        this.modalRef?.close();
      }

      this.responseHandler.handleResponse(res);
      this.parentList?.loadData();
    }

  }
    
}
