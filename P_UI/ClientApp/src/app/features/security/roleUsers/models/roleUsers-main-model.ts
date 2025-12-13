import { PublicMainModel } from "../../../../shared/public-models";
export class RoleUsersMainModel extends PublicMainModel {
  public usersRecordID!: string;
  public roleRecordID!: string;
  public roleName!: string;
  public usersName!: string;
  public roleUsersName!: string;
  public roleRecordIDs!: string[];
  public usersRecordIDs!: string[];
}
