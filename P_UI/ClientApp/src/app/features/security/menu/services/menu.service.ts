import { Injectable } from '@angular/core';
import { MenuMainModel } from '../models';
import { EntityShowManagmentService } from '../../../../shared/components/sfn-tab-container/sfn-entity-show-managment-service';
import { SfnServerPortService, SfnToolsService } from '../../../../shared/public-service';
import { ResponseModel } from '../../../../shared/public-models';

@Injectable({
  providedIn: 'root'
})
export class MenuService {
  constructor(
    private sfnServerPortService: SfnServerPortService,
    private entityShowManagmentService: EntityShowManagmentService,
    private sfnToolsService: SfnToolsService,
  ) { }

  public listUrl = 'api/security/menu/ListMenu';
  public comboBoxListUrl = 'api/security/menu/ListMenuForComboBox';


  getViewReportTokenForFormList(menuMainModel: MenuMainModel) {
    return this.sfnServerPortService.post('api/security/menu/ViewReportList', menuMainModel);
  }

  /**
   * نمایش فرم منو
   */
  showForm(menuMainModel: MenuMainModel | null, parentList: any, isShowInTab: boolean = true) {
    let modalTitle = 'منو جدید';
    if (menuMainModel != null && menuMainModel?.recordID) {
      this.getMenuList({ recordID: menuMainModel.recordID })
        .then((responseModel: ResponseModel | null) => {
          if (responseModel?.selectedList?.length) {
            menuMainModel = responseModel.selectedList[0];
            modalTitle = 'ویرایش ' + (menuMainModel?.menuName ?? '');
          }

          this.entityShowManagmentService.showTabOrModal({
            isShowInTab: isShowInTab,
            title: modalTitle,
            componentName: 'menu-form',
            parentList: parentList,
            mainModel: menuMainModel ?? this.getDefaultModel()
          });
        });
    } else {
      // همیشه مدل پیش‌فرض داشته باشیم
      if (!menuMainModel) {
        menuMainModel = this.getDefaultModel();
      }
      this.entityShowManagmentService.showTabOrModal({
        isShowInTab: isShowInTab,
        title: modalTitle,
        componentName: 'menu-form',
        parentList: parentList,
        mainModel: menuMainModel ?? this.getDefaultModel()
      });
    }
  }



  /**
   * دریافت لیست منو‌ها
   */
  getMenuList(menuMainModel: Partial<MenuMainModel>) {
    return this.sfnServerPortService.post(
      'api/security/Menu/ListMenu',
      menuMainModel
    );
  }


  getPageMenu(menuMainModel: MenuMainModel) {
    return this.sfnServerPortService.post('api/security/Menu/ListMenuForPageMenu', menuMainModel).then((data:any) => {

      if (data.resultTypeCode == 0)
        data.selectedList = this.sfnToolsService.listToTree(data.selectedList);
      return data;
    });
  }

  /**
   * حذف منو
   */
  deleteMenu(recordID: string | null) {
    return this.sfnServerPortService.post(
      'api/security/Menu/DeleteMenu',
      { recordID: recordID }
    )
  }

  /**
   * بروزرسانی منو
   */
  updateMenu(menuMainModel: Partial<MenuMainModel>) {
    return this.sfnServerPortService.post(
      'api/security/Menu/UpdateMenu',
      menuMainModel
    );
  }

  /**
   * درج منو جدید
   */
  insertMenu(menuMainModel: Partial<MenuMainModel>) {
    return this.sfnServerPortService.post(
      'api/security/Menu/InsertMenu',
      menuMainModel
    );
  }

  /**
   * مدل پیش‌فرض
   */
  getDefaultModel(): MenuMainModel {
    const menuMainModel = new MenuMainModel();
    menuMainModel.isActive = true;
    return menuMainModel;
  }

  /**
   * اعتبارسنجی مدل
   */
  validateModel(mainModel: Partial<MenuMainModel>): ResponseModel {
    const responseModel = new ResponseModel();
    responseModel.resultMessageList.push('عملیات باموفقیت انجام گردید.');
    responseModel.resultTypeCode = 0;

    if (!mainModel.menuName) {
      responseModel.resultMessageList.push('لطفا نام منو را وارد نمایید.');
      responseModel.resultTypeCode = -40;
    }

    // اینجا می‌تونی اعتبارسنجی insert/update رو اضافه کنی

    if (responseModel.resultTypeCode !== 0) {
      responseModel.resultMessageList[0] = 'عملیات انجام نگرفت';
    }

    return responseModel;
  }
}
