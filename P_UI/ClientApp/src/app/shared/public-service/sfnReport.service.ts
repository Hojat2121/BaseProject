import { Injectable } from '@angular/core';
import { SfnServerPortService } from '.';
import { SfnAuthenticationService } from './security/sfnAuthentication.service';

import { HttpClient } from '@angular/common/http';
import { saveAs } from 'file-saver'


@Injectable({
  providedIn: 'root'
})

export class SfnReportService {
  constructor(
    private sfnServerPortService: SfnServerPortService,
    private sfnAuthenticationService: SfnAuthenticationService,
    private httpClient: HttpClient,

  ) {

  }


  printPdf(reportToken: string) {
    window.open(this.sfnServerPortService.baseUrl + "ViewerReport/PrintPdf/?id=" + reportToken, "_blank");
  }

  showReportViewer(reportToken: string) {
    window.open(`http://localhost:5090/ViewerReport/Index?id=${reportToken}`, "_blank");
  }

  showReportDesigner(reportToken: string, reportDesignRecordID: string) {
    window.open(this.sfnServerPortService.baseUrl + "DesignerReport/Index/?id=" + reportToken + '&deId=' + reportDesignRecordID, "_blank");
  }

  exportToExcel(reportToken: string) {
    this.httpClient.get(`${this.sfnServerPortService.baseUrl}ExportToExcel?id=${reportToken}`, {
      responseType: 'blob'
    }).subscribe((data: Blob) => {
      const fileName = `Report_${new Date().getTime()}.xlsx`;
      saveAs(data, fileName);
    });
  }
}
