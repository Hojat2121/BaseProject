import { Injectable } from '@angular/core';
import { SandaliMainModel } from '../models/sandali-main-model';
import { EntityShowManagmentService } from '../../../../shared/components/sfn-tab-container/sfn-entity-show-managment-service';
import { SfnServerPortService } from '../../../../shared/public-service';
import { ResponseModel } from '../../../../shared/public-models';

@Injectable({
  providedIn: 'root'
})
export class SandaliService {

  constructor(
    private sfnServerPortService: SfnServerPortService,
    private entityShowManagmentService: EntityShowManagmentService,
  ) { }

  public listUrl = 'api/aOTTest/sandali/ListSandali';
  public comboBoxListUrl = 'api/aOTTest/sandali/ListSandaliForComboBox';

  getViewReportTokenForFormList(sandaliMainModel: SandaliMainModel) {
    return this.sfnServerPortService.post(
      'api/aOTTest/sandali/ViewReportList',
      sandaliMainModel
    );
  }

  /**
   * نمایش فرم صندلی
   */

  async showForm(
    sandaliMainModel: SandaliMainModel | null,
    parentList: any,
    isShowInTab: boolean = true
  ) {

    let modalTitle = 'صندلی جدید';

    if (sandaliMainModel?.recordID) {

      const responseModel: ResponseModel | null =
        await this.getSandaliList({
          recordID: sandaliMainModel.recordID
        });

      if (responseModel?.selectedList?.length) {

        sandaliMainModel = responseModel.selectedList[0];

        modalTitle = 'ویرایش ' + (sandaliMainModel?.sandaliName ?? '');
      }

    }
    else {

      if (!sandaliMainModel) {
        sandaliMainModel = this.getDefaultModel();
      }
    }

    this.entityShowManagmentService.showTabOrModal({
      isShowInTab: isShowInTab,
      title: modalTitle,
      componentName: 'sandali-form',
      parentList: parentList,
      mainModel: sandaliMainModel ?? this.getDefaultModel()
    });

  }

  /**
   * دریافت لیست صندلی ها
   */

  getSandaliList(sandaliMainModel: Partial<SandaliMainModel>) {

    return this.sfnServerPortService.post(
      'api/aOTTest/sandali/ListSandali',
      sandaliMainModel
    );
  }

  /**
   * حذف صندلی
   */

  deleteSandali(recordID: string | null) {

    return this.sfnServerPortService.post(
      'api/aOTTest/sandali/DeleteSandali',
      { recordID: recordID }
    );
  }

  /**
   * بروزرسانی صندلی
   */

  updateSandali(sandaliMainModel: Partial<SandaliMainModel>) {

    let req: ResponseModel = this.validateModel(sandaliMainModel);

    if (req.resultTypeCode != 0) return req;

    return this.sfnServerPortService.post(
      'api/aOTTest/sandali/UpdateSandali',
      sandaliMainModel
    );
  }

  /**
   * درج صندلی جدید
   */

  insertSandali(sandaliMainModel: Partial<SandaliMainModel>) {

    let req: ResponseModel = this.validateModel(sandaliMainModel);

    if (req.resultTypeCode != 0) return req;

    return this.sfnServerPortService.post(
      'api/aOTTest/sandali/InsertSandali',
      sandaliMainModel
    );
  }

  /**
   * مدل پیش‌فرض
   */

  getDefaultModel(): SandaliMainModel {
    const sandaliMainModel = new SandaliMainModel();

    sandaliMainModel.isActive = true;

    return sandaliMainModel;
  }

  /**
   * اعتبارسنجی مدل
   */

  validateModel(mainModel: Partial<SandaliMainModel>): ResponseModel {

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
