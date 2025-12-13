import { Component, EventEmitter, Input, Optional, Output, SimpleChanges } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzFormModule } from 'ng-zorro-antd/form';
import { MenuMainModel } from '../../models';
import { SfnButtonComponent } from '../../../../../shared/components/sfn-button/sfn-button.component';
import { MenuService } from '../../services/menu.service';
import { NzModalRef } from 'ng-zorro-antd/modal';
import { ResponseHandlerService } from '../../../../../shared/public-service/sfnResponseHandlerService';
import { ResponseModel, ResponseType } from '../../../../../shared/public-models';
import { SubSystemSelectComponent } from '../../../subSystem/ui/sub-system-select/sub-system-select.component';
import { MenuSelectComponent } from '../menu-select/menu-select.component';
import { SfnTextBoxComponent } from '../../../../../shared/components/sfn-text-box/sfn-text-box.component';
import { AppConfigService } from '../../../../../shared/public-service/sfnAppConfigService';

@Component({
  selector: 'menu-form',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    NzTabsModule,
    NzInputModule,
    NzFormModule,
    SfnTextBoxComponent,
    SfnButtonComponent,
    SubSystemSelectComponent,
    MenuSelectComponent
  ],
  templateUrl: './menu-form.component.html',
  styleUrls: ['./menu-form.component.css']
})
export class MenuFormComponent {
  @Input() mainModel: MenuMainModel = new MenuMainModel();
  @Output() mainModelChange = new EventEmitter<MenuMainModel>();

  @Input() parentList: any;

  position: any;
  nzType: any;
  theme: any;

  constructor(
    private config: AppConfigService,
    private menuService: MenuService,
    private responseHandler: ResponseHandlerService,
    @Optional() private modalRef?: NzModalRef<MenuFormComponent>
  ) {
    this.position = this.config.tabPosition;
    this.nzType = this.config.nzType;
    this.theme = this.config.currentTheme;
  }

  ngOnInit() {
    this.mainModel = this.mainModel ?? new MenuMainModel();
  }

  ngOnChanges(changes: SimpleChanges) {
    // اگر لازم بود تغییرات را مدیریت کن
  }

  async save() {
    let res: ResponseModel<any> | null;
    if (this.mainModel.recordID == null)
      res = await this.menuService.insertMenu(this.mainModel);
    else
      res = await this.menuService.updateMenu(this.mainModel);

    if (!res) return;

    this.responseHandler.handleResponse(res);
    this.modalRef?.close();
    this.parentList?.loadData();
  }



  async onDelete() {
    if (!this.mainModel.recordID) return;

    let res: any | null = await this.menuService.deleteMenu(this.mainModel.recordID);
    this.responseHandler.handleResponse(res);
    this.parentList.loadData();
  }
}
