import { Injectable } from '@angular/core';
import { InfoMainModel } from '../models/info-main-model';
import { InfoTypeMainModel } from '../../infoType/models/infoType-main-model';
import { EntityShowManagmentService } from '../../../../shared/components/sfn-tab-container/sfn-entity-show-managment-service';
import { SfnServerPortService } from '../../../../shared/public-service';
import { ResponseModel } from '../../../../shared/public-models';
import { InfoTypeService } from '../../infoType/services/infoType.service';

@Injectable({
  providedIn: 'root'
})
export class InfoService {
  constructor(
    private sfnServerPortService: SfnServerPortService,
    private infoTypeService: InfoTypeService,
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
  async showForm(
    infoMainModel: InfoMainModel | null,
    parentList: any,
    isShowInTab: boolean = true
  ) {
    let modalTitle = 'اطلاعات عمومی جدید';

    /*
     * اگر RecordID داریم، اطلاعات کامل رکورد
     * را از سرور دریافت می‌کنیم.
     */
    if (infoMainModel?.recordID) {

      const responseModel: ResponseModel | null =
        await this.getInfoList({
          recordID: infoMainModel.recordID
        });

      if (responseModel?.selectedList?.length) {
        infoMainModel = responseModel.selectedList[0];

        modalTitle =
          'ویرایش ' + (infoMainModel?.infoName ?? '');
      }

    } else {

      /*
       * اگر مدل ارسال نشده باشد،
       * مدل پیش‌فرض ساخته می‌شود.
       */
      if (!infoMainModel) {
        infoMainModel = this.getDefaultModel();
      }

      /*
       * اگر infoTypeEnName داریم ولی
       * infoTypeRecordID نداریم،
       * RecordID نوع اطلاعات عمومی را از سرور دریافت می‌کنیم.
       */
      if (
        !infoMainModel.recordID &&
        infoMainModel.infoTypeEnName &&
        !infoMainModel.infoTypeRecordID
      ) {

        const infoTypeMainModel = new InfoTypeMainModel();

        infoTypeMainModel.infoTypeEnName =
          infoMainModel.infoTypeEnName;

        const responseModel: any =
          await this.infoTypeService.getInfoTypeList(
            infoTypeMainModel
          );

        if (responseModel?.selectedList?.length) {
          infoMainModel.infoTypeRecordID =
            responseModel.selectedList[0].recordID;
        }
      }
    }

    this.entityShowManagmentService.showTabOrModal({
      isShowInTab: isShowInTab,
      title: modalTitle,
      componentName: 'info-form',
      parentList: parentList,
      mainModel: infoMainModel ?? this.getDefaultModel()
    });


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
    let req: ResponseModel = this.validateModel(infoMainModel)
    if (req.resultTypeCode != 0) return req;


    return this.sfnServerPortService.post(
      'api/security/Info/UpdateInfo',
      infoMainModel
    );
  }

  /**
   * درج اطلاعات عمومی جدید
   */
  insertInfo(infoMainModel: Partial<InfoMainModel>) {
    let req: ResponseModel = this.validateModel(infoMainModel)
    if (req.resultTypeCode != 0) return req;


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
