import { Component, EventEmitter, Input, Optional, Output, SimpleChanges } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzFormModule } from 'ng-zorro-antd/form';
import { EntityFieldMainModel } from '../../models';
import { SfnButtonComponent } from '../../../../../shared/components/sfn-button/sfn-button.component';
import { EntityFieldService } from '../../services/entityField.service';
import { NzModalRef } from 'ng-zorro-antd/modal';
import { ResponseHandlerService } from '../../../../../shared/public-service/sfnResponseHandlerService';
import { ResponseModel, ResponseType } from '../../../../../shared/public-models';
import { EntitySelectComponent } from '../../../entity/ui/entity-select/entity-select.component';
import { EntityFieldSelectComponent } from '../entityField-select/entityField-select.component';
import { InfoSelectComponent } from '../../../../public/info/ui/info-select/info-select.component';
import { SfnTextBoxComponent } from '../../../../../shared/components/sfn-text-box/sfn-text-box.component';
import { AppConfigService } from '../../../../../shared/public-service/sfnAppConfigService';

@Component({
  selector: 'entityField-form',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    NzTabsModule,
    NzInputModule,
    NzFormModule,
    SfnTextBoxComponent,
    SfnButtonComponent,


    EntitySelectComponent,
    EntityFieldSelectComponent,
    InfoSelectComponent,
  ],
  templateUrl: './entityField-form.component.html',
  styleUrls: ['./entityField-form.component.css']
})
export class EntityFieldFormComponent {
  @Input() mainModel: EntityFieldMainModel = new EntityFieldMainModel();
  @Output() mainModelChange = new EventEmitter<EntityFieldMainModel>();

  @Input() parentList: any;

  position: any;
  nzType: any;
  theme: any;

  constructor(
    private config: AppConfigService,
    private entityFieldService: EntityFieldService,
    private responseHandler: ResponseHandlerService,
    @Optional() private modalRef?: NzModalRef<EntityFieldFormComponent>
  ) {
    this.position = this.config.tabPosition;
    this.nzType = this.config.nzType;
    this.theme = this.config.currentTheme;
  }

  ngOnInit() {
    this.mainModel = this.mainModel ?? new EntityFieldMainModel();
  }

  ngOnChanges(changes: SimpleChanges) {
    // اگر لازم بود تغییرات را مدیریت کن
  }

  async save() {
    let res: ResponseModel<any> | null;
    if (this.mainModel.recordID == null)
      res = await this.entityFieldService.insertEntityField(this.mainModel);
    else
      res = await this.entityFieldService.updateEntityField(this.mainModel);

    if (!res) return;

    this.responseHandler.handleResponse(res);
    this.modalRef?.close();
    this.parentList?.loadData();
  }



  async onDelete() {
    if (!this.mainModel.recordID) return;

    let res: any | null = await this.entityFieldService.deleteEntityField(this.mainModel.recordID);
    this.responseHandler.handleResponse(res);
    this.parentList.loadData();
  }
}
