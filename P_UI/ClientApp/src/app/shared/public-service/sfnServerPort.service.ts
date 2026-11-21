import { Injectable } from '@angular/core';
import { HttpClient, HttpRequest } from '@angular/common/http';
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
    private sfnModalService: SfnModalService,
    private browserStorageService: BrowserStorageService,
    private ngxSpinnerService: NgxSpinnerService,
    private cookieService: BrowserStorageService
  ) {
    this.baseUrl = window.location.href;
    this.baseUrl = this.baseUrl.replace('http://localhost:4200', 'http://localhost:5090');
  }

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




  downloadFile(model: any) {
    return this.httpClient.post(
      this.baseUrl + 'api/Security/Files/DownloadFiles',
      model,
      { responseType: 'blob' }
    )
}

  async getfileUrl(model: any): Promise<string> {
    const blob = await firstValueFrom(
      this.httpClient.post(
        this.baseUrl + 'api/Security/Files/DownloadFiles',
        model,
        { responseType: 'blob' }
      )
    );
    const imageUrl = URL.createObjectURL(blob);
    return imageUrl;
  }



  async download(url: string, model: any): Promise<ResponseModel> {

    this.ngxSpinnerService.show();

    const token = this.cookieService.get('access_token');

    try {

      const response = await firstValueFrom(
        this.httpClient.post(
          this.baseUrl + url,
          model,
          {
            observe: 'response',
            responseType: 'blob',
            headers: {
              'Content-Type': 'application/json',
              'Authorization': 'Bearer ' + token,
              'Accept': 'application/json, */*'
            }
          }
        )
      );

      const blob = response.body;

      if (!blob || blob.size === 0) {

        return this.sfnToolsService.convertErrorToResponseModel({
          status: 400,
          message: 'فایل خالی است.'
        });

      }

      // بررسی نوع پاسخ
      const contentType =
        response.headers.get('Content-Type') ||
        blob.type ||
        '';

      // اگر پاسخ JSON باشد، آن را به عنوان خطا یا پاسخ API پردازش کن
      if (
        contentType.toLowerCase().includes('application/json') ||
        contentType.toLowerCase().includes('text/json')
      ) {

        const jsonText = await blob.text();

        let data: any;

        try {
          data = JSON.parse(jsonText);
        }
        catch {
          return this.sfnToolsService.convertErrorToResponseModel({
            status: 500,
            message: 'پاسخ سرور معتبر نیست.'
          });
        }

        if (data.json != null) {
          try {
            data.json = JSON.parse(data.json)[0];
          }
          catch {
            // در صورت غیرقابل تجزیه بودن JSON داخلی
          }
        }

        switch (data.resultTypeCode) {

          case 21:
          case 22:
          case 23:
            this.showLoginFormModal(data);
            break;

        }

        return data as ResponseModel;

      }

      // دریافت نام فایل از هدر
      const disposition =
        response.headers.get('Content-Disposition') || '';

      console.log('Download Status:', response.status);
      console.log('Download Content-Type:', contentType);
      console.log('Download Content-Disposition:', disposition);
      console.log('Download Blob Size:', blob.size);

      let fileName = 'download.bin';

      // نام فایل UTF-8
      const utf8Match = disposition.match(
        /filename\*\s*=\s*UTF-8''([^;]+)/i
      );

      // نام فایل معمولی
      const normalMatch = disposition.match(
        /filename\s*=\s*"([^"]+)"|filename\s*=\s*([^;]+)/i
      );

      if (utf8Match?.[1]) {

        try {
          fileName = decodeURIComponent(
            utf8Match[1].trim()
          );
        }
        catch {
          fileName = utf8Match[1].trim();
        }

      }
      else if (normalMatch) {

        fileName = (
          normalMatch[1] ||
          normalMatch[2]
        ).trim();

      }
      else {

        console.error(
          'Content-Disposition فاقد نام فایل است.'
        );

        return this.sfnToolsService.convertErrorToResponseModel({
          status: 500,
          message: 'نام فایل در پاسخ سرور مشخص نشده است.'
        });

      }

      // ایجاد لینک دانلود
      const objectUrl = window.URL.createObjectURL(blob);

      const link = document.createElement('a');

      link.href = objectUrl;
      link.download = fileName;
      link.style.display = 'none';

      document.body.appendChild(link);

      link.click();

      link.remove();

      // آزادسازی حافظه
      window.setTimeout(() => {
        window.URL.revokeObjectURL(objectUrl);
      }, 1000);

      return {
        resultTypeCode: 0,
        resultMessageList: ['دانلود فایل با موفقیت آغاز شد.']
      } as unknown as ResponseModel;

    }
    catch (error: any) {

      console.error('Download Error:', error);

      return this.sfnToolsService.convertErrorToResponseModel(error);

    }
    finally {

      this.ngxSpinnerService.hide();

    }

  }


  async getFileBlob(url: string, model: any): Promise<Blob> {
    const token = this.cookieService.get('access_token');

    let fiscalYear = '1404';

    try {
      const value = this.cookieService.get('FiscalYear');
      if (value) {
        fiscalYear = value;
      }
    } catch {
      // استفاده از سال مالی پیش‌فرض
    }

    try {
      const blob = await firstValueFrom(
        this.httpClient.post(this.baseUrl + url, model, {
          responseType: 'blob',
          headers: {
            'Authorization': 'Bearer ' + token,
            'X-Fiscal-Year': fiscalYear
          }
        })
      );

      // در صورت دریافت پاسخ JSON به‌جای فایل
      if (
        blob.type.toLowerCase().includes('application/json') ||
        blob.type.toLowerCase().includes('text/json')
      ) {
        const message = await blob.text();
        throw new Error(message || 'خطا در دریافت فایل از سرور.');
      }

      if (!blob.size) {
        throw new Error('محتوای فایل دریافتی خالی است.');
      }

      return blob;
    } catch (error: any) {
      // در خطاهای HTTP ممکن است پاسخ JSON داخل Blob باشد.
      const errorBlob = error?.error;

      if (errorBlob instanceof Blob) {
        try {
          const message = await errorBlob.text();
          if (message) {
            throw new Error(message);
          }
        } catch (blobError: any) {
          if (blobError instanceof Error && blobError.message) {
            throw blobError;
          }
        }
      }

      throw error;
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
