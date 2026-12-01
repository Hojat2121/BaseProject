import { Injectable } from '@angular/core';
import { FactorMainModel } from '../models/factor-main-model';
import { EntityShowManagmentService } from '../../../../shared/components/sfn-tab-container/sfn-entity-show-managment-service';
import { SfnServerPortService } from '../../../../shared/public-service';
import { ResponseModel } from '../../../../shared/public-models';

@Injectable({
  providedIn: 'root'
})
export class FactorService {

  constructor(
    private sfnServerPortService: SfnServerPortService,
    private entityShowManagmentService: EntityShowManagmentService,
  ) { }

  public listUrl = 'api/aOTTest/factor/ListFactor';
  public comboBoxListUrl = 'api/aOTTest/factor/ListFactorForComboBox';

  getViewReportTokenForFormList(factorMainModel: FactorMainModel) {
    return this.sfnServerPortService.post(
      'api/aOTTest/factor/ViewReportList',
      factorMainModel
    );
  }

  /**
   * نمایش فرم فاکتور
   */

  async showForm(
    factorMainModel: FactorMainModel | null,
    parentList: any,
    isShowInTab: boolean = true
  ) {

    let modalTitle = 'فاکتور جدید';

    if (factorMainModel?.recordID) {

      const responseModel: ResponseModel | null =
        await this.getFactorList({
          recordID: factorMainModel.recordID
        });

      if (responseModel?.selectedList?.length) {

        factorMainModel = responseModel.selectedList[0];

        modalTitle = 'ویرایش ' + (factorMainModel?.factorName ?? '');
      }

    }
    else {

      if (!factorMainModel) {
        factorMainModel = this.getDefaultModel();
      }
    }

    this.entityShowManagmentService.showTabOrModal({
      isShowInTab: isShowInTab,
      title: modalTitle,
      componentName: 'factor-form',
      parentList: parentList,
      mainModel: factorMainModel ?? this.getDefaultModel()
    });

  }

  /**
   * دریافت لیست فاکتور ها
   */

  getFactorList(factorMainModel: Partial<FactorMainModel>) {

    return this.sfnServerPortService.post(
      'api/aOTTest/factor/ListFactor',
      factorMainModel
    );
  }

  /**
   * حذف فاکتور
   */

  deleteFactor(recordID: string | null) {

    return this.sfnServerPortService.post(
      'api/aOTTest/factor/DeleteFactor',
      { recordID: recordID }
    );
  }

  /**
   * بروزرسانی فاکتور
   */

  updateFactor(factorMainModel: Partial<FactorMainModel>) {

    let req: ResponseModel = this.validateModel(factorMainModel);

    if (req.resultTypeCode != 0) return req;

    return this.sfnServerPortService.post(
      'api/aOTTest/factor/UpdateFactor',
      factorMainModel
    );
  }

  /**
   * درج فاکتور جدید
   */

  insertFactor(factorMainModel: Partial<FactorMainModel>) {

    let req: ResponseModel = this.validateModel(factorMainModel);

    if (req.resultTypeCode != 0) return req;

    return this.sfnServerPortService.post(
      'api/aOTTest/factor/InsertFactor',
      factorMainModel
    );
  }

  /**
   * مدل پیش‌فرض
   */

  getDefaultModel(): FactorMainModel {
    const factorMainModel = new FactorMainModel();

    factorMainModel.isActive = true;

    return factorMainModel;
  }

  /**
   * اعتبارسنجی مدل
   */

  validateModel(mainModel: Partial<FactorMainModel>): ResponseModel {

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
