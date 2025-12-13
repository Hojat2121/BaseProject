import { Component, EventEmitter, Input, Optional, Output, SimpleChanges } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzFormModule } from 'ng-zorro-antd/form';
import { UsersMainModel } from '../../models';
import { SfnButtonComponent } from '../../../../../shared/components/sfn-button/sfn-button.component';
import { UsersService } from '../../services/users.service';
import { NzModalRef } from 'ng-zorro-antd/modal';
import { ResponseHandlerService } from '../../../../../shared/public-service/sfnResponseHandlerService';
import { ResponseModel, ResponseType } from '../../../../../shared/public-models';
import { SfnTextBoxComponent } from '../../../../../shared/components/sfn-text-box/sfn-text-box.component';
import { AppConfigService } from '../../../../../shared/public-service/sfnAppConfigService';
import { UsersSelectComponent } from '../users-select/users-select.component';

@Component({
  selector: 'users-form',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    NzTabsModule,
    NzInputModule,
    NzFormModule,
    SfnTextBoxComponent,
    SfnButtonComponent,
    UsersSelectComponent
  ],
  templateUrl: './users-form.component.html',
  styleUrls: ['./users-form.component.css']
})
export class UsersFormComponent {
  @Input() mainModel: UsersMainModel = new UsersMainModel();
  @Output() mainModelChange = new EventEmitter<UsersMainModel>();

  @Input() parentList: any;

  position: any;
  nzType: any;
  theme: any;

  constructor(
    private config: AppConfigService,
    private usersService: UsersService,
    private responseHandler: ResponseHandlerService,
    @Optional() private modalRef?: NzModalRef<UsersFormComponent>
  ) {
    this.position = this.config.tabPosition;
    this.nzType = this.config.nzType;
    this.theme = this.config.currentTheme;
  }

  ngOnInit() {
    this.mainModel = this.mainModel ?? new UsersMainModel();
  }

  ngOnChanges(changes: SimpleChanges) {
    // اگر لازم بود تغییرات را مدیریت کن
  }

  async save() {
    let res: ResponseModel<any> | null;
    if (this.mainModel.recordID == null)
      res = await this.usersService.insertUsers(this.mainModel);
    else
      res = await this.usersService.updateUsers(this.mainModel);

    if (!res) return;

    this.responseHandler.handleResponse(res);
    this.modalRef?.close();
    this.parentList?.loadData();
  }



  async onDelete() {
    if (!this.mainModel.recordID) return;

    let res: any | null = await this.usersService.deleteUsers(this.mainModel.recordID);
    this.responseHandler.handleResponse(res);
    this.parentList.loadData();
  }
}
