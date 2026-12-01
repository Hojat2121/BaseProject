import { Injectable } from '@angular/core';
import { MizMainModel } from '../models/miz-main-model';
import { EntityShowManagmentService } from '../../../../shared/components/sfn-tab-container/sfn-entity-show-managment-service';
import { SfnServerPortService } from '../../../../shared/public-service';
import { ResponseModel } from '../../../../shared/public-models';

@Injectable({
  providedIn: 'root'
})
export class MizService {

  constructor(
    private sfnServerPortService: SfnServerPortService,
    private entityShowManagmentService: EntityShowManagmentService,
  ) { }

  public listUrl = 'api/aOTTest/miz/ListMiz';
  public comboBoxListUrl = 'api/aOTTest/miz/ListMizForComboBox';

  getViewReportTokenForFormList(mizMainModel: MizMainModel) {
    return this.sfnServerPortService.post(
      'api/aOTTest/miz/ViewReportList',
      mizMainModel
    );
  }

  /**
   * نمایش فرم میز
   */

  async showForm(
    mizMainModel: MizMainModel | null,
    parentList: any,
    isShowInTab: boolean = true
  ) {

    let modalTitle = 'میز جدید';

    if (mizMainModel?.recordID) {

      const responseModel: ResponseModel | null =
        await this.getMizList({
          recordID: mizMainModel.recordID
        });

      if (responseModel?.selectedList?.length) {

        mizMainModel = responseModel.selectedList[0];

        modalTitle = 'ویرایش ' + (mizMainModel?.mizName ?? '');
      }

    }
    else {

      if (!mizMainModel) {
        mizMainModel = this.getDefaultModel();
      }
    }

    this.entityShowManagmentService.showTabOrModal({
      isShowInTab: isShowInTab,
      title: modalTitle,
      componentName: 'miz-form',
      parentList: parentList,
      mainModel: mizMainModel ?? this.getDefaultModel()
    });

  }



  async showList(
    mizMainModel: MizMainModel | null,
    parentList: any,
    isShowInTab: boolean = true
  ) {

    let modalTitle = 'لیست میز';

    if (mizMainModel?.recordID) {

      const responseModel: ResponseModel | null =
        await this.getMizList({
          recordID: mizMainModel.recordID
        });

      if (responseModel?.selectedList?.length) {

        mizMainModel = responseModel.selectedList[0];

        modalTitle += ' برای ' + (mizMainModel?.mizName ?? '');
      }

    }
    else {

      if (!mizMainModel) {
        mizMainModel = this.getDefaultModel();
      }
    }

    this.entityShowManagmentService.showTabOrModal({
      isShowInTab: isShowInTab,
      title: modalTitle,
      componentName: 'miz-list',
      parentList: parentList,
      mainModel: mizMainModel ?? this.getDefaultModel()
    });

  }

  /**
   * دریافت لیست میز ها
   */

  getMizList(mizMainModel: Partial<MizMainModel>) {

    return this.sfnServerPortService.post(
      'api/aOTTest/miz/ListMiz',
      mizMainModel
    );
  }

  /**
   * حذف میز
   */

  deleteMiz(recordID: string | null) {

    return this.sfnServerPortService.post(
      'api/aOTTest/miz/DeleteMiz',
      { recordID: recordID }
    );
  }

  /**
   * بروزرسانی میز
   */

  updateMiz(mizMainModel: Partial<MizMainModel>) {

    let req: ResponseModel = this.validateModel(mizMainModel);

    if (req.resultTypeCode != 0) return req;

    return this.sfnServerPortService.post(
      'api/aOTTest/miz/UpdateMiz',
      mizMainModel
    );
  }

  /**
   * درج میز جدید
   */

  insertMiz(mizMainModel: Partial<MizMainModel>) {

    let req: ResponseModel = this.validateModel(mizMainModel);

    if (req.resultTypeCode != 0) return req;

    return this.sfnServerPortService.post(
      'api/aOTTest/miz/InsertMiz',
      mizMainModel
    );
  }

  /**
   * مدل پیش‌فرض
   */

  getDefaultModel(): MizMainModel {
    const mizMainModel = new MizMainModel();

    mizMainModel.isActive = true;

    return mizMainModel;
  }

  /**
   * اعتبارسنجی مدل
   */

  validateModel(mainModel: Partial<MizMainModel>): ResponseModel {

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
