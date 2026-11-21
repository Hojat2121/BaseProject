import { Injectable } from '@angular/core';
import { FactorItemMainModel } from '../models/factorItem-main-model';
import { EntityShowManagmentService } from '../../../../shared/components/sfn-tab-container/sfn-entity-show-managment-service';
import { SfnServerPortService } from '../../../../shared/public-service';
import { ResponseModel } from '../../../../shared/public-models';

@Injectable({
  providedIn: 'root'
})
export class FactorItemService {

  constructor(
    private sfnServerPortService: SfnServerPortService,
    private entityShowManagmentService: EntityShowManagmentService,
  ) { }

  public listUrl = 'api/aOTTest/factorItem/ListFactorItem';
  public comboBoxListUrl = 'api/aOTTest/factorItem/ListFactorItemForComboBox';

  getViewReportTokenForFormList(factorItemMainModel: FactorItemMainModel) {
    return this.sfnServerPortService.post(
      'api/aOTTest/factorItem/ViewReportList',
      factorItemMainModel
    );
  }

  /**
   * نمایش فرم اقلام فاکتور
   */

  async showForm(
    factorItemMainModel: FactorItemMainModel | null,
    parentList: any,
    isShowInTab: boolean = true
  ) {

    let modalTitle = 'اقلام فاکتور جدید';

    if (factorItemMainModel?.recordID) {

      const responseModel: ResponseModel | null =
        await this.getFactorItemList({
          recordID: factorItemMainModel.recordID
        });

      if (responseModel?.selectedList?.length) {

        factorItemMainModel = responseModel.selectedList[0];

        modalTitle = 'ویرایش ' + (factorItemMainModel?.factorItemName ?? '');
      }

    }
    else {

      if (!factorItemMainModel) {
        factorItemMainModel = this.getDefaultModel();
      }
    }

    this.entityShowManagmentService.showTabOrModal({
      isShowInTab: isShowInTab,
      title: modalTitle,
      componentName: 'factorItem-form',
      parentList: parentList,
      mainModel: factorItemMainModel ?? this.getDefaultModel()
    });

  }

  /**
   * دریافت لیست اقلام فاکتور ها
   */

  getFactorItemList(factorItemMainModel: Partial<FactorItemMainModel>) {

    return this.sfnServerPortService.post(
      'api/aOTTest/factorItem/ListFactorItem',
      factorItemMainModel
    );
  }

  /**
   * حذف اقلام فاکتور
   */

  deleteFactorItem(recordID: string | null) {

    return this.sfnServerPortService.post(
      'api/aOTTest/factorItem/DeleteFactorItem',
      { recordID: recordID }
    );
  }

  /**
   * بروزرسانی اقلام فاکتور
   */

  updateFactorItem(factorItemMainModel: Partial<FactorItemMainModel>) {

    let req: ResponseModel = this.validateModel(factorItemMainModel);

    if (req.resultTypeCode != 0) return req;

    return this.sfnServerPortService.post(
      'api/aOTTest/factorItem/UpdateFactorItem',
      factorItemMainModel
    );
  }

  /**
   * درج اقلام فاکتور جدید
   */

  insertFactorItem(factorItemMainModel: Partial<FactorItemMainModel>) {

    let req: ResponseModel = this.validateModel(factorItemMainModel);

    if (req.resultTypeCode != 0) return req;

    return this.sfnServerPortService.post(
      'api/aOTTest/factorItem/InsertFactorItem',
      factorItemMainModel
    );
  }

  /**
   * مدل پیش‌فرض
   */

  getDefaultModel(): FactorItemMainModel {
    const factorItemMainModel = new FactorItemMainModel();

    factorItemMainModel.isActive = true;

    return factorItemMainModel;
  }

  /**
   * اعتبارسنجی مدل
   */

  validateModel(mainModel: Partial<FactorItemMainModel>): ResponseModel {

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
