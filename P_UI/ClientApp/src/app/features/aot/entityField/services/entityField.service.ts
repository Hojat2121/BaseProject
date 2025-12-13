import { Injectable } from '@angular/core';
import { EntityFieldMainModel } from '../models';
import { EntityShowManagmentService } from '../../../../shared/components/sfn-tab-container/sfn-entity-show-managment-service';
import { SfnServerPortService } from '../../../../shared/public-service';
import { ResponseModel } from '../../../../shared/public-models';

@Injectable({
  providedIn: 'root'
})
export class EntityFieldService {
  constructor(
    private sfnServerPortService: SfnServerPortService,
    private entityShowManagmentService: EntityShowManagmentService,
  ) { }

  public listUrl = 'api/aot/entityField/ListEntityField';
  public comboBoxListUrl = 'api/aot/entityField/ListEntityFieldForComboBox';


  getViewReportTokenForFormList(entityFieldMainModel: EntityFieldMainModel) {
    return this.sfnServerPortService.post('api/aot/entityField/ViewReportList', entityFieldMainModel);
  }

  /**
   * نمایش فرم فیلد
   */
  showForm(entityFieldMainModel: EntityFieldMainModel | null, parentList: any, isShowInTab: boolean = true) {
    let modalTitle = 'فیلد جدید';
    if (entityFieldMainModel != null && entityFieldMainModel?.recordID) {
      this.getEntityFieldList({ recordID: entityFieldMainModel.recordID })
        .then((responseModel: ResponseModel | null) => {
          if (responseModel?.selectedList?.length) {
            entityFieldMainModel = responseModel.selectedList[0];
            modalTitle = 'ویرایش ' + (entityFieldMainModel?.entityFieldName ?? '');
          }

          this.entityShowManagmentService.showTabOrModal({
            isShowInTab: isShowInTab,
            title: modalTitle,
            componentName: 'entityField-form',
            parentList: parentList,
            mainModel: entityFieldMainModel ?? this.getDefaultModel()
          });
        });
    } else {
      // همیشه مدل پیش‌فرض داشته باشیم
      if (!entityFieldMainModel) {
        entityFieldMainModel = this.getDefaultModel();
      }
      this.entityShowManagmentService.showTabOrModal({
        isShowInTab: isShowInTab,
        title: modalTitle,
        componentName: 'entityField-form',
        parentList: parentList,
        mainModel: entityFieldMainModel ?? this.getDefaultModel()
      });
    }
  }



  /**
   * دریافت لیست فیلد‌ها
   */
  getEntityFieldList(entityFieldMainModel: Partial<EntityFieldMainModel>) {
    return this.sfnServerPortService.post(
      'api/aot/EntityField/ListEntityField',
      entityFieldMainModel
    );
  }

  /**
   * حذف فیلد
   */
  deleteEntityField(recordID: string | null) {
    return this.sfnServerPortService.post(
      'api/aot/EntityField/DeleteEntityField',
      { recordID: recordID }
    )
  }

  /**
   * بروزرسانی فیلد
   */
  updateEntityField(entityFieldMainModel: Partial<EntityFieldMainModel>) {
    return this.sfnServerPortService.post(
      'api/aot/EntityField/UpdateEntityField',
      entityFieldMainModel
    );
  }

  /**
   * درج فیلد جدید
   */
  insertEntityField(entityFieldMainModel: Partial<EntityFieldMainModel>) {
    return this.sfnServerPortService.post(
      'api/aot/EntityField/InsertEntityField',
      entityFieldMainModel
    );
  }

  /**
   * مدل پیش‌فرض
   */
  getDefaultModel(): EntityFieldMainModel {
    const entityFieldMainModel = new EntityFieldMainModel();
    entityFieldMainModel.isActive = true;
    return entityFieldMainModel;
  }

  /**
   * اعتبارسنجی مدل
   */
  validateModel(mainModel: Partial<EntityFieldMainModel>): ResponseModel {
    const responseModel = new ResponseModel();
    responseModel.resultMessageList.push('عملیات باموفقیت انجام گردید.');
    responseModel.resultTypeCode = 0;

    if (!mainModel.entityFieldName) {
      responseModel.resultMessageList.push('لطفا نام فیلد را وارد نمایید.');
      responseModel.resultTypeCode = -40;
    }

    // اینجا می‌تونی اعتبارسنجی insert/update رو اضافه کنی

    if (responseModel.resultTypeCode !== 0) {
      responseModel.resultMessageList[0] = 'عملیات انجام نگرفت';
    }

    return responseModel;
  }
}
