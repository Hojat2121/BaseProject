import { Injectable } from '@angular/core';
import { ResponseModel } from 'src/app/shared/public-models';
import { SfnServerPortService } from 'src/app/shared/public-service';
import { SubSystemMainModel } from '../models';
import { EntityShowManagmentService } from '../../../../shared/components/sfn-tab-container/sfn-entity-show-managment-service';

@Injectable({
  providedIn: 'root'
})
export class SubSystemService {
  constructor(
    private sfnServerPortService: SfnServerPortService,
    private entityShowManagmentService: EntityShowManagmentService,
  ) { }

  public listUrl = 'api/security/subSystem/ListSubSystem';
  public comboBoxListUrl = 'api/security/subSystem/ListSubSystemForComboBox';
  /**
   * نمایش فرم زیرسیستم
   */
  showForm(subSystemMainModel: SubSystemMainModel, parentList: any, isShowInTab: boolean = true) {
    let modalTitle = 'زیرسیستم جدید';
    if (subSystemMainModel?.recordID) {
      this.getSubSystemList({ recordID: subSystemMainModel.recordID })
        .then((responseModel: ResponseModel | null) => {
          if (responseModel?.selectedList?.length) {
            subSystemMainModel = responseModel.selectedList[0];
            modalTitle = 'ویرایش زیرسیستم ' + (subSystemMainModel?.subSystemName ?? '');
          }

          this.entityShowManagmentService.showTabOrModal({
            isShowInTab: isShowInTab,
            title: modalTitle,
            componentName: 'sub-system-form',
            mainModel:  subSystemMainModel ?? this.getDefaultModel() 
          });
        });
    } else {
      // همیشه مدل پیش‌فرض داشته باشیم
      if (!subSystemMainModel) {
        subSystemMainModel = this.getDefaultModel();
      }
      this.entityShowManagmentService.showTabOrModal({
        isShowInTab: isShowInTab,
        title: modalTitle,
        componentName: 'sub-system-form',
        mainModel: subSystemMainModel ?? this.getDefaultModel()
      });
    }
  }



  /**
   * دریافت لیست زیرسیستم‌ها
   */
  getSubSystemList(subSystemMainModel: Partial<SubSystemMainModel>) {
    return this.sfnServerPortService.post(
      'api/security/SubSystem/ListSubSystem',
      subSystemMainModel
    );
  }

  /**
   * حذف زیرسیستم
   */
  deleteSubSystem(recordID: string | null) {
    return this.sfnServerPortService.post(
      'api/security/SubSystem/DeleteSubSystem',
      { recordID: recordID }
    );
  }

  /**
   * بروزرسانی زیرسیستم
   */
  updateSubSystem(subSystemMainModel: Partial<SubSystemMainModel>) {
    return this.sfnServerPortService.post(
      'api/security/SubSystem/UpdateSubSystem',
      subSystemMainModel
    );
  }

  /**
   * درج زیرسیستم جدید
   */
  insertSubSystem(subSystemMainModel: Partial<SubSystemMainModel>) {
    return this.sfnServerPortService.post(
      'api/security/SubSystem/InsertSubSystem',
      subSystemMainModel
    );
  }

  /**
   * مدل پیش‌فرض
   */
  getDefaultModel(): SubSystemMainModel {
    const subSystemMainModel = new SubSystemMainModel();
    subSystemMainModel.isActive = true;
    return subSystemMainModel;
  }

  /**
   * اعتبارسنجی مدل
   */
  validateModel(mainModel: Partial<SubSystemMainModel>): ResponseModel {
    const responseModel = new ResponseModel();
    responseModel.resultMessageList.push('عملیات باموفقیت انجام گردید.');
    responseModel.resultTypeCode = 0;

    if (!mainModel.subSystemName) {
      responseModel.resultMessageList.push('لطفا نام زیرسیستم را وارد نمایید.');
      responseModel.resultTypeCode = -40;
    }

    // اینجا می‌تونی اعتبارسنجی insert/update رو اضافه کنی

    if (responseModel.resultTypeCode !== 0) {
      responseModel.resultMessageList[0] = 'عملیات انجام نگرفت';
    }

    return responseModel;
  }
}
