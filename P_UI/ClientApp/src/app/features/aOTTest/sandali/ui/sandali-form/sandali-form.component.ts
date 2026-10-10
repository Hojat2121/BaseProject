import { Component, EventEmitter, Input, Optional, Output, SimpleChanges } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { SandaliMainModel } from '../../models/sandali-main-model';
import { SandaliService } from '../../services/sandali.service';
import { NzModalRef } from 'ng-zorro-antd/modal';
import { ResponseHandlerService } from '../../../../../shared/public-service/sfnResponseHandlerService';
import { ResponseModel } from '../../../../../shared/public-models';
import { AppConfigService } from '../../../../../shared/public-service/sfnAppConfigService';
import { SFN_FORM_ELEMENTS } from '../../../../../shared/components/sfn-form-elements';

   import { MizSelectComponent } from '../../../../aOTTest/miz/ui/miz-select/miz-select.component';

   import { UsersSelectComponent } from '../../../../security/users/ui/users-select/users-select.component';

  import { MizListComponent } from '../../../../aOTTest/miz/ui/miz-list/miz-list.component';
  import { MizMainModel } from '../../../../aOTTest/miz/models/miz-main-model';



@Component({
  selector: 'sandali-form',
  standalone: true,
  imports: [
    FormsModule,
    NzTabsModule,
    SFN_FORM_ELEMENTS,

     MizSelectComponent,  UsersSelectComponent, 
 MizListComponent,


  ],
  templateUrl: './sandali-form.component.html',
  styleUrls: ['./sandali-form.component.css']
})
export class SandaliFormComponent {

  @Input() mainModel: SandaliMainModel = new SandaliMainModel();
  @Output() mainModelChange = new EventEmitter<SandaliMainModel>();

  @Input() parentList: any;

  position: any;
  nzType: any;
  theme: any;

  
mizfilterModel: MizMainModel = new MizMainModel();





  constructor(
    private config: AppConfigService,
    private sandaliService: SandaliService,
    private responseHandler: ResponseHandlerService,
    @Optional() private modalRef?: NzModalRef<SandaliFormComponent>
  ) {
    this.position = this.config.tabPosition;
    this.nzType = this.config.nzType;
    this.theme = this.config.currentTheme;
  }

  ngOnInit() {
    this.mainModel = this.mainModel ?? new SandaliMainModel();
  }

  ngOnChanges(changes: SimpleChanges) {
    // اگر لازم بود تغییرات را مدیریت کن
  }

  async save() {
    let res: ResponseModel<any> | null;

    if (this.mainModel.recordID == null)
      res = await this.sandaliService.insertSandali(this.mainModel);
    else
      res = await this.sandaliService.updateSandali(this.mainModel);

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
        await this.sandaliService.deleteSandali(this.mainModel.recordID);

      if (res?.resultTypeCode == 0) {
        this.modalRef?.close();
      }

      this.responseHandler.handleResponse(res);
      this.parentList?.loadData();
    }

  }
    
      onMizChange(value: any): void {


       }
      onUsersChange(value: any): void {


       }
}
