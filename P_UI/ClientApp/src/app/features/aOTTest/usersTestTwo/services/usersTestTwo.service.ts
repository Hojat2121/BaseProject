import { Injectable } from '@angular/core';
import { UsersTestTwoMainModel } from '../models/usersTestTwo-main-model';
import { EntityShowManagmentService } from '../../../../shared/components/sfn-tab-container/sfn-entity-show-managment-service';
import { SfnServerPortService } from '../../../../shared/public-service';
import { MdlEntityAppend, ResponseModel } from '../../../../shared/public-models';

@Injectable({
  providedIn: 'root'
})
export class UsersTestTwoService {

  constructor(
    private sfnServerPortService: SfnServerPortService,
    private entityShowManagmentService: EntityShowManagmentService,
  ) { }

  
insertByAppendUsers(appendModel: MdlEntityAppend) {
  return this.sfnServerPortService.post(
    'api/aOTTest/usersTestTwo/InsertByAppendusers',
    appendModel
  );
}

insertByAppendTestTwo(appendModel: MdlEntityAppend) {
  return this.sfnServerPortService.post(
    'api/aOTTest/usersTestTwo/InsertByAppendtestTwo',
    appendModel
  );
}


deleteByDisAppend(disAppendModel: MdlEntityAppend) {
  return this.sfnServerPortService.post(
    'api/aOTTest/usersTestTwo/DeleteByDisAppend',
    disAppendModel
  );
}


async showListAppendUsers(
  usersTestTwoMainModel: UsersTestTwoMainModel | null,
  parentList: any,
  isShowInTab: boolean = true
) {
  debugger;
  this.entityShowManagmentService.showTabOrModal({
    isShowInTab: isShowInTab,
    title: 'کاربران' + ' منتصب به ' + (usersTestTwoMainModel?.usersTestTwoName ?? ''),
    componentName: 'usersTestTwo-list-append-users',
    parentList: parentList,
    mainModel: usersTestTwoMainModel ?? this.getDefaultModel()
  });

}


async showListAppendTestTwo(
  usersTestTwoMainModel: UsersTestTwoMainModel | null,
  parentList: any,
  isShowInTab: boolean = true
) {
  debugger;
  this.entityShowManagmentService.showTabOrModal({
    isShowInTab: isShowInTab,
    title: 'تست دوم' + ' منتصب به ' + (usersTestTwoMainModel?.usersTestTwoName ?? ''),
    componentName: 'usersTestTwo-list-append-testTwo',
    parentList: parentList,
    mainModel: usersTestTwoMainModel ?? this.getDefaultModel()
  });

}


  public listUrl = 'api/aOTTest/usersTestTwo/ListUsersTestTwo';
  public comboBoxListUrl = 'api/aOTTest/usersTestTwo/ListUsersTestTwoForComboBox';

  getViewReportTokenForFormList(usersTestTwoMainModel: UsersTestTwoMainModel) {
    return this.sfnServerPortService.post(
      'api/aOTTest/usersTestTwo/ViewReportList',
      usersTestTwoMainModel
    );
  }

  /**
   * نمایش فرم ارتباط کاربران و تست دوم
   */

  async showForm(
    usersTestTwoMainModel: UsersTestTwoMainModel | null,
    parentList: any,
    isShowInTab: boolean = true
  ) {

    let modalTitle = 'ارتباط کاربران و تست دوم جدید';

    if (usersTestTwoMainModel?.recordID) {

      const responseModel: ResponseModel | null =
        await this.getUsersTestTwoList({
          recordID: usersTestTwoMainModel.recordID
        });

      if (responseModel?.selectedList?.length) {

        usersTestTwoMainModel =
          responseModel.selectedList[0];

        modalTitle = 'ویرایش ' +
          (usersTestTwoMainModel?.usersTestTwoName ?? '');

      }

    }
    else {

      if (!usersTestTwoMainModel) {
        usersTestTwoMainModel = this.getDefaultModel();
      }

    }

    this.entityShowManagmentService.showTabOrModal({
      isShowInTab: isShowInTab,
      title: modalTitle,
      componentName: 'usersTestTwo-form',
      parentList: parentList,
      mainModel: usersTestTwoMainModel ?? this.getDefaultModel()
    });

  }

 /**
   * نمایش لیست ارتباط کاربران و تست دوم
   */

  async showList(
    usersTestTwoMainModel: UsersTestTwoMainModel | null,
    parentList: any,
    isShowInTab: boolean = true
  ) {

    let modalTitle = 'ارتباط کاربران و تست دوم لیست';

    if (usersTestTwoMainModel?.recordID) {

      const responseModel: ResponseModel | null =
        await this.getUsersTestTwoList({
          recordID: usersTestTwoMainModel.recordID
        });

      if (responseModel?.selectedList?.length) {

        usersTestTwoMainModel =
          responseModel.selectedList[0];

        modalTitle = ' های ' +
          (usersTestTwoMainModel?.usersTestTwoName ?? '');

      }

    }
    else {

      if (!usersTestTwoMainModel) {
        usersTestTwoMainModel = this.getDefaultModel();
      }

    }

    this.entityShowManagmentService.showTabOrModal({
      isShowInTab: isShowInTab,
      title: modalTitle,
      componentName: 'usersTestTwo-list',
      parentList: parentList,
      mainModel: usersTestTwoMainModel ?? this.getDefaultModel()
    });

  }

  /**
   * دریافت لیست ارتباط کاربران و تست دوم ها
   */

  getUsersTestTwoList(usersTestTwoMainModel: Partial<UsersTestTwoMainModel>) {

    return this.sfnServerPortService.post(
      'api/aOTTest/usersTestTwo/ListUsersTestTwo',
      usersTestTwoMainModel
    );
  }

  /**
   * حذف ارتباط کاربران و تست دوم
   */

  deleteUsersTestTwo(recordID: string | null) {

    return this.sfnServerPortService.post(
      'api/aOTTest/usersTestTwo/DeleteUsersTestTwo',
      { recordID: recordID }
    );
  }

  /**
   * بروزرسانی ارتباط کاربران و تست دوم
   */

  updateUsersTestTwo(usersTestTwoMainModel: Partial<UsersTestTwoMainModel>) {

    let req: ResponseModel =
      this.validateModel(usersTestTwoMainModel);

    if (req.resultTypeCode != 0) return req;

    return this.sfnServerPortService.post(
      'api/aOTTest/usersTestTwo/UpdateUsersTestTwo',
      usersTestTwoMainModel
    );
  }

  /**
   * درج ارتباط کاربران و تست دوم جدید
   */

  insertUsersTestTwo(usersTestTwoMainModel: Partial<UsersTestTwoMainModel>) {

    let req: ResponseModel =
      this.validateModel(usersTestTwoMainModel);

    if (req.resultTypeCode != 0) return req;

    return this.sfnServerPortService.post(
      'api/aOTTest/usersTestTwo/InsertUsersTestTwo',
      usersTestTwoMainModel
    );
  }

  /**
   * مدل پیش‌فرض
   */

  getDefaultModel(): UsersTestTwoMainModel {

    const usersTestTwoMainModel = new UsersTestTwoMainModel();

    usersTestTwoMainModel.isActive = true;

    return usersTestTwoMainModel;
  }

  /**
   * اعتبارسنجی مدل
   */

  validateModel(mainModel: Partial<UsersTestTwoMainModel>): ResponseModel {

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