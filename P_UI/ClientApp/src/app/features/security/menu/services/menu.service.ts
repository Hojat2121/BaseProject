import { Injectable } from '@angular/core';
import {
  ResponseModel,
  EntityMultiRecordIDModel,
  ShowModalModel
} from 'src/app/shared/public-models';
import {
  SfnServerPortService,
  SfnModalService,
  SfnToolsService
} from 'src/app/shared/public-service';

import { MenuMainModel } from '../models';

@Injectable({
  providedIn: 'root'
})
export class MenuService {
  public readonly listUrl = 'api/security/menu/ListMenu';
  public readonly comboBoxListUrl = 'api/security/menu/ListMenuForComboBox';

  constructor(
    private sfnServerPortService: SfnServerPortService,
    private sfnModalService: SfnModalService,
    private sfnToolsService: SfnToolsService
  ) { }

  showForm(menuMainModel: MenuMainModel | null, parentList: any): void {
    let modalTitle = 'منو جدید';

    if (menuMainModel && menuMainModel.recordID) {
      modalTitle = `ویرایش منو ${menuMainModel.menuName}`;
    } else {
      if (!menuMainModel) {
        menuMainModel = this.getDefaultModel();
      }
    }

    const showModalModel: ShowModalModel = {
      dynamicObject: null,
      menuFilterName: '',
      modalTitle,
      componentName: 'menu-form-shell',
      notShowParts: '',
      parentList,
      isFixedBox: false,
      onClick: () => { },
      height: null
    };

    const openedComponent = this.sfnModalService.open(showModalModel);
    openedComponent.instance.mainModel = menuMainModel;
    openedComponent.instance.showModalModel = showModalModel;
  }

  showlist(menuMainModel: MenuMainModel): void {
    // این متد خالی است - می‌توان در آینده پیاده‌سازی کرد
  }

  getMenuList(menuMainModel: MenuMainModel) {
    return this.sfnServerPortService.post(this.listUrl, menuMainModel);
  }

  deleteMenu(model: EntityMultiRecordIDModel) {
    return this.sfnServerPortService.post('api/security/Menu/DeleteMenu', model);
  }

  updateMenu(model: MenuMainModel) {
    return this.sfnServerPortService.post('api/security/Menu/UpdateMenu', model);
  }

  insertMenu(model: MenuMainModel) {
    return this.sfnServerPortService.post('api/security/Menu/InsertMenu', model);
  }

  async getPageMenu(model: MenuMainModel): Promise<any> {
    const data = await this.sfnServerPortService.post(
      'api/security/Menu/ListMenuForPageMenu',
      model
    );

    if (data && data.resultTypeCode === 0) {
      data.selectedList = this.sfnToolsService.listToTree(data.selectedList);
    }

    return data;
  }

  getDefaultModel(): MenuMainModel {
    const model = new MenuMainModel();
    model.isActive = true;
    return model;
  }

  validateModel(model: MenuMainModel): ResponseModel {
    const response = new ResponseModel();
    response.resultMessageList.push('عملیات باموفقیت انجام گردید.');
    response.resultTypeCode = 0;

    if (!model.menuName) {
      response.resultMessageList.push('لطفا نام منو را وارد نمایید.');
      response.resultTypeCode = -40;
    }

    const hasParent = !!model.parentMenuRecordID;
    const isComponentNameEmpty = !model.componentName;

    if (hasParent && isComponentNameEmpty) {
      response.resultMessageList.push('لطفا نام کامپوننت را وارد نمایید.');
      response.resultTypeCode = -40;
    }

    // insert or update logic can be added here if needed

    if (response.resultTypeCode !== 0) {
      response.resultMessageList[0] = 'عملیات انجام نگرفت';
    }

    return response;
  }
}
