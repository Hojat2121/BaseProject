import { Injectable } from '@angular/core';
import { ResponseModel } from '../public-models'
//import { SnotifyService } from 'ng-snotify';
import { ToastrService } from 'ngx-toastr';
import { SfnModalService } from './sfnModal.service';
import { SfnServerPortService } from '../public-service';
@Injectable({
  providedIn: 'root'
})
export class SfnAlertService {

  constructor(
    private toastrService: ToastrService,
    private sfnModalService: SfnModalService,
    private sfnServerPortService: SfnServerPortService

  ) { }

  alert(responseModel: ResponseModel | null): void;
  alert(alertText: string, type: string): void;

  alert(responseModelOrAlertText: any, type?: string): void {

    debugger;
    if (type == null) {
      var MessageDiv = '';
      for (var i = 0; i < responseModelOrAlertText.resultMessageList.length; i++) {
        MessageDiv += responseModelOrAlertText.resultMessageList[i] + '\n';
      }

      if (responseModelOrAlertText.resultTypeCode === 0) {
        this.toastrService.success(MessageDiv);
      }
      if (responseModelOrAlertText.resultTypeCode !== 0) {
        //this.snotifyService.error(MessageDiv);
        this.sfnModalService.showAlertModel(responseModelOrAlertText, (description: string) => {
          if (responseModelOrAlertText.newRowRecordID != null) {
            //let callActionLogMainModel: CallActionLogMainModel = new CallActionLogMainModel();
            //callActionLogMainModel.recordID = responseModelOrAlertText.newRowRecordID;
            //callActionLogMainModel._Description = description;
            //this.sfnServerPortService.post('/api/security/CallActionLog/UpdateCallActionLogAsync', callActionLogMainModel).then((responseModel: ResponseModel) => {
            //  this.alert(responseModel);
            //})
          }
        });
      }
      //if (responseModelOrAlertText.resultTypeCode !== -1) {
      //  this.snotifyService.error(responseModelOrAlertText.resultMessageList[0]);
      //  //send Email
      //}
    }
    else {
      if (type === 'Error')
      //this.snotifyService.error(responseModelOrAlertText);
      {
        let responseModel: ResponseModel = new ResponseModel();
        responseModel.resultTypeCode = 1;
        responseModel.resultMessageList.push(responseModelOrAlertText);
        this.sfnModalService.showAlertModel(responseModel, () => { });
      }
      else
        this.toastrService.success(responseModelOrAlertText);
    }

  }

  alertDelete(onClick: any) {
    this.sfnModalService.showDelete(onClick);
  }

  alertYesNo(alertTitle: string, yesFunction: any, iconType: string, icon: string = '', iconColorClass: string = '', noFunction: any = null) {
    this.sfnModalService.showYesNo(alertTitle, yesFunction, iconType, icon, iconColorClass, noFunction);
  }


  showImage(img: string) {
    this.sfnModalService.showImage(img);


  }



}

