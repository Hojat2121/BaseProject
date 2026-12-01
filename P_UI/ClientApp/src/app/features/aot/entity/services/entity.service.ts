import { Injectable } from '@angular/core';
  //import { ResponseModel } from 'src/app/shared/public-models';
  //import { SfnServerPortService } from 'src/app/shared/public-service';
import { EntityMainModel } from '../models/entity-main-model';
import { EntityShowManagmentService } from '../../../../shared/components/sfn-tab-container/sfn-entity-show-managment-service';
import { SfnServerPortService } from '../../../../shared/public-service';
import { ResponseModel } from '../../../../shared/public-models';

@Injectable({
  providedIn: 'root'
})
export class EntityService {
  constructor(
    private sfnServerPortService: SfnServerPortService,
    private entityShowManagmentService: EntityShowManagmentService,
  ) { }

  public listUrl = 'api/aot/entity/ListEntity';
  public comboBoxListUrl = 'api/aot/entity/ListEntityForComboBox';


  getViewReportTokenForFormList(entityMainModel: EntityMainModel) {
    return this.sfnServerPortService.post('api/aot/entity/ViewReportList', entityMainModel);
  }

  /**
   * نمایش فرم موجودیت
   */
  showForm(entityMainModel: EntityMainModel | null, parentList: any, isShowInTab: boolean = true) {
    let modalTitle = 'موجودیت جدید';
    if (entityMainModel != null && entityMainModel?.recordID) {
      this.getEntityList({ recordID: entityMainModel.recordID })
        .then((responseModel: ResponseModel | null) => {
          if (responseModel?.selectedList?.length) {
            entityMainModel = responseModel.selectedList[0];
            modalTitle = 'ویرایش ' + (entityMainModel?.entityName ?? '');
          }

          this.entityShowManagmentService.showTabOrModal({
            isShowInTab: isShowInTab,
            title: modalTitle,
            componentName: 'entity-form',
            parentList: parentList,
            mainModel: entityMainModel ?? this.getDefaultModel()
          });
        });
    } else {
      // همیشه مدل پیش‌فرض داشته باشیم
      if (!entityMainModel) {
        entityMainModel = this.getDefaultModel();
      }
      this.entityShowManagmentService.showTabOrModal({
        isShowInTab: isShowInTab,
        title: modalTitle,
        componentName: 'entity-form',
        parentList: parentList,
        mainModel: entityMainModel ?? this.getDefaultModel()
      });
    }
  }



  /**
   * دریافت لیست موجودیت‌ها
   */
  getEntityList(entityMainModel: Partial<EntityMainModel>) {
    return this.sfnServerPortService.post(
      'api/aot/Entity/ListEntity',
      entityMainModel
    );
  }

  /**
   * حذف موجودیت
   */
  deleteEntity(recordID: string | null) {
    return this.sfnServerPortService.post(
      'api/aot/Entity/DeleteEntity',
      { recordID: recordID }
    )
  }


  
  generateCode(recordID: string | null) {
    return this.sfnServerPortService.post(
      'api/aot/CodeGenerator/GenerateAllCode',
      { recordID: recordID }
    )
  }
  /**
   * بروزرسانی موجودیت
   */
  updateEntity(entityMainModel: Partial<EntityMainModel>) {
    return this.sfnServerPortService.post(
      'api/aot/Entity/UpdateEntity',
      entityMainModel
    );
  }

  /**
   * درج موجودیت جدید
   */
  insertEntity(entityMainModel: Partial<EntityMainModel>) {
    return this.sfnServerPortService.post(
      'api/aot/Entity/InsertEntity',
      entityMainModel
    );
  }

  /**
   * مدل پیش‌فرض
   */
  getDefaultModel(): EntityMainModel {
    const entityMainModel = new EntityMainModel();
    entityMainModel.isActive = true;
    return entityMainModel;
  }

  /**
   * اعتبارسنجی مدل
   */
  validateModel(mainModel: Partial<EntityMainModel>): ResponseModel {
    const responseModel = new ResponseModel();
    responseModel.resultMessageList.push('عملیات باموفقیت انجام گردید.');
    responseModel.resultTypeCode = 0;

    if (!mainModel.entityName) {
      responseModel.resultMessageList.push('لطفا نام موجودیت را وارد نمایید.');
      responseModel.resultTypeCode = -40;
    }

    // اینجا می‌تونی اعتبارسنجی insert/update رو اضافه کنی

    if (responseModel.resultTypeCode !== 0) {
      responseModel.resultMessageList[0] = 'عملیات انجام نگرفت';
    }

    return responseModel;
  }
}
