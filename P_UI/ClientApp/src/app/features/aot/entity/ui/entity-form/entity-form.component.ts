import { Component, EventEmitter, Input, Optional, Output, SimpleChanges } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzFormModule } from 'ng-zorro-antd/form';
import { EntityMainModel } from '../../models';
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

@Component({
  selector: 'entity-form',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    NzTabsModule,
    NzInputModule,
    NzFormModule,
    SfnTextBoxComponent,
    SfnButtonComponent,

    MenuSelectComponent,
    EntitySelectComponent,
    SfnSwitchComponent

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

  constructor(
    private config: AppConfigService,
    private entityService: EntityService,
    private responseHandler: ResponseHandlerService,
    @Optional() private modalRef?: NzModalRef<EntityFormComponent>
  ) {
    this.position = this.config.tabPosition;
    this.nzType = this.config.nzType;
    this.theme = this.config.currentTheme;
  }

  ngOnInit() {
    this.mainModel = this.mainModel ?? new EntityMainModel();
  }

  ngOnChanges(changes: SimpleChanges) {
    // اگر لازم بود تغییرات را مدیریت کن
  }

  async save() {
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
}
