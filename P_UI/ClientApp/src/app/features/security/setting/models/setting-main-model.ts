import { PublicMainModel } from "../../../../shared/public-models";

export class SettingMainModel extends PublicMainModel {
  public connectionString: string | null = null;
  public projectFolder: string | null = null;
  public modifyBy: string | null = null;
  public createBy: string | null = null;
  public numberCode: string | null = null;
  public settingEnName: string | null = null;
  public settingName: string | null = null;
  constructor() {
    super();
  }
}
