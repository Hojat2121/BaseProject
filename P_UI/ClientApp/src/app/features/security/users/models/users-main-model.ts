import { PublicMainModel } from "../../../../shared/public-models";

export class UsersMainModel extends PublicMainModel {



  public personnelRecordID: string | null = null;

  public personnelName: string | null = null;
  public usersName: string | null = null;
  public userPic_SFNSmall: string | null = null;
  public loginPassword: string | null = null;
  public loginName: string | null = null;
  public userPic: string | null = null;

  public smallImage: string | null = null;


  public changePasswordDate: string | null = null;
  public persianChangePasswordDate: string | null = null;

  public isSendSMS: boolean | null = null;
  public isCheckIP: boolean | null = null;
  public isCheckLoginTime: boolean | null = null;

  public startLoginTime: string | null = null;
  public endLoginTime: string | null = null;
  public chagePasswordDayLimit: number | null = null;



  public adminUserRecordID: string | null = null;
  public adminUserName: string | null = null;

  public mobile: string | null = null;
  public userGroupsName: string | null = null;


  public receiverUserTitle: string | null = null;
  public receiverRoleTitle: string | null = null;

  constructor() {
    super();
  }
}
