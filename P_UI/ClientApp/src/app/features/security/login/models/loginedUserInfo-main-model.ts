import { PublicMainModel } from '../../../../shared/public-models/index';

export class LoginedUserInfoMainModel {
  public usersName= '';
  public usersRecordID= '';
  public loginDate= '';
  public lastLogoutDate= '';
  public status= '';
  public smallImageUser= '';
  public clientDevice= '';

  public isAdmin: boolean = false;
  public isSystem: boolean = false;
  public loginAlertsStr= '';
  public accessStr= '';

  public defaultWageYearDate= '';
  public defaultWageYearDatePersian= '';
}
