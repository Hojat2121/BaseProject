import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { LoginMainModel } from '../../models';
import { LoginRecevedMainModel } from '../../models/login-receved-main-model';
import { SfnClientInformationService, SfnToolsService } from '../../../../../shared/public-service';
import { LoginService } from '../../services';
import { BrowserStorageService } from '../../../../../shared/public-service/security/browser-storage.service';
import { ResponseModel, ShowModalModel } from '../../../../../shared/public-models';
import { SfnTextBoxComponent } from '../../../../../shared/components/sfn-text-box/sfn-text-box.component';
import { SfnButtonComponent } from '../../../../../shared/components/sfn-button/sfn-button.component';
import { SfnSwitchComponent } from '../../../../../shared/components/sfn-switch/sfn-switch.component';
import { BehaviorSubject } from 'rxjs/internal/BehaviorSubject';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';

@Component({
  selector: 'app-login-form',
  imports: [FormsModule,CommonModule, SfnTextBoxComponent, SfnButtonComponent, SfnSwitchComponent],
  templateUrl: './login-form.component.html',
  styleUrls: ['./login-form.component.css'],
  standalone: true
})
export class LoginFormComponent {
  constructor(
    private sfnClientInformationService: SfnClientInformationService,
    private loginService: LoginService,
    private browserStorageService: BrowserStorageService,
    private sfnToolsService: SfnToolsService,
    private cookieService: BrowserStorageService,
    private router: Router

  ) {
    this.mainModel.rememberMe = false;
    this.showSmsCode = false;
  }

  private authStatusSource = new BehaviorSubject<boolean>(false);
  authStatus$ = this.authStatusSource.asObservable();
  loginRecevedMainModel: LoginRecevedMainModel = new LoginRecevedMainModel();


  showSmsCode: boolean = false;
  showSmsTimer: boolean = false;
  disabledSmsSendBtn: boolean = false;
  timeLeft: any = '';
  intervalSmsTimer: any = null;


  ngOnInit() {
    debugger;
    //this.refreshCaptchaImage();
    //this.browserStorageService.setSession('lastErrorCode', '0');


    if (this.cookieService.get('data1') != '') {
      this.mainModel.userName = this.cookieService.get('data1');
      this.mainModel.password = this.cookieService.get('data2');
    }


    if (this.cookieService.get('data3') != '') {
      this.mainModel.rememberMe = (this.cookieService.get('data3') == 'true');
    }

    debugger;
    this.loginService.getPageLoad_Info(this.mainModel).then((result: ResponseModel | null) => {
      debugger;
      if (result != null) {
        this.mainModel.id = result.selectedList[0].id;
        this.loginRecevedMainModel.isSendSMS = result.selectedList[0].isSendSMS;
      }

    });


    //this.loginService.getfirstCaptcha().then((result) => {
    //  debugger;
    //  this.mainModel.id = result.id;
    //  this.mainModel.captchaImageBase64 = result.captchaImageBase64;
    //  this.loginRecevedMainModel.captchaImageBase64 = result.captchaImageBase64;
    //});

    this.loginRecevedMainModel = new LoginRecevedMainModel();
    this.loginRecevedMainModel.isSendSMS = false;
  }

  isMobileDevice(): boolean {
    const userAgent = navigator.userAgent || navigator.vendor || (window as any).opera;
    return /android|iphone|ipad|ipod|windows phone/i.test(userAgent);
  }



  isTokenExpired(token: string): boolean {
    try {
      const payload = JSON.parse(atob(token.split('.')[1]));
      const expiry = payload.exp;
      const now = Math.floor(Date.now() / 1000); // زمان فعلی به ثانیه
      return expiry < now;
    } catch (e) {
      return true; // اگر خطایی بود، فرض کن توکن نامعتبره
    }
  }
  key = '462355@34566sdf'; // بهتره از محیط امن مثل env بیاد
  formHeight: any = 500;
  rtlEnabled: boolean = false;

  @Input() mainModel: LoginMainModel = new LoginMainModel();
  @Output() mainModelChange = new EventEmitter();
  @Input() showModalModel: ShowModalModel = new ShowModalModel();

