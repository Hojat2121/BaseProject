import { Component, EventEmitter, Input, Optional, Output, SimpleChanges } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { AnbarMainModel } from '../../models/anbar-main-model';
import { AnbarService } from '../../services/anbar.service';
import { NzModalRef } from 'ng-zorro-antd/modal';
import { ResponseHandlerService } from '../../../../../shared/public-service/sfnResponseHandlerService';
import { ResponseModel } from '../../../../../shared/public-models';
import { AppConfigService } from '../../../../../shared/public-service/sfnAppConfigService';
import { SFN_FORM_ELEMENTS } from '../../../../../shared/components/sfn-form-elements';

  import { KalaListComponent } from '../../../../aOTTest/kala/ui/kala-list/kala-list.component';
  import { KalaMainModel } from '../../../../aOTTest/kala/models/kala-main-model';



@Component({
  selector: 'anbar-form',
  standalone: true,
  imports: [
    FormsModule,
    NzTabsModule,
    SFN_FORM_ELEMENTS,

    
 KalaListComponent,


  ],
  templateUrl: './anbar-form.component.html',
  styleUrls: ['./anbar-form.component.css']
})
export class AnbarFormComponent {

  @Input() mainModel: AnbarMainModel = new AnbarMainModel();
  @Output() mainModelChange = new EventEmitter<AnbarMainModel>();

  @Input() parentList: any;

  position: any;
  nzType: any;
  theme: any;

  
kalafilterModel: KalaMainModel = new KalaMainModel();





  constructor(
    private config: AppConfigService,
    private anbarService: AnbarService,
    private responseHandler: ResponseHandlerService,
    @Optional() private modalRef?: NzModalRef<AnbarFormComponent>
  ) {
    this.position = this.config.tabPosition;
    this.nzType = this.config.nzType;
    this.theme = this.config.currentTheme;
  }

  ngOnInit() {
    this.mainModel = this.mainModel ?? new AnbarMainModel();
  }

  ngOnChanges(changes: SimpleChanges) {
    // اگر لازم بود تغییرات را مدیریت کن
  }

  async save() {
    let res: ResponseModel<any> | null;

    if (this.mainModel.recordID == null)
      res = await this.anbarService.insertAnbar(this.mainModel);
    else
      res = await this.anbarService.updateAnbar(this.mainModel);

    this.mainModel.recordID = res?.newRowRecordID ?? null;

    if (!(res?.resultTypeCode != 0 || (true && this.mainModel.recordID == null))) {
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
        await this.anbarService.deleteAnbar(this.mainModel.recordID);

      if (res?.resultTypeCode == 0) {
        this.modalRef?.close();
      }

      this.responseHandler.handleResponse(res);
      this.parentList?.loadData();
    }

  }
    
}
