import { Component, EventEmitter, Input, Optional, Output, SimpleChanges } from '@angular/core';

import { FormsModule } from '@angular/forms';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzFormModule } from 'ng-zorro-antd/form';
import { SFN_FORM_ELEMENTS } from '../../../../../shared/components/sfn-form-elements';
import { EntityFieldMainModel } from '../../models/entityField-main-model';
import { EntityFieldService } from '../../services/entityField.service';
import { NzModalRef } from 'ng-zorro-antd/modal';
import { ResponseHandlerService } from '../../../../../shared/public-service/sfnResponseHandlerService';
import { ResponseModel, ResponseType } from '../../../../../shared/public-models';
import { EntitySelectComponent } from '../../../entity/ui/entity-select/entity-select.component';
import { InfoSelectComponent } from '../../../../public/info/ui/info-select/info-select.component';
import { AppConfigService } from '../../../../../shared/public-service/sfnAppConfigService';
import { EntityMainModel } from '../../../entity/models/entity-main-model';

@Component({
  selector: 'entityField-form',
  standalone: true,
  imports: [
    FormsModule,
    NzTabsModule,
    NzInputModule,
    NzFormModule,
    SFN_FORM_ELEMENTS,
    EntitySelectComponent,
    InfoSelectComponent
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

    if (res?.resultTypeCode == 0) {
      this.modalRef?.close();
    }

    this.responseHandler.handleResponse(res);
    this.parentList?.loadData();
  }



  async onDelete() {
    if (!this.mainModel.recordID) return;

    let res: any | null = await this.entityFieldService.deleteEntityField(this.mainModel.recordID);
    this.responseHandler.handleResponse(res);
    this.parentList.loadData();
  }


  onEntityChange(value: any): void {
    const entityMainModel = value as EntityMainModel;

    if (value) {
      this.mainModel.entityFieldName = entityMainModel.entityName;
      this.mainModel.entityFieldEnName = entityMainModel.entityEnName;
    }
    else {
      this.mainModel.entityFieldName = '';
      this.mainModel.entityFieldEnName = '';
    }
    debugger;
  }
}
