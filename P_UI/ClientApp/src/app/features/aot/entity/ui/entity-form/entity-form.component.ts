import { Component, EventEmitter, Input, Optional, Output, SimpleChanges } from '@angular/core';

import { FormsModule } from '@angular/forms';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzFormModule } from 'ng-zorro-antd/form';
import { EntityMainModel } from '../../models/entity-main-model';
import { EntityService } from '../../services/entity.service';
import { NzModalRef } from 'ng-zorro-antd/modal';
import { ResponseHandlerService } from '../../../../../shared/public-service/sfnResponseHandlerService';
import { ResponseModel, ResponseType } from '../../../../../shared/public-models';
import { MenuSelectComponent } from '../../../../security/menu/ui/menu-select/menu-select.component';
import { fadeSlideAnimation } from '../../../../../shared/public-animations/fade-slide.animation';
import { AppConfigService } from '../../../../../shared/public-service/sfnAppConfigService';
import { EntityFieldListComponent } from '../../../entityField/ui/entityField-list/entityField-list.component';
import { EntityFieldMainModel } from '../../../entityField/models/entityField-main-model';
import { EntityFormDesignerComponent, FormDesignerTab } from '../entity-formDesigner/entity-formDesigner.component';
import { EntityFieldService } from '../../../entityField/services/entityField.service';
import { SFN_FORM_ELEMENTS } from '../../../../../shared/components/sfn-form-elements';
import { ModuleFolderSelectComponent } from '../../../moduleFolder/ui/moduleFolder-select/moduleFolder-select.component';
import { ModuleFolderMainModel } from '../../../moduleFolder/models/moduleFolder-main-model';
import { EntitySelectComponent } from '../entity-select/entity-select.component';

@Component({
  selector: 'entity-form',
  standalone: true,
  imports: [
    FormsModule,
    NzTabsModule,
    NzInputModule,
    NzFormModule,

    EntitySelectComponent,
    EntityFieldListComponent,
    MenuSelectComponent,
    EntityFormDesignerComponent,

    ModuleFolderSelectComponent,


    SFN_FORM_ELEMENTS,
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


  onModuleFolderChange(value: any): void {
    const moduleFolderModel = value as ModuleFolderMainModel;
    if (moduleFolderModel != null) {
      this.mainModel.moduleFolderName = moduleFolderModel.folderName;
      this.mainModel.schemaName = moduleFolderModel.sqlSchema;
    }
  }



  onLinkEntity1hange(value: any): void {

    const entityMainModel = value as EntityMainModel | null;

    this.mainModel.linkEntity1Name = entityMainModel?.entityName ?? '';
    this.mainModel.linkEntity1EnName = entityMainModel?.entityEnName ?? '';

    this.mainModel.entityName =
      `ارتباط ${this.mainModel.linkEntity1Name ?? ''} و ${this.mainModel.linkEntity2Name ?? ''}`;

    this.mainModel.entityEnName =
      `${this.mainModel.linkEntity1EnName ?? ''}${this.mainModel.linkEntity2EnName ?? ''}`;

  }

  onLinkEntity2hange(value: any): void {

    const entityMainModel = value as EntityMainModel | null;

    this.mainModel.linkEntity2Name = entityMainModel?.entityName ?? '';
    this.mainModel.linkEntity2EnName = entityMainModel?.entityEnName ?? '';

    this.mainModel.entityName =
      `ارتباط ${this.mainModel.linkEntity1Name ?? ''} و ${this.mainModel.linkEntity2Name ?? ''}`;

    this.mainModel.entityEnName =
      `${this.mainModel.linkEntity1EnName ?? ''}${this.mainModel.linkEntity2EnName ?? ''}`;

  }

}


