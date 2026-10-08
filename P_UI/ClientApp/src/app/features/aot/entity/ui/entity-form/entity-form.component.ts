import { Component, EventEmitter, Input, Optional, Output, SimpleChanges } from '@angular/core';

import { FormsModule } from '@angular/forms';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzFormModule } from 'ng-zorro-antd/form';
import { EntityMainModel } from '../../models/entity-main-model';
import { SfnButtonComponent } from '../../../../../shared/components/sfn-button/sfn-button.component';
import { EntityService } from '../../services/entity.service';
import { NzModalRef } from 'ng-zorro-antd/modal';
import { ResponseHandlerService } from '../../../../../shared/public-service/sfnResponseHandlerService';
import { ResponseModel, ResponseType } from '../../../../../shared/public-models';
import { MenuSelectComponent } from '../../../../security/menu/ui/menu-select/menu-select.component';
import { EntitySelectComponent } from '../entity-select/entity-select.component';
import { SfnSwitchComponent } from '../../../../../shared/components/sfn-switch/sfn-switch.component';
import { fadeSlideAnimation } from '../../../../../shared/public-animations/fade-slide.animation';
import { SfnTextBoxComponent } from '../../../../../shared/components/sfn-text-box/sfn-text-box.component';
import { AppConfigService } from '../../../../../shared/public-service/sfnAppConfigService';
import { EntityFieldListComponent } from '../../../entityField/ui/entityField-list/entityField-list.component';
import { EntityFieldMainModel } from '../../../entityField/models/entityField-main-model';
import { EntityFormDesignerComponent, FormDesignerTab } from '../entity-formDesigner/entity-formDesigner.component';
import { EntityFieldService } from '../../../entityField/services/entityField.service';

@Component({
  selector: 'entity-form',
  standalone: true,
  imports: [
    FormsModule,
    NzTabsModule,
    NzInputModule,
    NzFormModule,
    SfnTextBoxComponent,
    SfnButtonComponent,
    SfnSwitchComponent,

    MenuSelectComponent,
    EntitySelectComponent,
    EntityFieldListComponent,
    EntityFormDesignerComponent,
  ],
  templateUrl: './entity-form.component.html',
  styleUrls: ['./entity-form.component.css'],
  animations: [fadeSlideAnimation] // فقط این خط
})
export class EntityFormComponent {
  @Input() mainModel: EntityMainModel = new EntityMainModel();
  @Output() mainModelChange = new EventEmitter<EntityMainModel>();

  @Input() parentList: any;

  position: any;
  nzType: any;
  theme: any;
  entityFieldfilterModel: EntityFieldMainModel = new EntityFieldMainModel();


  constructor(
    private config: AppConfigService,
    private entityService: EntityService,
    private entityFieldService: EntityFieldService,
    private responseHandler: ResponseHandlerService,
    @Optional() private modalRef?: NzModalRef<EntityFormComponent>
  ) {
    this.position = this.config.tabPosition;
    this.nzType = this.config.nzType;
    this.theme = this.config.currentTheme;
  }

  ngOnInit() {
    this.mainModel = this.mainModel ?? new EntityMainModel();
    let EntityFieldMainModelobj: EntityFieldMainModel = new EntityFieldMainModel();
    EntityFieldMainModelobj.entityRecordID = this.mainModel.recordID;
    EntityFieldMainModelobj.pageSize = 99999;
    this.entityFieldService.getEntityFieldList(EntityFieldMainModelobj).then((res: ResponseModel | null): void => {
      this.entityFields = res?.selectedList as EntityFieldMainModel[];
    })



  }

  ngOnChanges(changes: SimpleChanges) {
    // اگر لازم بود تغییرات را مدیریت کن
  }

  entityFields: EntityFieldMainModel[] = [];
  tabs: FormDesignerTab[] = [];

  async save() {
    debugger;
    if (this.tabs.length > 0)
      this.mainModel.formDesigneJson = this.getFormDesigneJson();

    let res: ResponseModel<any> | null;
    if (this.mainModel.recordID == null)
      res = await this.entityService.insertEntity(this.mainModel);
    else
      res = await this.entityService.updateEntity(this.mainModel);

    if (!res) return;

    this.responseHandler.handleResponse(res);
    this.modalRef?.close();
    this.parentList?.loadData();
  }



  async onDelete() {
    if (!this.mainModel.recordID) return;

    let res: any | null = await this.entityService.deleteEntity(this.mainModel.recordID);
    this.responseHandler.handleResponse(res);
    this.parentList.loadData();
  }


  tabsChange(tabs: FormDesignerTab[]) {
    this.tabs = tabs


  }

  getFormDesigneJson(): string | null {
    this.tabs.forEach(tab => {
      tab.rows.forEach(row => {
        row.columns.forEach(column => {
          column.fields.forEach(field => {
            debugger;
            const mainField = this.entityFields?.find(
              x => x.recordID === field.recordID
            );
            if (!mainField)
              return;
            // مشخصات اصلی فیلد را از لیست اصلی به‌روز کن
            Object.assign(field, mainField);
          });
        });
      });
    });
    return JSON.stringify(this.tabs);
  }
}