  @Input('formHeight')
  set(value: number) {
    this.formHeight = value;
  }


  login() {


    let dd = this.sfnClientInformationService.getVideoCardInfo();


    if (this.loginRecevedMainModel == null) this.loginRecevedMainModel = new LoginRecevedMainModel();

    if (this.loginRecevedMainModel.captchaImageBase64 != null && (this.mainModel.captchaImageText == null || this.mainModel.captchaImageText == '')) {
      this.mainModel.captchaImageText = 'fdfdf5d5fd5d55fd5f5';
    }


    this.loginService.login(this.mainModel).then((response: ResponseModel | null) => {
      if (response != null)
        switch (response.resultTypeCode) {
          case 0:
            debugger;
            this.router.navigateByUrl('/main-page-form', { skipLocationChange: true });

            this.loginRecevedMainModel = response.selectedList[0];
            this.mainModel.loginAlerts = [];
            this.cookieService.set('access_token', this.loginRecevedMainModel.token); //tokenString
            if (this.mainModel.rememberMe) {
              this.cookieService.set('data1', this.mainModel.userName);
              this.cookieService.set('data2', this.mainModel.password);
            }
            else {
              this.cookieService.set('data1', '');
              this.cookieService.set('data2', '');
            }
            this.cookieService.set('data3', this.mainModel.rememberMe.toString());
 
            ////if (!this.showModalModel.isFixedBox) {
            ////  this.router.navigateByUrl('/app-shell', { skipLocationChange: true });
            ////}

            //else {

            //  //document.getElementById("last-modal_true").click();
            //  //this.appShellService.callReLogin();
            //}
            break;

          case 10:
            this.showSmsCode = true;
            break;

          //case 25: // اجبار جهت تغییر رمز
          //  this.changePasswordService.showForm(null);
          //  break;

          case 225: // اجبار جهت تغییر رمز
            this.mainModel.loginAlerts = response.resultMessageList;
            this.loginRecevedMainModel.isSendSMS = true;
            break;

          default:
            this.mainModel.loginAlerts = response.resultMessageList;
            break;
        }
    });
  }

  GenerateCaptcha() {
    var chr1 = Math.ceil(Math.random() * 10) + '';
    var chr2 = Math.ceil(Math.random() * 10) + '';
    var chr3 = Math.ceil(Math.random() * 10) + '';

    var str = new Array(4).join().replace(/(.|$)/g, function () { return ((Math.random() * 36) | 0).toString(36)[Math.random() < .5 ? "toString" : "toUpperCase"](); });
    var captchaCode = str + chr1 + ' ' + chr2 + ' ' + chr3;

    if (document.getElementById("txtCaptcha") != null)
      (document.getElementById("txtCaptcha") as HTMLInputElement).value = captchaCode;
  }

  loginSms() {
    this.mainModel.loginAlerts = [];
    if (this.mainModel.id == null) this.mainModel.id = ''
    this.loginService.loginSms(this.mainModel).then((response: ResponseModel | null) => {
      // this.loginRecevedMainModel = response.selectedList[0];
      if (response && response.resultTypeCode == 0) {
        this.disabledSmsSendBtn = true;
        this.timeLeft = 120;
        if (this.intervalSmsTimer != null)
          clearInterval(this.intervalSmsTimer);

        this.intervalSmsTimer = setInterval(() => {
          if (this.timeLeft > 0) {
            this.timeLeft--;
          } else {
            clearInterval(this.intervalSmsTimer);
            this.timeLeft = '';
            this.disabledSmsSendBtn = false;
          }
        }, 1000)
      }
      else {
        if (response != null)
          this.mainModel.loginAlerts = response.resultMessageList;
      }


    });
  }

  refreshCaptchaImage() {
    this.loginService.getfirstCaptcha().then((result: any) => {
      this.mainModel.id = result.id;
      this.mainModel.captchaImageBase64 = result.captchaImageBase64;
      this.loginRecevedMainModel.captchaImageBase64 = result.captchaImageBase64;
    });
  }



  removeSpaces(string: string) {
    return string.split(' ').join('');
  }

  onKeyDownPassword(e: KeyboardEvent): void {
    if (e.key === 'Enter') {
      this.login();
    }
  }


}
