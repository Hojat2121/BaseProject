export class LoginRecevedMainModel {
  public userName= '';
  public password= '';
  public smsCode= '';
  public rememberMe: boolean = false;
  public loginAlerts: string[] = [];
  public isFirstLogin: boolean = true;

  public newToken= '';
  public captchaImageBase64= '';
  public captchaImageText= '';
  public isSendSMS: boolean = false;
  public token= '';
}
