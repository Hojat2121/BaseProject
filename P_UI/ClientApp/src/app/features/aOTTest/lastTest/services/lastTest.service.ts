import { Injectable } from '@angular/core';
import { LastTestMainModel } from '../models/lastTest-main-model';
import { EntityShowManagmentService } from '../../../../shared/components/sfn-tab-container/sfn-entity-show-managment-service';
import { SfnServerPortService } from '../../../../shared/public-service';
import { ResponseModel } from '../../../../shared/public-models';

@Injectable({
  providedIn: 'root'
})
export class LastTestService {

  constructor(
    private sfnServerPortService: SfnServerPortService,
    private entityShowManagmentService: EntityShowManagmentService,
  ) { }

  public listUrl = 'api/aOTTest/lastTest/ListLastTest';
  public comboBoxListUrl = 'api/aOTTest/lastTest/ListLastTestForComboBox';

  getViewReportTokenForFormList(lastTestMainModel: LastTestMainModel) {
    return this.sfnServerPortService.post(
      'api/aOTTest/lastTest/ViewReportList',
      lastTestMainModel
    );
  }

  /**
   * نمایش فرم تست آخر
   */

  async showForm(
    lastTestMainModel: LastTestMainModel | null,
    parentList: any,
    isShowInTab: boolean = true
  ) {

    let modalTitle = 'تست آخر جدید';

    if (lastTestMainModel?.recordID) {

      const responseModel: ResponseModel | null =
        await this.getLastTestList({
          recordID: lastTestMainModel.recordID
        });

      if (responseModel?.selectedList?.length) {

        lastTestMainModel = responseModel.selectedList[0];

        modalTitle = 'ویرایش ' + (lastTestMainModel?.lastTestName ?? '');
      }

    }
    else {

      if (!lastTestMainModel) {
        lastTestMainModel = this.getDefaultModel();
      }
    }

    this.entityShowManagmentService.showTabOrModal({
      isShowInTab: isShowInTab,
      title: modalTitle,
      componentName: 'lastTest-form',
      parentList: parentList,
      mainModel: lastTestMainModel ?? this.getDefaultModel()
    });

  }

  /**
   * دریافت لیست تست آخر ها
   */

  getLastTestList(lastTestMainModel: Partial<LastTestMainModel>) {

    return this.sfnServerPortService.post(
      'api/aOTTest/lastTest/ListLastTest',
      lastTestMainModel
    );
  }

  /**
   * حذف تست آخر
   */

  deleteLastTest(recordID: string | null) {

    return this.sfnServerPortService.post(
      'api/aOTTest/lastTest/DeleteLastTest',
      { recordID: recordID }
    );
  }

  /**
   * بروزرسانی تست آخر
   */

  updateLastTest(lastTestMainModel: Partial<LastTestMainModel>) {

    let req: ResponseModel = this.validateModel(lastTestMainModel);

    if (req.resultTypeCode != 0) return req;

    return this.sfnServerPortService.post(
      'api/aOTTest/lastTest/UpdateLastTest',
      lastTestMainModel
    );
  }

  /**
   * درج تست آخر جدید
   */

  insertLastTest(lastTestMainModel: Partial<LastTestMainModel>) {

    let req: ResponseModel = this.validateModel(lastTestMainModel);

    if (req.resultTypeCode != 0) return req;

    return this.sfnServerPortService.post(
      'api/aOTTest/lastTest/InsertLastTest',
      lastTestMainModel
    );
  }

  /**
   * مدل پیش‌فرض
   */

  getDefaultModel(): LastTestMainModel {
    const lastTestMainModel = new LastTestMainModel();

    lastTestMainModel.isActive = true;

    return lastTestMainModel;
  }

  /**
   * اعتبارسنجی مدل
   */

  validateModel(mainModel: Partial<LastTestMainModel>): ResponseModel {

    const responseModel = new ResponseModel();

    responseModel.resultMessageList.push('عملیات باموفقیت انجام گردید.');

    responseModel.resultTypeCode = 0;

    // اعتبارسنجی فیلدهای اجباری این Entity

    if (responseModel.resultTypeCode !== 0) {

      responseModel.resultMessageList[0] = 'عملیات انجام نگرفت';

    }

    return responseModel;
  }

}
