import { Injectable } from '@angular/core';
import { NzModalService } from 'ng-zorro-antd/modal';
import { SfnModalComponent } from '../components/sfn-modal/sfn-modal.component';
import { ShowModalModel } from '../public-models/show-modal.model';
import { ResponseModel } from '../public-models/Response.model';
import { SfnAlertModalComponent } from '../components/sfn-alert-modal/sfn-alert-modal.component';
import { ShowAlertModalModel } from '../public-models/show-alert-modal';

@Injectable({
  providedIn: 'root'
})
export class SfnModalService {

  constructor(
    private modalService: NzModalService,
  ) { }

  mainTabs: any;
  setMainTabs(mainTabs: any) {
    this.mainTabs = mainTabs;
  }

  showYesNo(alertTitle: string, yesFunction: any, iconType: string, icon: string = '', iconColorClass: string = '', noFunction: any = null) {
    let showAlertModalModel: ShowAlertModalModel = new ShowAlertModalModel();
    showAlertModalModel.titles.push(alertTitle);
    showAlertModalModel.btnType = 'YesNo';
    showAlertModalModel.onClick = yesFunction;
    showAlertModalModel.onNobtnClick = noFunction;
    showAlertModalModel.icon = icon;
    showAlertModalModel.iconColorClass = iconColorClass;
    showAlertModalModel.iconType = iconType;

    const modalRef = this.modalService.create({
      nzContent: SfnAlertModalComponent,
      nzClosable: false,
      nzMaskClosable: false,
      nzFooter: null,
    });

    modalRef.componentInstance!.showAlertModalModelInner = showAlertModalModel;

    return modalRef;
  }

  showOk(alertTitle: string, okFunction: any = null) {
    let showAlertModalModel: ShowAlertModalModel = new ShowAlertModalModel();
    showAlertModalModel.titles.push(alertTitle);
    showAlertModalModel.btnType = 'OK';
    showAlertModalModel.onClick = okFunction;

    const modalRef = this.modalService.create({
      nzContent: SfnAlertModalComponent,
      nzClosable: false,
      nzMaskClosable: false,
      nzFooter: null,
    });

    modalRef.componentInstance!.showAlertModalModelInner = showAlertModalModel;

    return modalRef;
  }

  showAlertModel(alerts: ResponseModel, onClick: any) {
    let showAlertModalModel: ShowAlertModalModel = new ShowAlertModalModel();
    showAlertModalModel.alertModel = alerts;
    showAlertModalModel.onClick = onClick;
    showAlertModalModel.btnType = 'SendError';

    const modalRef = this.modalService.create({
      nzContent: SfnAlertModalComponent,
      nzClosable: false,
      nzMaskClosable: false,
      nzFooter: null,
      nzWidth: '600px',
    });

    modalRef.componentInstance!.showAlertModalModelInner = showAlertModalModel;

    return modalRef;
  }

  showDelete(onDelete: any) {
    this.showYesNo('آیا برای حذف اطمینان دارید ؟', onDelete, 'danger');
  }

  open(showModalModel: ShowModalModel, keyboard: boolean = true): any {
    let modalRef: any;

    if (showModalModel.isFixedBox === true) {
      modalRef = this.modalService.create({
        nzContent: SfnModalComponent,
        nzClosable: false,
        nzMaskClosable: false,
        nzFooter: null,
      });
    }
    else {
      modalRef = this.modalService.create({
        nzContent: SfnModalComponent,
        nzWidth: '800px',
        nzClosable: false,
        nzMaskClosable: keyboard,
        nzFooter: null,
      });
    }

    modalRef.componentInstance!.setShowModalModel(showModalModel);

    return modalRef;
  }

  openInTab(showModalModel: ShowModalModel, keyboard: boolean = true): any {
    return this.mainTabs.openTab(showModalModel);
  }

  imageSrc: string | null = null;

  showDynamicForm(componentName: string, mainModel: any, parentList: any = null, formTitle: string = 'فرم اطلاعات ') {
    let showModalModel: ShowModalModel = {
      dynamicObject: null,
      menuFilterName: '',
      modalTitle: formTitle,
      componentName: componentName,
      notShowParts: '',
      parentList: parentList,
      isFixedBox: false,
      onClick: undefined,
      height: null
    };
    let openedComponent = this.open(showModalModel);
    openedComponent.componentInstance!.mainModel = mainModel;
    openedComponent.componentInstance!.showModalModel = showModalModel;
  }

  showDynamicList(componentName: string, filterMainModel: any) {
    // این متد را بنا به نیاز می‌توانید تکمیل کنید
  }

  showImage(img: string): any {
    let showAlertModalModel: ShowAlertModalModel = new ShowAlertModalModel();
    showAlertModalModel.titles.push(img);
    showAlertModalModel.iconType = 'Image';

    const modalRef = this.modalService.create({
      nzContent: SfnAlertModalComponent,
      nzClosable: false,
      nzMaskClosable: false,
      nzFooter: null,
      nzWidth: '600px',
    });

    modalRef.componentInstance!.showAlertModalModelInner = showAlertModalModel;

    return modalRef;
  }
}
