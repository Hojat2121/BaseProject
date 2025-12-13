import { Injectable } from '@angular/core';
import { InfoMainModel } from '../models';
import { EntityShowManagmentService } from '../../../../shared/components/sfn-tab-container/sfn-entity-show-managment-service';
import { SfnServerPortService } from '../../../../shared/public-service';
import { ResponseModel } from '../../../../shared/public-models';

@Injectable({
  providedIn: 'root'
})
export class InfoService {
  constructor(
    private sfnServerPortService: SfnServerPortService,
    private entityShowManagmentService: EntityShowManagmentService,
  ) { }

  public listUrl = 'api/security/info/ListInfo';
  public comboBoxListUrl = 'api/security/info/ListInfoForComboBox';


  getViewReportTokenForFormList(infoMainModel: InfoMainModel) {
    return this.sfnServerPortService.post('api/security/info/ViewReportList', infoMainModel);
  }

  /**
   * نمایش فرم اطلاعات عمومی
   */
  showForm(infoMainModel: InfoMainModel | null, parentList: any, isShowInTab: boolean = true) {
    let modalTitle = 'اطلاعات عمومی جدید';
    if (infoMainModel != null && infoMainModel?.recordID) {
      this.getInfoList({ recordID: infoMainModel.recordID })
        .then((responseModel: ResponseModel | null) => {
          if (responseModel?.selectedList?.length) {
            infoMainModel = responseModel.selectedList[0];
            modalTitle = 'ویرایش ' + (infoMainModel?.infoName ?? '');
          }

          this.entityShowManagmentService.showTabOrModal({
            isShowInTab: isShowInTab,
            title: modalTitle,
            componentName: 'info-form',
            parentList: parentList,
            mainModel: infoMainModel ?? this.getDefaultModel()
          });
        });
    } else {
      // همیشه مدل پیش‌فرض داشته باشیم
      if (!infoMainModel) {
        infoMainModel = this.getDefaultModel();
      }
      this.entityShowManagmentService.showTabOrModal({
        isShowInTab: isShowInTab,
        title: modalTitle,
        componentName: 'info-form',
        parentList: parentList,
        mainModel: infoMainModel ?? this.getDefaultModel()
      });
    }
  }



  /**
   * دریافت لیست اطلاعات عمومی‌ها
   */
  getInfoList(infoMainModel: Partial<InfoMainModel>) {
    return this.sfnServerPortService.post(
      'api/security/Info/ListInfo',
      infoMainModel
    );
  }

  /**
   * حذف اطلاعات عمومی
   */
  deleteInfo(recordID: string | null) {
    return this.sfnServerPortService.post(
      'api/security/Info/DeleteInfo',
      { recordID: recordID }
    )
  }

  /**
   * بروزرسانی اطلاعات عمومی
   */
  updateInfo(infoMainModel: Partial<InfoMainModel>) {
    return this.sfnServerPortService.post(
      'api/security/Info/UpdateInfo',
      infoMainModel
    );
  }

  /**
   * درج اطلاعات عمومی جدید
   */
  insertInfo(infoMainModel: Partial<InfoMainModel>) {
    return this.sfnServerPortService.post(
      'api/security/Info/InsertInfo',
      infoMainModel
    );
  }

  /**
   * مدل پیش‌فرض
   */
  getDefaultModel(): InfoMainModel {
    const infoMainModel = new InfoMainModel();
    infoMainModel.isActive = true;
    return infoMainModel;
  }

  /**
   * اعتبارسنجی مدل
   */
  validateModel(mainModel: Partial<InfoMainModel>): ResponseModel {
    const responseModel = new ResponseModel();
    responseModel.resultMessageList.push('عملیات باموفقیت انجام گردید.');
    responseModel.resultTypeCode = 0;

    if (!mainModel.infoName) {
      responseModel.resultMessageList.push('لطفا نام اطلاعات عمومی را وارد نمایید.');
      responseModel.resultTypeCode = -40;
    }

    // اینجا می‌تونی اعتبارسنجی insert/update رو اضافه کنی

    if (responseModel.resultTypeCode !== 0) {
      responseModel.resultMessageList[0] = 'عملیات انجام نگرفت';
    }

    return responseModel;
  }
}
