import { Injectable } from '@angular/core';
import { UsersMainModel } from '../models';
import { EntityShowManagmentService } from '../../../../shared/components/sfn-tab-container/sfn-entity-show-managment-service';
import { SfnServerPortService } from '../../../../shared/public-service';
import { ResponseModel } from '../../../../shared/public-models';

@Injectable({
  providedIn: 'root'
})
export class UsersService {
  constructor(
    private sfnServerPortService: SfnServerPortService,
    private entityShowManagmentService: EntityShowManagmentService,
  ) { }

  public listUrl = 'api/security/users/ListUsers';
  public comboBoxListUrl = 'api/security/users/ListUsersForComboBox';


  getViewReportTokenForFormList(usersMainModel: UsersMainModel) {
    return this.sfnServerPortService.post('api/security/users/ViewReportList', usersMainModel);
  }

  /**
   * نمایش فرم اطلاعات عمومی
   */
  showForm(usersMainModel: UsersMainModel | null, parentList: any, isShowInTab: boolean = true) {
    let modalTitle = 'اطلاعات عمومی جدید';
    if (usersMainModel != null && usersMainModel?.recordID) {
      this.getUsersList({ recordID: usersMainModel.recordID })
        .then((responseModel: ResponseModel | null) => {
          if (responseModel?.selectedList?.length) {
            usersMainModel = responseModel.selectedList[0];
            modalTitle = 'ویرایش ' + (usersMainModel?.usersName ?? '');
          }

          this.entityShowManagmentService.showTabOrModal({
            isShowInTab: isShowInTab,
            title: modalTitle,
            componentName: 'users-form',
            parentList: parentList,
            mainModel: usersMainModel ?? this.getDefaultModel()
          });
        });
    } else {
      // همیشه مدل پیش‌فرض داشته باشیم
      if (!usersMainModel) {
        usersMainModel = this.getDefaultModel();
      }
      this.entityShowManagmentService.showTabOrModal({
        isShowInTab: isShowInTab,
        title: modalTitle,
        componentName: 'users-form',
        parentList: parentList,
        mainModel: usersMainModel ?? this.getDefaultModel()
      });
    }
  }

  showList(usersMainModel: UsersMainModel | null, title: string, isShowInTab: boolean = true) {
    this.entityShowManagmentService.showTabOrModal({
      isShowInTab: isShowInTab,
      title: title,
      componentName: 'users-list',
      parentList: null,
      mainModel: usersMainModel
    });
  }

  /**
   * دریافت لیست اطلاعات عمومی‌ها
   */
  getUsersList(usersMainModel: Partial<UsersMainModel>) {
    return this.sfnServerPortService.post(
      'api/security/Users/ListUsers',
      usersMainModel
    );
  }

  /**
   * حذف اطلاعات عمومی
   */
  deleteUsers(recordID: string | null) {
    return this.sfnServerPortService.post(
      'api/security/Users/DeleteUsers',
      { recordID: recordID }
    )
  }

  /**
   * بروزرسانی اطلاعات عمومی
   */
  updateUsers(usersMainModel: Partial<UsersMainModel>) {
    return this.sfnServerPortService.post(
      'api/security/Users/UpdateUsers',
      usersMainModel
    );
  }

  /**
   * درج اطلاعات عمومی جدید
   */
  insertUsers(usersMainModel: Partial<UsersMainModel>) {
    return this.sfnServerPortService.post(
      'api/security/Users/InsertUsers',
      usersMainModel
    );
  }

  /**
   * مدل پیش‌فرض
   */
  getDefaultModel(): UsersMainModel {
    const usersMainModel = new UsersMainModel();
    usersMainModel.isActive = true;
    return usersMainModel;
  }

  /**
   * اعتبارسنجی مدل
   */
  validateModel(mainModel: Partial<UsersMainModel>): ResponseModel {
    const responseModel = new ResponseModel();
    responseModel.resultMessageList.push('عملیات باموفقیت انجام گردید.');
    responseModel.resultTypeCode = 0;

    if (!mainModel.usersName) {
      responseModel.resultMessageList.push('لطفا نام اطلاعات عمومی را وارد نمایید.');
      responseModel.resultTypeCode = -40;
    }

    // اینجا می‌تونی اعتبارسنجی insert/update رو اضافه کنی

    if (responseModel.resultTypeCode !== 0) {
      responseModel.resultMessageList[0] = 'عملیات انجام نگرفت';
    }

    return responseModel;
  }
}
