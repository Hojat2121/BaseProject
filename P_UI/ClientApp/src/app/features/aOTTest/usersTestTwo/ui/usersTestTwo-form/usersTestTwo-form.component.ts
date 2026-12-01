import { Component, EventEmitter, Input, Optional, Output, SimpleChanges } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { UsersTestTwoMainModel } from '../../models/usersTestTwo-main-model';
import { UsersTestTwoService } from '../../services/usersTestTwo.service';
import { NzModalRef } from 'ng-zorro-antd/modal';
import { ResponseHandlerService } from '../../../../../shared/public-service/sfnResponseHandlerService';
import { ResponseModel } from '../../../../../shared/public-models';
import { AppConfigService } from '../../../../../shared/public-service/sfnAppConfigService';
import { SFN_FORM_ELEMENTS } from '../../../../../shared/components/sfn-form-elements';



@Component({
  selector: 'usersTestTwo-form',
  standalone: true,
  imports: [
    FormsModule,
    NzTabsModule,
    SFN_FORM_ELEMENTS,

   

  ],
  templateUrl: './usersTestTwo-form.component.html',
  styleUrls: ['./usersTestTwo-form.component.css']
})
export class UsersTestTwoFormComponent {

  @Input() mainModel: UsersTestTwoMainModel = new UsersTestTwoMainModel();
  @Output() mainModelChange = new EventEmitter<UsersTestTwoMainModel>();

  @Input() parentList: any;

  position: any;
  nzType: any;
  theme: any;






  constructor(
    private config: AppConfigService,
    private usersTestTwoService: UsersTestTwoService,
    private responseHandler: ResponseHandlerService,
    @Optional() private modalRef?: NzModalRef<UsersTestTwoFormComponent>
  ) {
    this.position = this.config.tabPosition;
    this.nzType = this.config.nzType;
    this.theme = this.config.currentTheme;
  }

  ngOnInit() {
    this.mainModel = this.mainModel ?? new UsersTestTwoMainModel();
  }

  ngOnChanges(changes: SimpleChanges) {
    // اگر لازم بود تغییرات را مدیریت کن
  }

  async save() {
    let res: ResponseModel<any> | null;

    if (this.mainModel.recordID == null)
      res = await this.usersTestTwoService.insertUsersTestTwo(this.mainModel);
    else
      res = await this.usersTestTwoService.updateUsersTestTwo(this.mainModel);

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
        await this.usersTestTwoService.deleteUsersTestTwo(this.mainModel.recordID);

      if (res?.resultTypeCode == 0) {
        this.modalRef?.close();
      }

      this.responseHandler.handleResponse(res);
      this.parentList?.loadData();
    }

  }
    
}
