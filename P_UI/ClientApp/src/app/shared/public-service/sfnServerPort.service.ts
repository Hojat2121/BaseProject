import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders, HttpRequest } from '@angular/common/http';
import { JwtHelperService } from '@auth0/angular-jwt';
import { firstValueFrom } from 'rxjs';
import { SfnAuthenticationService } from '../public-service/security/sfnAuthentication.service';
import { ShowModalModel } from '../public-models/show-modal.model';
import { ResponseModel } from '../public-models/Response.model';
import { SfnModalService } from '../public-service';
import { SfnToolsService } from '../public-service';
import { NgxSpinnerService } from 'ngx-spinner';
import { BrowserStorageService } from './security/browser-storage.service';

@Injectable({
  providedIn: 'root'
})
export class SfnServerPortService {
  constructor(
    private httpClient: HttpClient,
    private sfnToolsService: SfnToolsService,
    private sfnAuthenticationService: SfnAuthenticationService,
    private sfnModalService: SfnModalService,
    private browserStorageService: BrowserStorageService,
    private ngxSpinnerService: NgxSpinnerService,
    private cookieService: BrowserStorageService
  ) {
    this.baseUrl = window.location.href;
    this.baseUrl = this.baseUrl.replace('http://localhost:4200', 'http://localhost:5090');
  }

  private decoder!: JwtHelperService;
  countErrorFromServer: number = 0;
  public baseUrl: string;

  request(url: string, model: any) {
    return this.httpClient.request(new HttpRequest(
      'POST',
      this.baseUrl + url,
      model,
      { reportProgress: true }
    ));
  }

  async post(url: string, model: any, showLoader: boolean = true): Promise<ResponseModel | null> {
    if (showLoader) this.ngxSpinnerService.show();

    let lastErrorCode = this.browserStorageService.getSession('lastErrorCode');
    if (lastErrorCode === '21') {
      alert('لطفا در صفحه ی جدید وارد شوید');
      return null;
    }

    let FiscalYear = '1404';
    try {
      const fy = this.cookieService.get('FiscalYear');
      if (fy) FiscalYear = fy;
    } catch (e) { }

    const token = this.cookieService.get('access_token');

    try {
      const data = await firstValueFrom(this.httpClient.post<ResponseModel>(this.baseUrl + url, model, {
        headers: {
          'Content-Type': 'application/json',
          'Accept': 'application/json',
          'Authorization': 'Bearer ' + token,
          'X-Fiscal-Year': FiscalYear,
        }
      }));

      this.browserStorageService.setSession('lastErrorCode', data.resultTypeCode.toString());
      this.ngxSpinnerService.hide();

      if (data.json != null) data.json = JSON.parse(data.json)[0];

      switch (data.resultTypeCode) {
        case 0:
          this.countErrorFromServer = 0;
          break;
        case 21:
        case 22:
        case 23:
        case 24:
          this.countErrorFromServer += 1;
          if (this.countErrorFromServer <= 1)
            this.showLoginFormModal(data);
          data.resultTypeCode = 0;
          break;
      }

      return data;

    } catch (error) {
      this.ngxSpinnerService.hide();
      this.countErrorFromServer += 1;
      if (this.countErrorFromServer <= 1)
        return this.sfnToolsService.convertErrorToResponseModel(error);
      return null;
    }
  }

  async download(url: string, model: any): Promise<ResponseModel> {
    this.ngxSpinnerService.show();
    const token = this.cookieService.get('access_token');

    try {
      const data: any = await firstValueFrom(this.httpClient.post(this.baseUrl + url, model, {
        responseType: 'blob' as 'json',
        headers: {
          'Content-Type': 'application/json',
          'Authorization': 'Bearer ' + token,
          'Accept': 'application/json',
        }
      }));

      this.ngxSpinnerService.hide();
      if (data.json != null) data.json = JSON.parse(data.json)[0];

      switch (data.resultTypeCode) {
        case 21:
        case 22:
        case 23:
          this.showLoginFormModal(data);
          break;
      }

      return data;

    } catch (error) {
      this.ngxSpinnerService.hide();
      return this.sfnToolsService.convertErrorToResponseModel(error);
    }
  }

  showLoginFormModal(data: ResponseModel): void {
    let loginMainModel: any = {};
    loginMainModel.loginAlerts = data.resultMessageList;

    const showModalModel: ShowModalModel = {
      dynamicObject: null,
      menuFilterName: '',
      modalTitle: 'ورود کاربر',
      componentName: 'login-form-shell',
      notShowParts: '',
      parentList: null,
      onClick: () => { },
      isFixedBox: true,
      height: null
    };

    const openedComponent = this.sfnModalService.open(showModalModel);
    openedComponent.instance.mainModel = loginMainModel;
    openedComponent.instance.showModalModel = showModalModel;
  }
}
