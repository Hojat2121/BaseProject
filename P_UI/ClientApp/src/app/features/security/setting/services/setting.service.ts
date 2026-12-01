import { Injectable } from '@angular/core';
import { SettingMainModel } from '../models/setting-main-model';
import { EntityShowManagmentService } from '../../../../shared/components/sfn-tab-container/sfn-entity-show-managment-service';
import { SfnServerPortService } from '../../../../shared/public-service';
import { ResponseModel } from '../../../../shared/public-models';

@Injectable({
  providedIn: 'root'
})
export class SettingService {

  constructor(
    private sfnServerPortService: SfnServerPortService,
    private entityShowManagmentService: EntityShowManagmentService,
  ) { }

  

  public listUrl = 'api/security/setting/ListSetting';
  public comboBoxListUrl = 'api/security/setting/ListSettingForComboBox';

  getViewReportTokenForFormList(settingMainModel: SettingMainModel) {
    return this.sfnServerPortService.post(
      'api/security/setting/ViewReportList',
      settingMainModel
    );
  }

  /**
   * نمایش فرم تنظیمات
   */

  async showForm(
    settingMainModel: SettingMainModel | null,
    parentList: any,
    isShowInTab: boolean = true
  ) {

    let modalTitle = 'تنظیمات جدید';

    if (settingMainModel?.recordID) {

      const responseModel: ResponseModel | null =
        await this.getSettingList({
          recordID: settingMainModel.recordID
        });

      if (responseModel?.selectedList?.length) {

        settingMainModel =
          responseModel.selectedList[0];

        modalTitle = 'ویرایش ' +
          (settingMainModel?.settingName ?? '');

      }

    }
    else {

      if (!settingMainModel) {
        settingMainModel = this.getDefaultModel();
      }

    }

    this.entityShowManagmentService.showTabOrModal({
      isShowInTab: isShowInTab,
      title: modalTitle,
      componentName: 'setting-form',
      parentList: parentList,
      mainModel: settingMainModel ?? this.getDefaultModel()
    });

  }

 /**
   * نمایش لیست تنظیمات
   */

  async showList(
    settingMainModel: SettingMainModel | null,
    parentList: any,
    isShowInTab: boolean = true
  ) {

    let modalTitle = 'تنظیمات لیست';

    if (settingMainModel?.recordID) {

      const responseModel: ResponseModel | null =
        await this.getSettingList({
          recordID: settingMainModel.recordID
        });

      if (responseModel?.selectedList?.length) {

        settingMainModel =
          responseModel.selectedList[0];

        modalTitle = ' های ' +
          (settingMainModel?.settingName ?? '');

      }

    }
    else {

      if (!settingMainModel) {
        settingMainModel = this.getDefaultModel();
      }

    }

    this.entityShowManagmentService.showTabOrModal({
      isShowInTab: isShowInTab,
      title: modalTitle,
      componentName: 'setting-list',
      parentList: parentList,
      mainModel: settingMainModel ?? this.getDefaultModel()
    });

  }

  /**
   * دریافت لیست تنظیمات ها
   */

  getSettingList(settingMainModel: Partial<SettingMainModel>) {

    return this.sfnServerPortService.post(
      'api/security/setting/ListSetting',
      settingMainModel
    );
  }

  /**
   * حذف تنظیمات
   */

  deleteSetting(recordID: string | null) {

    return this.sfnServerPortService.post(
      'api/security/setting/DeleteSetting',
      { recordID: recordID }
    );
  }

  /**
   * بروزرسانی تنظیمات
   */

  updateSetting(settingMainModel: Partial<SettingMainModel>) {

    let req: ResponseModel =
      this.validateModel(settingMainModel);

    if (req.resultTypeCode != 0) return req;

    return this.sfnServerPortService.post(
      'api/security/setting/UpdateSetting',
      settingMainModel
    );
  }

  /**
   * درج تنظیمات جدید
   */

  insertSetting(settingMainModel: Partial<SettingMainModel>) {

    let req: ResponseModel =
      this.validateModel(settingMainModel);

    if (req.resultTypeCode != 0) return req;

    return this.sfnServerPortService.post(
      'api/security/setting/InsertSetting',
      settingMainModel
    );
  }

  /**
   * مدل پیش‌فرض
   */

  getDefaultModel(): SettingMainModel {

    const settingMainModel = new SettingMainModel();

    settingMainModel.isActive = true;

    return settingMainModel;
  }

  /**
   * اعتبارسنجی مدل
   */

  validateModel(mainModel: Partial<SettingMainModel>): ResponseModel {

    const responseModel = new ResponseModel();

    responseModel.resultMessageList.push(
      'عملیات باموفقیت انجام گردید.');

    responseModel.resultTypeCode = 0;

    // اعتبارسنجی فیلدهای اجباری این Entity

    if (responseModel.resultTypeCode !== 0) {

      responseModel.resultMessageList[0] =
        'عملیات انجام نگرفت';

    }

    return responseModel;
  }

}