import { Injectable } from '@angular/core';
import { KalaMainModel } from '../models/kala-main-model';
import { EntityShowManagmentService } from '../../../../shared/components/sfn-tab-container/sfn-entity-show-managment-service';
import { SfnServerPortService } from '../../../../shared/public-service';
import { ResponseModel } from '../../../../shared/public-models';

@Injectable({
  providedIn: 'root'
})
export class KalaService {

  constructor(
    private sfnServerPortService: SfnServerPortService,
    private entityShowManagmentService: EntityShowManagmentService,
  ) { }

  

  public listUrl = 'api/aOTTest/kala/ListKala';
  public comboBoxListUrl = 'api/aOTTest/kala/ListKalaForComboBox';

  getViewReportTokenForFormList(kalaMainModel: KalaMainModel) {
    return this.sfnServerPortService.post(
      'api/aOTTest/kala/ViewReportList',
      kalaMainModel
    );
  }

  /**
   * نمایش فرم کالا
   */

  async showForm(
    kalaMainModel: KalaMainModel | null,
    parentList: any,
    isShowInTab: boolean = true
  ) {

    let modalTitle = 'کالا جدید';

    if (kalaMainModel?.recordID) {

      const responseModel: ResponseModel | null =
        await this.getKalaList({
          recordID: kalaMainModel.recordID
        });

      if (responseModel?.selectedList?.length) {

        kalaMainModel =
          responseModel.selectedList[0];

        modalTitle = 'ویرایش ' +
          (kalaMainModel?.kalaName ?? '');

      }

    }
    else {

      if (!kalaMainModel) {
        kalaMainModel = this.getDefaultModel();
      }

    }

    this.entityShowManagmentService.showTabOrModal({
      isShowInTab: isShowInTab,
      title: modalTitle,
      componentName: 'kala-form',
      parentList: parentList,
      mainModel: kalaMainModel ?? this.getDefaultModel()
    });

  }

 /**
   * نمایش لیست کالا
   */

  async showList(
    kalaMainModel: KalaMainModel | null,
    parentList: any,
    isShowInTab: boolean = true
  ) {

    let modalTitle = 'کالا لیست';

    if (kalaMainModel?.recordID) {

      const responseModel: ResponseModel | null =
        await this.getKalaList({
          recordID: kalaMainModel.recordID
        });

      if (responseModel?.selectedList?.length) {

        kalaMainModel =
          responseModel.selectedList[0];

        modalTitle = ' های ' +
          (kalaMainModel?.kalaName ?? '');

      }

    }
    else {

      if (!kalaMainModel) {
        kalaMainModel = this.getDefaultModel();
      }

    }

    this.entityShowManagmentService.showTabOrModal({
      isShowInTab: isShowInTab,
      title: modalTitle,
      componentName: 'kala-list',
      parentList: parentList,
      mainModel: kalaMainModel ?? this.getDefaultModel()
    });

  }

  /**
   * دریافت لیست کالا ها
   */

  getKalaList(kalaMainModel: Partial<KalaMainModel>) {

    return this.sfnServerPortService.post(
      'api/aOTTest/kala/ListKala',
      kalaMainModel
    );
  }

  /**
   * حذف کالا
   */

  deleteKala(recordID: string | null) {

    return this.sfnServerPortService.post(
      'api/aOTTest/kala/DeleteKala',
      { recordID: recordID }
    );
  }

  /**
   * بروزرسانی کالا
   */

  updateKala(kalaMainModel: Partial<KalaMainModel>) {

    let req: ResponseModel =
      this.validateModel(kalaMainModel);

    if (req.resultTypeCode != 0) return req;

    return this.sfnServerPortService.post(
      'api/aOTTest/kala/UpdateKala',
      kalaMainModel
    );
  }

  /**
   * درج کالا جدید
   */

  insertKala(kalaMainModel: Partial<KalaMainModel>) {

    let req: ResponseModel =
      this.validateModel(kalaMainModel);

    if (req.resultTypeCode != 0) return req;

    return this.sfnServerPortService.post(
      'api/aOTTest/kala/InsertKala',
      kalaMainModel
    );
  }

  /**
   * مدل پیش‌فرض
   */

  getDefaultModel(): KalaMainModel {

    const kalaMainModel = new KalaMainModel();

    kalaMainModel.isActive = true;

    return kalaMainModel;
  }

  /**
   * اعتبارسنجی مدل
   */

  validateModel(mainModel: Partial<KalaMainModel>): ResponseModel {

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