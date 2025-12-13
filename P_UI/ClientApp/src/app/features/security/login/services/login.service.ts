import { Injectable } from '@angular/core';

import { LoginMainModel } from '../models'
//import { SfnModalService, SfnServerPortService } from 'src/app/shared/public-service';
import { LoginedUserInfoMainModel } from '../models/loginedUserInfo-main-model';
import { SfnModalService, SfnServerPortService } from '../../../../shared/public-service';
import { EntityMultiRecordIDModel, ResponseModel, ShowModalModel } from '../../../../shared/public-models';


@Injectable({
  providedIn: 'root'
})
export class LoginService {
  constructor(
    private sfnServerPortService: SfnServerPortService,
    private sfnModalService: SfnModalService,
  ) { }

  showForm(loginMainModel: LoginMainModel, parentList: any) {
    let modalTitle: string = 'ورود کاربر';
    if (loginMainModel != null) {
      modalTitle = 'ورود کاربر ' + loginMainModel.userName;
    }
    else {
      if (loginMainModel === null)
        loginMainModel = this.getDefaultModel();
    }

    let showModalModel: ShowModalModel = {dynamicObject: null, menuFilterName: '',
      isFixedBox: false,
      modalTitle: modalTitle,
      componentName: 'login-form-shell',
      notShowParts: '',
      onClick: () => { },
      parentList: parentList,
      height: null
    };
    let openedComponent = this.sfnModalService.open(showModalModel);
    openedComponent.instance.mainModel = loginMainModel;
    openedComponent.instance.showModalModel = showModalModel;
  }

  showlist(loginMainModel: LoginMainModel) {

  }

  getfirstCaptcha() {
    return this.sfnServerPortService.post('api/security/Login/getfirstCaptcha', { currentUserRecordID:'8D576C43-FFDE-4B22-BBAF-600626AB5C0F' });
  }

  unloadPage() {
    let accountDocumentDeleteModel: EntityMultiRecordIDModel = new EntityMultiRecordIDModel();
    return this.sfnServerPortService.post('api/security/Login/UnloadPage', accountDocumentDeleteModel);
  }

  loginSms(loginMainModel: LoginMainModel) {
    return this.sfnServerPortService.post('api/security/Login/LoginSms', loginMainModel);
  }


  getPageLoad_Info(loginMainModel: LoginMainModel) {
    return this.sfnServerPortService.post('api/security/Login/getPageLoad_Info', loginMainModel);
  }

  login(loginMainModel: LoginMainModel) {
    return this.sfnServerPortService.post('api/security/Login/Login', loginMainModel);
  }

  logout(usersMainModel: LoginedUserInfoMainModel) {
    return this.sfnServerPortService.post('api/security/Login/Logout', usersMainModel);
  }
  

  getLoginedUserInfo(usersMainModel: LoginedUserInfoMainModel) {
    return this.sfnServerPortService.post('api/security/Login/getLoginedUserInfo', usersMainModel);
  }


  getDefaultModel() {
    let loginMainModel: LoginMainModel = new LoginMainModel();
    return loginMainModel;
  }



  validateModel(MainModel: LoginMainModel): ResponseModel {
    let responseModel = new ResponseModel();
    responseModel.resultTypeCode = 0;


    if (MainModel.password == null) {//insert

    }
    else {//update

    }
    return responseModel;
  }
}

