import { Injectable } from '@angular/core';
import { RoleUsersMainModel } from '../models';
import { EntityShowManagmentService } from '../../../../shared/components/sfn-tab-container/sfn-entity-show-managment-service';
import { SfnServerPortService, SfnToolsService } from '../../../../shared/public-service';
import { ResponseModel } from '../../../../shared/public-models';

@Injectable({
  providedIn: 'root'
})
export class RoleUsersService {
  constructor(
    private sfnServerPortService: SfnServerPortService,
    private entityShowManagmentService: EntityShowManagmentService,
    private sfnToolsService: SfnToolsService,
  ) { }

  public listUrl = 'api/security/roleUsers/ListRoleUsers';
  public comboBoxListUrl = 'api/security/roleUsers/ListRoleUsersForComboBox';


  getViewReportTokenForFormList(roleUsersMainModel: RoleUsersMainModel) {
    return this.sfnServerPortService.post('api/security/roleUsers/ViewReportList', roleUsersMainModel);
  }

  /**
   * نمایش فرم انتصاب
   */
  showForm(roleUsersMainModel: RoleUsersMainModel | null, parentList: any, isShowInTab: boolean = true) {
    let modalTitle = 'انتصاب جدید';
    if (roleUsersMainModel != null && roleUsersMainModel?.recordID) {
      this.getRoleUsersList({ recordID: roleUsersMainModel.recordID })
        .then((responseModel: ResponseModel | null) => {
          if (responseModel?.selectedList?.length) {
            roleUsersMainModel = responseModel.selectedList[0];
            modalTitle = 'ویرایش ' + (roleUsersMainModel?.roleUsersName ?? '');
          }

          this.entityShowManagmentService.showTabOrModal({
            isShowInTab: isShowInTab,
            title: modalTitle,
            componentName: 'roleUsers-form',
            parentList: parentList,
            mainModel: roleUsersMainModel ?? this.getDefaultModel()
          });
        });
    } else {
      // همیشه مدل پیش‌فرض داشته باشیم
      if (!roleUsersMainModel) {
        roleUsersMainModel = this.getDefaultModel();
      }
      this.entityShowManagmentService.showTabOrModal({
        isShowInTab: isShowInTab,
        title: modalTitle,
        componentName: 'roleUsers-form',
        parentList: parentList,
        mainModel: roleUsersMainModel ?? this.getDefaultModel()
      });
    }
  }

  
  showListAppendUsers(roleUsersMainModel: RoleUsersMainModel | null, title: string, isShowInTab: boolean = true) {
    this.entityShowManagmentService.showTabOrModal({
      isShowInTab: isShowInTab,
      title: title,
      componentName: 'roleUsers-append-users',
      parentList: null,
      mainModel: roleUsersMainModel
    });
  }
  /**
   * دریافت لیست انتصاب‌ها
   */
  getRoleUsersList(roleUsersMainModel: Partial<RoleUsersMainModel>) {
    return this.sfnServerPortService.post(
      'api/security/RoleUsers/ListRoleUsers',
      roleUsersMainModel
    );
  }


  /**
   * حذف انتصاب
   */
  deleteRoleUsers(recordID: string | null) {
    return this.sfnServerPortService.post(
      'api/security/RoleUsers/DeleteRoleUsers',
      { recordID: recordID }
    )
  }

  /**
   * بروزرسانی انتصاب
   */
  updateRoleUsers(roleUsersMainModel: Partial<RoleUsersMainModel>) {
    return this.sfnServerPortService.post(
      'api/security/RoleUsers/UpdateRoleUsers',
      roleUsersMainModel
    );
  }

  /**
   * درج انتصاب جدید
   */
  insertRoleUsers(roleUsersMainModel: Partial<RoleUsersMainModel>) {
    return this.sfnServerPortService.post(
      'api/security/RoleUsers/InsertRoleUsers',
      roleUsersMainModel
    );
  }

  /**
   * مدل پیش‌فرض
   */
  getDefaultModel(): RoleUsersMainModel {
    const roleUsersMainModel = new RoleUsersMainModel();
    roleUsersMainModel.isActive = true;
    return roleUsersMainModel;
  }

  /**
   * اعتبارسنجی مدل
   */
  validateModel(mainModel: Partial<RoleUsersMainModel>): ResponseModel {
    const responseModel = new ResponseModel();
    responseModel.resultMessageList.push('عملیات باموفقیت انجام گردید.');
    responseModel.resultTypeCode = 0;

    if (!mainModel.roleUsersName) {
      responseModel.resultMessageList.push('لطفا نام انتصاب را وارد نمایید.');
      responseModel.resultTypeCode = -40;
    }

    // اینجا می‌تونی اعتبارسنجی insert/update رو اضافه کنی

    if (responseModel.resultTypeCode !== 0) {
      responseModel.resultMessageList[0] = 'عملیات انجام نگرفت';
    }

    return responseModel;
  }
}
