import { Injectable } from '@angular/core';
import { RoleMainModel } from '../models';
import { EntityShowManagmentService } from '../../../../shared/components/sfn-tab-container/sfn-entity-show-managment-service';
import { SfnServerPortService, SfnToolsService } from '../../../../shared/public-service';
import { ResponseModel } from '../../../../shared/public-models';

@Injectable({
  providedIn: 'root'
})
export class RoleService {
  constructor(
    private sfnServerPortService: SfnServerPortService,
    private entityShowManagmentService: EntityShowManagmentService,
    private sfnToolsService: SfnToolsService,
  ) { }

  public listUrl = 'api/security/role/ListRole';
  public comboBoxListUrl = 'api/security/role/ListRoleForComboBox';


  getViewReportTokenForFormList(roleMainModel: RoleMainModel) {
    return this.sfnServerPortService.post('api/security/role/ViewReportList', roleMainModel);
  }

  /**
   * نمایش فرم گروه کاربر
   */
  showForm(roleMainModel: RoleMainModel | null, parentList: any, isShowInTab: boolean = true) {
    let modalTitle = 'گروه کاربر جدید';
    if (roleMainModel != null && roleMainModel?.recordID) {
      this.getRoleList({ recordID: roleMainModel.recordID })
        .then((responseModel: ResponseModel | null) => {
          if (responseModel?.selectedList?.length) {
            roleMainModel = responseModel.selectedList[0];
            modalTitle = 'ویرایش ' + (roleMainModel?.roleName ?? '');
          }

          this.entityShowManagmentService.showTabOrModal({
            isShowInTab: isShowInTab,
            title: modalTitle,
            componentName: 'role-form',
            parentList: parentList,
            mainModel: roleMainModel ?? this.getDefaultModel()
          });
        });
    } else {
      // همیشه مدل پیش‌فرض داشته باشیم
      if (!roleMainModel) {
        roleMainModel = this.getDefaultModel();
      }
      this.entityShowManagmentService.showTabOrModal({
        isShowInTab: isShowInTab,
        title: modalTitle,
        componentName: 'role-form',
        parentList: parentList,
        mainModel: roleMainModel ?? this.getDefaultModel()
      });
    }
  }



  /**
   * دریافت لیست گروه کاربر‌ها
   */
  getRoleList(roleMainModel: Partial<RoleMainModel>) {
    return this.sfnServerPortService.post(
      'api/security/Role/ListRole',
      roleMainModel
    );
  }


  /**
   * حذف گروه کاربر
   */
  deleteRole(recordID: string | null) {
    return this.sfnServerPortService.post(
      'api/security/Role/DeleteRole',
      { recordID: recordID }
    )
  }

  /**
   * بروزرسانی گروه کاربر
   */
  updateRole(roleMainModel: Partial<RoleMainModel>) {
    return this.sfnServerPortService.post(
      'api/security/Role/UpdateRole',
      roleMainModel
    );
  }

  /**
   * درج گروه کاربر جدید
   */
  insertRole(roleMainModel: Partial<RoleMainModel>) {
    return this.sfnServerPortService.post(
      'api/security/Role/InsertRole',
      roleMainModel
    );
  }

  /**
   * مدل پیش‌فرض
   */
  getDefaultModel(): RoleMainModel {
    const roleMainModel = new RoleMainModel();
    roleMainModel.isActive = true;
    return roleMainModel;
  }

  /**
   * اعتبارسنجی مدل
   */
  validateModel(mainModel: Partial<RoleMainModel>): ResponseModel {
    const responseModel = new ResponseModel();
    responseModel.resultMessageList.push('عملیات باموفقیت انجام گردید.');
    responseModel.resultTypeCode = 0;

    if (!mainModel.roleName) {
      responseModel.resultMessageList.push('لطفا نام گروه کاربر را وارد نمایید.');
      responseModel.resultTypeCode = -40;
    }

    // اینجا می‌تونی اعتبارسنجی insert/update رو اضافه کنی

    if (responseModel.resultTypeCode !== 0) {
      responseModel.resultMessageList[0] = 'عملیات انجام نگرفت';
    }

    return responseModel;
  }
}
