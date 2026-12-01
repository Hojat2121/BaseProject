import { Injectable } from '@angular/core';
import { AnbarKalaMainModel } from '../models/anbarKala-main-model';
import { EntityShowManagmentService } from '../../../../shared/components/sfn-tab-container/sfn-entity-show-managment-service';
import { SfnServerPortService } from '../../../../shared/public-service';
import { MdlEntityAppend, ResponseModel } from '../../../../shared/public-models';

@Injectable({
  providedIn: 'root'
})
export class AnbarKalaService {

  constructor(
    private sfnServerPortService: SfnServerPortService,
    private entityShowManagmentService: EntityShowManagmentService,
  ) { }

  
insertByAppendAnbar(appendModel: MdlEntityAppend) {
  return this.sfnServerPortService.post(
    'api/aOTTest/anbarKala/InsertByAppendanbar',
    appendModel
  );
}

insertByAppendKala(appendModel: MdlEntityAppend) {
  return this.sfnServerPortService.post(
    'api/aOTTest/anbarKala/InsertByAppendkala',
    appendModel
  );
}


deleteByDisAppend(disAppendModel: MdlEntityAppend) {
  return this.sfnServerPortService.post(
    'api/aOTTest/anbarKala/DeleteByDisAppend',
    disAppendModel
  );
}


async showListAppendAnbar(
  anbarKalaMainModel: AnbarKalaMainModel | null,
  parentList: any,
  isShowInTab: boolean = true
) {
  debugger;
  this.entityShowManagmentService.showTabOrModal({
    isShowInTab: isShowInTab,
    title: 'انبار' + ' منتصب به ' + (anbarKalaMainModel?.anbarKalaName ?? ''),
    componentName: 'anbarKala-list-append-anbar',
    parentList: parentList,
    mainModel: anbarKalaMainModel ?? this.getDefaultModel()
  });

}


async showListAppendKala(
  anbarKalaMainModel: AnbarKalaMainModel | null,
  parentList: any,
  isShowInTab: boolean = true
) {
  debugger;
  this.entityShowManagmentService.showTabOrModal({
    isShowInTab: isShowInTab,
    title: 'کالا' + ' منتصب به ' + (anbarKalaMainModel?.anbarKalaName ?? ''),
    componentName: 'anbarKala-list-append-kala',
    parentList: parentList,
    mainModel: anbarKalaMainModel ?? this.getDefaultModel()
  });

}


  public listUrl = 'api/aOTTest/anbarKala/ListAnbarKala';
  public comboBoxListUrl = 'api/aOTTest/anbarKala/ListAnbarKalaForComboBox';

  getViewReportTokenForFormList(anbarKalaMainModel: AnbarKalaMainModel) {
    return this.sfnServerPortService.post(
      'api/aOTTest/anbarKala/ViewReportList',
      anbarKalaMainModel
    );
  }

  /**
   * نمایش فرم ارتباط انبار و کالا
   */

  async showForm(
    anbarKalaMainModel: AnbarKalaMainModel | null,
    parentList: any,
    isShowInTab: boolean = true
  ) {

    let modalTitle = 'ارتباط انبار و کالا جدید';

    if (anbarKalaMainModel?.recordID) {

      const responseModel: ResponseModel | null =
        await this.getAnbarKalaList({
          recordID: anbarKalaMainModel.recordID
        });

      if (responseModel?.selectedList?.length) {

        anbarKalaMainModel =
          responseModel.selectedList[0];

        modalTitle = 'ویرایش ' +
          (anbarKalaMainModel?.anbarKalaName ?? '');

      }

    }
    else {

      if (!anbarKalaMainModel) {
        anbarKalaMainModel = this.getDefaultModel();
      }

    }

    this.entityShowManagmentService.showTabOrModal({
      isShowInTab: isShowInTab,
      title: modalTitle,
      componentName: 'anbarKala-form',
      parentList: parentList,
      mainModel: anbarKalaMainModel ?? this.getDefaultModel()
    });

  }

 /**
   * نمایش لیست ارتباط انبار و کالا
   */

  async showList(
    anbarKalaMainModel: AnbarKalaMainModel | null,
    parentList: any,
    isShowInTab: boolean = true
  ) {

    let modalTitle = 'ارتباط انبار و کالا لیست';

    if (anbarKalaMainModel?.recordID) {

      const responseModel: ResponseModel | null =
        await this.getAnbarKalaList({
          recordID: anbarKalaMainModel.recordID
        });

      if (responseModel?.selectedList?.length) {

        anbarKalaMainModel =
          responseModel.selectedList[0];

        modalTitle = ' های ' +
          (anbarKalaMainModel?.anbarKalaName ?? '');

      }

    }
    else {

      if (!anbarKalaMainModel) {
        anbarKalaMainModel = this.getDefaultModel();
      }

    }

    this.entityShowManagmentService.showTabOrModal({
      isShowInTab: isShowInTab,
      title: modalTitle,
      componentName: 'anbarKala-list',
      parentList: parentList,
      mainModel: anbarKalaMainModel ?? this.getDefaultModel()
    });

  }

  /**
   * دریافت لیست ارتباط انبار و کالا ها
   */

  getAnbarKalaList(anbarKalaMainModel: Partial<AnbarKalaMainModel>) {

    return this.sfnServerPortService.post(
      'api/aOTTest/anbarKala/ListAnbarKala',
      anbarKalaMainModel
    );
  }

  /**
   * حذف ارتباط انبار و کالا
   */

  deleteAnbarKala(recordID: string | null) {

    return this.sfnServerPortService.post(
      'api/aOTTest/anbarKala/DeleteAnbarKala',
      { recordID: recordID }
    );
  }

  /**
   * بروزرسانی ارتباط انبار و کالا
   */

  updateAnbarKala(anbarKalaMainModel: Partial<AnbarKalaMainModel>) {

    let req: ResponseModel =
      this.validateModel(anbarKalaMainModel);

    if (req.resultTypeCode != 0) return req;

    return this.sfnServerPortService.post(
      'api/aOTTest/anbarKala/UpdateAnbarKala',
      anbarKalaMainModel
    );
  }

  /**
   * درج ارتباط انبار و کالا جدید
   */

  insertAnbarKala(anbarKalaMainModel: Partial<AnbarKalaMainModel>) {

    let req: ResponseModel =
      this.validateModel(anbarKalaMainModel);

    if (req.resultTypeCode != 0) return req;

    return this.sfnServerPortService.post(
      'api/aOTTest/anbarKala/InsertAnbarKala',
      anbarKalaMainModel
    );
  }

  /**
   * مدل پیش‌فرض
   */

  getDefaultModel(): AnbarKalaMainModel {

    const anbarKalaMainModel = new AnbarKalaMainModel();

    anbarKalaMainModel.isActive = true;

    return anbarKalaMainModel;
  }

  /**
   * اعتبارسنجی مدل
   */

  validateModel(mainModel: Partial<AnbarKalaMainModel>): ResponseModel {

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