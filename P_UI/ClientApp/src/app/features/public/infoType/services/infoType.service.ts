import { Injectable } from '@angular/core';

import { InfoTypeMainModel } from '../models/infoType-main-model';

import { EntityShowManagmentService } from '../../../../shared/components/sfn-tab-container/sfn-entity-show-managment-service';
import { SfnServerPortService } from '../../../../shared/public-service';
import { ResponseModel } from '../../../../shared/public-models';

@Injectable({
  providedIn: 'root'
})
export class InfoTypeService {

  public listUrl = 'api/public/infoType/ListInfoType';
  public comboBoxListUrl = 'api/public/infoType/ListInfoTypeForComboBox';

  constructor(
    private sfnServerPortService: SfnServerPortService,
    private entityShowManagmentService: EntityShowManagmentService
  ) { }


  /**
   * دریافت توکن گزارش لیست انواع اطلاعات عمومی
   */
  getViewReportTokenForFormList(
    infoTypeMainModel: InfoTypeMainModel
  ) {
    return this.sfnServerPortService.post(
      'api/public/infoType/ViewReportList',
      infoTypeMainModel
    );
  }


  /**
   * نمایش فرم نوع اطلاعات عمومی
   */
  async showForm(
    infoTypeMainModel: InfoTypeMainModel | null,
    parentList: any,
    isShowInTab: boolean = true
  ) {

    let modalTitle = 'نوع اطلاعات عمومی جدید';


    /*
     * اگر RecordID داریم،
     * اطلاعات کامل رکورد را از سرور می‌گیریم.
     */
    if (infoTypeMainModel?.recordID) {

      const responseModel: ResponseModel | null =
        await this.getInfoTypeList({
          recordID: infoTypeMainModel.recordID
        });

      if (responseModel?.selectedList?.length) {

        infoTypeMainModel =
          responseModel.selectedList[0];

        modalTitle =
          'ویرایش ' +
          (infoTypeMainModel?.infoTypeName ?? '');
      }

    }
    else {

      /*
       * همیشه باید مدل معتبر داشته باشیم.
       */
      if (!infoTypeMainModel) {
        infoTypeMainModel = this.getDefaultModel();
      }
    }


    /*
     * مدل آماده است؛ فرم را نمایش می‌دهیم.
     */
    this.entityShowManagmentService.showTabOrModal({
      isShowInTab: isShowInTab,
      title: modalTitle,
      componentName: 'infoType-form',
      parentList: parentList,
      mainModel:
        infoTypeMainModel ?? this.getDefaultModel()
    });
  }


  /**
   * دریافت لیست انواع اطلاعات عمومی
   */
  getInfoTypeList(
    infoTypeMainModel: Partial<InfoTypeMainModel>
  ) {
    return this.sfnServerPortService.post(
      this.listUrl,
      infoTypeMainModel
    );
  }


  /**
   * حذف نوع اطلاعات عمومی
   */
  deleteInfoType(recordID: string | null) {
    return this.sfnServerPortService.post(
      'api/security/InfoType/DeleteInfoType',
      {
        recordID: recordID
      }
    );
  }


  /**
   * بروزرسانی نوع اطلاعات عمومی
   */
  updateInfoType(
    infoTypeMainModel: Partial<InfoTypeMainModel>
  ) {

    const responseModel: ResponseModel =
      this.validateModel(infoTypeMainModel);

    if (responseModel.resultTypeCode !== 0) {
      return responseModel;
    }

    return this.sfnServerPortService.post(
      'api/public/InfoType/UpdateInfoType',
      infoTypeMainModel
    );
  }


  /**
   * درج نوع اطلاعات عمومی جدید
   */
  insertInfoType(
    infoTypeMainModel: Partial<InfoTypeMainModel>
  ) {

    const responseModel: ResponseModel =
      this.validateModel(infoTypeMainModel);

    if (responseModel.resultTypeCode !== 0) {
      return responseModel;
    }

    return this.sfnServerPortService.post(
      'api/public/InfoType/InsertInfoType',
      infoTypeMainModel
    );
  }


  /**
   * مدل پیش‌فرض
   */
  getDefaultModel(): InfoTypeMainModel {

    const infoTypeMainModel =
      new InfoTypeMainModel();

    infoTypeMainModel.isActive = true;

    return infoTypeMainModel;
  }


  /**
   * اعتبارسنجی مدل
   */
  validateModel(
    mainModel: Partial<InfoTypeMainModel>
  ): ResponseModel {

    const responseModel = new ResponseModel();

    responseModel.resultTypeCode = 0;
    responseModel.resultMessageList.push(
      'عملیات باموفقیت انجام گردید.'
    );


    if (!mainModel.infoTypeName) {

      responseModel.resultMessageList.push(
        'لطفا نام نوع اطلاعات عمومی را وارد نمایید.'
      );

      responseModel.resultTypeCode = -40;
    }


    if (responseModel.resultTypeCode !== 0) {
      responseModel.resultMessageList[0] =
        'عملیات انجام نگرفت';
    }

    return responseModel;
  }
}
