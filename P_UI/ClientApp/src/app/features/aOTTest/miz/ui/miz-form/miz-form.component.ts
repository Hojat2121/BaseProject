import { Component, EventEmitter, Input, Optional, Output, SimpleChanges } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { MizMainModel } from '../../models/miz-main-model';
import { MizService } from '../../services/miz.service';
import { NzModalRef } from 'ng-zorro-antd/modal';
import { ResponseHandlerService } from '../../../../../shared/public-service/sfnResponseHandlerService';
import { ResponseModel } from '../../../../../shared/public-models';
import { AppConfigService } from '../../../../../shared/public-service/sfnAppConfigService';
import { SFN_FORM_ELEMENTS } from '../../../../../shared/components/sfn-form-elements';

   import { SandaliSelectComponent } from '../../../../aOTTest/sandali/ui/sandali-select/sandali-select.component';

   import { UsersSelectComponent } from '../../../../security/users/ui/users-select/users-select.component';



@Component({
  selector: 'miz-form',
  standalone: true,
  imports: [
    FormsModule,
    NzTabsModule,
    SFN_FORM_ELEMENTS,

     SandaliSelectComponent,  UsersSelectComponent,

  ],
  templateUrl: './miz-form.component.html',
  styleUrls: ['./miz-form.component.css']
})
export class MizFormComponent {

  @Input() mainModel: MizMainModel = new MizMainModel();
  @Output() mainModelChange = new EventEmitter<MizMainModel>();

  @Input() parentList: any;

  position: any;
  nzType: any;
  theme: any;






  constructor(
    private config: AppConfigService,
    private mizService: MizService,
    private responseHandler: ResponseHandlerService,
    @Optional() private modalRef?: NzModalRef<MizFormComponent>
  ) {
    this.position = this.config.tabPosition;
    this.nzType = this.config.nzType;
    this.theme = this.config.currentTheme;
  }

  ngOnInit() {
    this.mainModel = this.mainModel ?? new MizMainModel();
  }

  ngOnChanges(changes: SimpleChanges) {
    // اگر لازم بود تغییرات را مدیریت کن
  }

  async save() {
    let res: ResponseModel<any> | null;

    if (this.mainModel.recordID == null)
      res = await this.mizService.insertMiz(this.mainModel);
    else
      res = await this.mizService.updateMiz(this.mainModel);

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
        await this.mizService.deleteMiz(this.mainModel.recordID);

      if (res?.resultTypeCode == 0) {
        this.modalRef?.close();
      }

      this.responseHandler.handleResponse(res);
      this.parentList?.loadData();
    }

  }
    
      onSandaliChange(value: any): void {


       }
      onUsersChange(value: any): void {


       }
}
