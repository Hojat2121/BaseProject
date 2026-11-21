import { Injectable } from '@angular/core';
import { saveAs } from 'file-saver';

import { FilesMainModel } from '../models/files-main-model';
import { SfnServerPortService } from '../../../../shared/public-service';

import {
  EntityMultiRecordIDModel,
  ResponseModel,
  ShowModalModel
} from '../../../../shared/public-models';

import { SfnModalService } from '../../../../shared/public-service';
import { EntityShowManagmentService } from '../../../../shared/components/sfn-tab-container/sfn-entity-show-managment-service';

@Injectable({
  providedIn: 'root'
})
export class FilesService {

  public listUrl = 'api/security/Files/ListFiles';

  public ComboBoxlistUrl =
    'api/security/Files/ListFilesForComboBox';

  constructor(
    private sfnServerPortService: SfnServerPortService,
    private sfnModalService: SfnModalService,
    private entityShowManagmentService: EntityShowManagmentService,

  ) { }

  // دریافت لیست فایل‌ها
  getFilesList(filesMainModel: Partial<FilesMainModel>) {
    return this.sfnServerPortService.post(
      this.listUrl,
      filesMainModel
    );
  }

  // دریافت لیست فایل‌ها برای ComboBox
  getFilesListForComboBox(filesMainModel: Partial<FilesMainModel>) {
    return this.sfnServerPortService.post(
      this.ComboBoxlistUrl,
      filesMainModel
    );
  }

  // باز کردن فرم فایل
  //showForm(
  //  filesMainModel: FilesMainModel | null,
  //  parentList: any,
  //  onClick?: any
  //) {

  //  // اگر مدل null بود، مدل پیش‌فرض ساخته شود
  //  filesMainModel = filesMainModel ?? this.getDefaultModel();

  //  const showModalModel = new ShowModalModel();

  //  showModalModel.modalTitle =
  //    filesMainModel.recordID == null
  //      ? 'ثبت فایل جدید'
  //      : 'ویرایش فایل';

  //  showModalModel.componentName = 'files-form';

  //  const openedComponent =
  //    this.sfnModalService.open(showModalModel);

  //  openedComponent.instance.mainModel = filesMainModel;
  //  openedComponent.instance.parentList = parentList;
  //  openedComponent.instance.showModalModel = showModalModel;

  //  if (onClick) {
  //    openedComponent.instance.onClick = onClick;
  //  }

  //  return openedComponent;
  //}


  async showForm(
    lastTestMainModel: FilesMainModel | null,
    parentList: any,
    isShowInTab: boolean = true
  ) {

    let modalTitle = 'فایل جدید';

    if (lastTestMainModel?.recordID) {

      const responseModel: ResponseModel | null =
        await this.getFilesList({
          recordID: lastTestMainModel.recordID
        });

      if (responseModel?.selectedList?.length) {

        lastTestMainModel = responseModel.selectedList[0];

        modalTitle = 'ویرایش ' + (lastTestMainModel?.filesName ?? '');
      }

    }
    else {

      if (!lastTestMainModel) {
        lastTestMainModel = this.getDefaultModel();
      }
    }

    this.entityShowManagmentService.showTabOrModal({
      isShowInTab: isShowInTab,
      title: modalTitle,
      componentName: 'files-form',
      parentList: parentList,
      mainModel: lastTestMainModel ?? this.getDefaultModel()
    });

  }

  // ثبت فایل
  insertFiles(filesMainModel: FilesMainModel) {
    return this.sfnServerPortService.post(
      'api/security/Files/InsertFiles',
      filesMainModel,
      true
    );
  }

  // ویرایش فایل
  updateFiles(filesMainModel: FilesMainModel) {
    return this.sfnServerPortService.post(
      'api/security/Files/UpdateFiles',
      filesMainModel,
      true
    );
  }

  // حذف فایل
  deleteFiles(
    recordID: string | null | EntityMultiRecordIDModel
  ) {

    if (!recordID) {
      return Promise.resolve(null);
    }

    const deleteModel =
      typeof recordID === 'string'
        ? { recordID: recordID }
        : recordID;

    return this.sfnServerPortService.post(
      'api/security/Files/DeleteFiles',
      deleteModel
    );
  }

  // دانلود فایل
  downloadFiles(filesMainModel: FilesMainModel) {

    return this.sfnServerPortService.download(
      'api/security/Files/DownloadFiles',
      filesMainModel
    );

  }

  // مدل پیش‌فرض
  getDefaultModel(): FilesMainModel {

    const filesMainModel = new FilesMainModel();

    filesMainModel.isActive = true;

    return filesMainModel;
  }

}
