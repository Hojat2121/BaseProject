import { Injectable } from '@angular/core';
import { TestTwoMainModel } from '../models/testTwo-main-model';
import { EntityShowManagmentService } from '../../../../shared/components/sfn-tab-container/sfn-entity-show-managment-service';
import { SfnServerPortService } from '../../../../shared/public-service';
import { ResponseModel } from '../../../../shared/public-models';

@Injectable({
  providedIn: 'root'
})
export class TestTwoService {

  constructor(
    private sfnServerPortService: SfnServerPortService,
    private entityShowManagmentService: EntityShowManagmentService,
  ) { }

  public listUrl = 'api/aOTTest/testTwo/ListTestTwo';
  public comboBoxListUrl = 'api/aOTTest/testTwo/ListTestTwoForComboBox';

  getViewReportTokenForFormList(testTwoMainModel: TestTwoMainModel) {
    return this.sfnServerPortService.post(
      'api/aOTTest/testTwo/ViewReportList',
      testTwoMainModel
    );
  }

  /**
   * نمایش فرم تست دوم
   */

  async showForm(
    testTwoMainModel: TestTwoMainModel | null,
    parentList: any,
    isShowInTab: boolean = true
  ) {

    let modalTitle = 'تست دوم جدید';

    if (testTwoMainModel?.recordID) {

      const responseModel: ResponseModel | null =
        await this.getTestTwoList({
          recordID: testTwoMainModel.recordID
        });

      if (responseModel?.selectedList?.length) {

        testTwoMainModel =
          responseModel.selectedList[0];

        modalTitle = 'ویرایش ' +
          (testTwoMainModel?.testTwoName ?? '');

      }

    }
    else {

      if (!testTwoMainModel) {
        testTwoMainModel = this.getDefaultModel();
      }

    }

    this.entityShowManagmentService.showTabOrModal({
      isShowInTab: isShowInTab,
      title: modalTitle,
      componentName: 'testTwo-form',
      parentList: parentList,
      mainModel: testTwoMainModel ?? this.getDefaultModel()
    });

  }

 /**
   * نمایش لیست تست دوم
   */

  async showList(
    testTwoMainModel: TestTwoMainModel | null,
    parentList: any,
    isShowInTab: boolean = true
  ) {

    let modalTitle = 'تست دوم لیست';

    if (testTwoMainModel?.recordID) {

      const responseModel: ResponseModel | null =
        await this.getTestTwoList({
          recordID: testTwoMainModel.recordID
        });

      if (responseModel?.selectedList?.length) {

        testTwoMainModel =
          responseModel.selectedList[0];

        modalTitle = ' های ' +
          (testTwoMainModel?.testTwoName ?? '');

      }

    }
    else {

      if (!testTwoMainModel) {
        testTwoMainModel = this.getDefaultModel();
      }

    }

    this.entityShowManagmentService.showTabOrModal({
      isShowInTab: isShowInTab,
      title: modalTitle,
      componentName: 'testTwo-list',
      parentList: parentList,
      mainModel: testTwoMainModel ?? this.getDefaultModel()
    });

  }

  /**
   * دریافت لیست تست دوم ها
   */

  getTestTwoList(testTwoMainModel: Partial<TestTwoMainModel>) {

    return this.sfnServerPortService.post(
      'api/aOTTest/testTwo/ListTestTwo',
      testTwoMainModel
    );
  }

  /**
   * حذف تست دوم
   */

  deleteTestTwo(recordID: string | null) {

    return this.sfnServerPortService.post(
      'api/aOTTest/testTwo/DeleteTestTwo',
      { recordID: recordID }
    );
  }

  /**
   * بروزرسانی تست دوم
   */

  updateTestTwo(testTwoMainModel: Partial<TestTwoMainModel>) {

    let req: ResponseModel =
      this.validateModel(testTwoMainModel);

    if (req.resultTypeCode != 0) return req;

    return this.sfnServerPortService.post(
      'api/aOTTest/testTwo/UpdateTestTwo',
      testTwoMainModel
    );
  }

  /**
   * درج تست دوم جدید
   */

  insertTestTwo(testTwoMainModel: Partial<TestTwoMainModel>) {

    let req: ResponseModel =
      this.validateModel(testTwoMainModel);

    if (req.resultTypeCode != 0) return req;

    return this.sfnServerPortService.post(
      'api/aOTTest/testTwo/InsertTestTwo',
      testTwoMainModel
    );
  }

  /**
   * مدل پیش‌فرض
   */

  getDefaultModel(): TestTwoMainModel {

    const testTwoMainModel = new TestTwoMainModel();

    testTwoMainModel.isActive = true;

    return testTwoMainModel;
  }

  /**
   * اعتبارسنجی مدل
   */

  validateModel(mainModel: Partial<TestTwoMainModel>): ResponseModel {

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