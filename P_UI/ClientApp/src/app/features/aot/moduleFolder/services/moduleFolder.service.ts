import { Injectable } from '@angular/core';
import { ModuleFolderMainModel } from '../models/moduleFolder-main-model';
import { EntityShowManagmentService } from '../../../../shared/components/sfn-tab-container/sfn-entity-show-managment-service';
import { SfnServerPortService } from '../../../../shared/public-service';
import { ResponseModel } from '../../../../shared/public-models';

@Injectable({
  providedIn: 'root'
})
export class ModuleFolderService {

  constructor(
    private sfnServerPortService: SfnServerPortService,
    private entityShowManagmentService: EntityShowManagmentService,
  ) { }

  public listUrl = 'api/aot/moduleFolder/ListModuleFolder';
  public comboBoxListUrl = 'api/aot/moduleFolder/ListModuleFolderForComboBox';

  getViewReportTokenForFormList(moduleFolderMainModel: ModuleFolderMainModel) {
    return this.sfnServerPortService.post(
      'api/aot/moduleFolder/ViewReportList',
      moduleFolderMainModel
    );
  }

  /**
   * نمایش فرم ماژول های دسته بندی
   */

  async showForm(
    moduleFolderMainModel: ModuleFolderMainModel | null,
    parentList: any,
    isShowInTab: boolean = true
  ) {

    let modalTitle = 'ماژول های دسته بندی جدید';

    if (moduleFolderMainModel?.recordID) {

      const responseModel: ResponseModel | null =
        await this.getModuleFolderList({
          recordID: moduleFolderMainModel.recordID
        });

      if (responseModel?.selectedList?.length) {

        moduleFolderMainModel = responseModel.selectedList[0];

        modalTitle = 'ویرایش ' + (moduleFolderMainModel?.moduleFolderName ?? '');
      }

    }
    else {

      if (!moduleFolderMainModel) {
        moduleFolderMainModel = this.getDefaultModel();
      }
    }

    this.entityShowManagmentService.showTabOrModal({
      isShowInTab: isShowInTab,
      title: modalTitle,
      componentName: 'moduleFolder-form',
      parentList: parentList,
      mainModel: moduleFolderMainModel ?? this.getDefaultModel()
    });

  }

  /**
   * دریافت لیست ماژول های دسته بندی ها
   */

  getModuleFolderList(moduleFolderMainModel: Partial<ModuleFolderMainModel>) {

    return this.sfnServerPortService.post(
      'api/aot/moduleFolder/ListModuleFolder',
      moduleFolderMainModel
    );
  }

  /**
   * حذف ماژول های دسته بندی
   */

  deleteModuleFolder(recordID: string | null) {

    return this.sfnServerPortService.post(
      'api/aot/moduleFolder/DeleteModuleFolder',
      { recordID: recordID }
    );
  }

  /**
   * بروزرسانی ماژول های دسته بندی
   */

  updateModuleFolder(moduleFolderMainModel: Partial<ModuleFolderMainModel>) {

    let req: ResponseModel = this.validateModel(moduleFolderMainModel);

    if (req.resultTypeCode != 0) return req;

    return this.sfnServerPortService.post(
      'api/aot/moduleFolder/UpdateModuleFolder',
      moduleFolderMainModel
    );
  }

  /**
   * درج ماژول های دسته بندی جدید
   */

  insertModuleFolder(moduleFolderMainModel: Partial<ModuleFolderMainModel>) {

    let req: ResponseModel = this.validateModel(moduleFolderMainModel);

    if (req.resultTypeCode != 0) return req;

    return this.sfnServerPortService.post(
      'api/aot/moduleFolder/InsertModuleFolder',
      moduleFolderMainModel
    );
  }

  /**
   * مدل پیش‌فرض
   */

  getDefaultModel(): ModuleFolderMainModel {
    const moduleFolderMainModel = new ModuleFolderMainModel();

    moduleFolderMainModel.isActive = true;

    return moduleFolderMainModel;
  }

  /**
   * اعتبارسنجی مدل
   */

  validateModel(mainModel: Partial<ModuleFolderMainModel>): ResponseModel {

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
