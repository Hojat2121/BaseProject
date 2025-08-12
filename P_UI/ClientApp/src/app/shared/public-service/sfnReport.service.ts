import { Injectable } from '@angular/core';
import { SfnServerPortService } from '.';
import { SfnAuthenticationService } from './security/sfnAuthentication.service';

@Injectable({
  providedIn: 'root'
})

export class SfnReportService {
  constructor(
    private sfnServerPortService: SfnServerPortService,
    private sfnAuthenticationService: SfnAuthenticationService,

  ) {

  }


  printPdf(reportToken: string, reportDesignRecordID: string) {
    window.open(this.sfnServerPortService.baseUrl + "/ViewerReport/PrintPdf/?id=" + reportToken, "_blank");
  }

  showReportViewer(reportToken: string, reportDesignRecordID: string) {
    window.open(this.sfnServerPortService.baseUrl + "/ViewerReport/Index/?id=" + reportToken, "_blank");
  }

  showReportDesigner(reportToken: string, reportDesignRecordID: string) {
    window.open(this.sfnServerPortService.baseUrl + "/DesignerReport/Index/?id=" + reportToken + '&deId=' + reportDesignRecordID, "_blank");
  }
}
