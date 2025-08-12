export class LoginMainModel {
  public userName= '';
  public password= '';
  public smsCode= '';
  public rememberMe: boolean = false;
  public loginAlerts: string[] = [];
  public isFirstLogin: boolean = true;

  public newToken= '';
  public captchaImageBase64= '';
  public captchaImageText= '';
  public clientCaptchaImageText= '';
  public id= '';
  public favaUserRecordID= '';
  public token= '';
  public code= '';
  public isSendSMS: boolean = false;
}
