import { Component, EventEmitter, Input, Optional, Output, SimpleChanges } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { FactorMainModel } from '../../models/factor-main-model';
import { FactorService } from '../../services/factor.service';
import { NzModalRef } from 'ng-zorro-antd/modal';
import { ResponseHandlerService } from '../../../../../shared/public-service/sfnResponseHandlerService';
import { ResponseModel } from '../../../../../shared/public-models';
import { AppConfigService } from '../../../../../shared/public-service/sfnAppConfigService';
import { SFN_FORM_ELEMENTS } from '../../../../../shared/components/sfn-form-elements';


  import { FactorItemListComponent } from '../../../../aOTTest/factorItem/ui/factorItem-list/factorItem-list.component';
  import { FactorItemMainModel } from '../../../../aOTTest/factorItem/models/factorItem-main-model';



@Component({
  selector: 'factor-form',
  standalone: true,
  imports: [
    FormsModule,
    NzTabsModule,
    SFN_FORM_ELEMENTS,

 FactorItemListComponent,


  ],
  templateUrl: './factor-form.component.html',
  styleUrls: ['./factor-form.component.css']
})
export class FactorFormComponent {

  @Input() mainModel: FactorMainModel = new FactorMainModel();
  @Output() mainModelChange = new EventEmitter<FactorMainModel>();

  @Input() parentList: any;

  position: any;
  nzType: any;
  theme: any;

  
factorItemfilterModel: FactorItemMainModel = new FactorItemMainModel();





  constructor(
    private config: AppConfigService,
    private factorService: FactorService,
    private responseHandler: ResponseHandlerService,
    @Optional() private modalRef?: NzModalRef<FactorFormComponent>
  ) {
    this.position = this.config.tabPosition;
    this.nzType = this.config.nzType;
    this.theme = this.config.currentTheme;
  }

  ngOnInit() {
    this.mainModel = this.mainModel ?? new FactorMainModel();
  }

  ngOnChanges(changes: SimpleChanges) {
    // اگر لازم بود تغییرات را مدیریت کن
  }

  async save() {
    let res: ResponseModel<any> | null;

    if (this.mainModel.recordID == null)
      res = await this.factorService.insertFactor(this.mainModel);
    else
      res = await this.factorService.updateFactor(this.mainModel);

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
        await this.factorService.deleteFactor(this.mainModel.recordID);

      if (res?.resultTypeCode == 0) {
        this.modalRef?.close();
      }

      this.responseHandler.handleResponse(res);
      this.parentList?.loadData();
    }

  }
    
      onUsersChange(value: any): void {


       }
}
