import { Injectable } from '@angular/core';
import { AnbarMainModel } from '../models/anbar-main-model';
import { EntityShowManagmentService } from '../../../../shared/components/sfn-tab-container/sfn-entity-show-managment-service';
import { SfnServerPortService } from '../../../../shared/public-service';
import { ResponseModel } from '../../../../shared/public-models';

@Injectable({
  providedIn: 'root'
})
export class AnbarService {

  constructor(
    private sfnServerPortService: SfnServerPortService,
    private entityShowManagmentService: EntityShowManagmentService,
  ) { }

  

  public listUrl = 'api/aOTTest/anbar/ListAnbar';
  public comboBoxListUrl = 'api/aOTTest/anbar/ListAnbarForComboBox';

  getViewReportTokenForFormList(anbarMainModel: AnbarMainModel) {
    return this.sfnServerPortService.post(
      'api/aOTTest/anbar/ViewReportList',
      anbarMainModel
    );
  }

  /**
   * نمایش فرم انبار
   */

  async showForm(
    anbarMainModel: AnbarMainModel | null,
    parentList: any,
    isShowInTab: boolean = true
  ) {

    let modalTitle = 'انبار جدید';

    if (anbarMainModel?.recordID) {

      const responseModel: ResponseModel | null =
        await this.getAnbarList({
          recordID: anbarMainModel.recordID
        });

      if (responseModel?.selectedList?.length) {

        anbarMainModel =
          responseModel.selectedList[0];

        modalTitle = 'ویرایش ' +
          (anbarMainModel?.anbarName ?? '');

      }

    }
    else {

      if (!anbarMainModel) {
        anbarMainModel = this.getDefaultModel();
      }

    }

    this.entityShowManagmentService.showTabOrModal({
      isShowInTab: isShowInTab,
      title: modalTitle,
      componentName: 'anbar-form',
      parentList: parentList,
      mainModel: anbarMainModel ?? this.getDefaultModel()
    });

  }

 /**
   * نمایش لیست انبار
   */

  async showList(
    anbarMainModel: AnbarMainModel | null,
    parentList: any,
    isShowInTab: boolean = true
  ) {

    let modalTitle = 'انبار لیست';

    if (anbarMainModel?.recordID) {

      const responseModel: ResponseModel | null =
        await this.getAnbarList({
          recordID: anbarMainModel.recordID
        });

      if (responseModel?.selectedList?.length) {

        anbarMainModel =
          responseModel.selectedList[0];

        modalTitle = ' های ' +
          (anbarMainModel?.anbarName ?? '');

      }

    }
    else {

      if (!anbarMainModel) {
        anbarMainModel = this.getDefaultModel();
      }

    }

    this.entityShowManagmentService.showTabOrModal({
      isShowInTab: isShowInTab,
      title: modalTitle,
      componentName: 'anbar-list',
      parentList: parentList,
      mainModel: anbarMainModel ?? this.getDefaultModel()
    });

  }

  /**
   * دریافت لیست انبار ها
   */

  getAnbarList(anbarMainModel: Partial<AnbarMainModel>) {

    return this.sfnServerPortService.post(
      'api/aOTTest/anbar/ListAnbar',
      anbarMainModel
    );
  }

  /**
   * حذف انبار
   */

  deleteAnbar(recordID: string | null) {

    return this.sfnServerPortService.post(
      'api/aOTTest/anbar/DeleteAnbar',
      { recordID: recordID }
    );
  }

  /**
   * بروزرسانی انبار
   */

  updateAnbar(anbarMainModel: Partial<AnbarMainModel>) {

    let req: ResponseModel =
      this.validateModel(anbarMainModel);

    if (req.resultTypeCode != 0) return req;

    return this.sfnServerPortService.post(
      'api/aOTTest/anbar/UpdateAnbar',
      anbarMainModel
    );
  }

  /**
   * درج انبار جدید
   */

  insertAnbar(anbarMainModel: Partial<AnbarMainModel>) {

    let req: ResponseModel =
      this.validateModel(anbarMainModel);

    if (req.resultTypeCode != 0) return req;

    return this.sfnServerPortService.post(
      'api/aOTTest/anbar/InsertAnbar',
      anbarMainModel
    );
  }

  /**
   * مدل پیش‌فرض
   */

  getDefaultModel(): AnbarMainModel {

    const anbarMainModel = new AnbarMainModel();

    anbarMainModel.isActive = true;

    return anbarMainModel;
  }

  /**
   * اعتبارسنجی مدل
   */

  validateModel(mainModel: Partial<AnbarMainModel>): ResponseModel {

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