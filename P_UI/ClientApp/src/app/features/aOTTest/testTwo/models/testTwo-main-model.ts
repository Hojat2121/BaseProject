import { PublicMainModel } from "../../../../shared/public-models";

export class TestTwoMainModel extends PublicMainModel {
  public moduleFolderRecordID: string | null = null;
  public moduleFolderName: string | null = null;
  public moduleFolder: string | null = null;
  public modifyBy: string | null = null;
  public createBy: string | null = null;
  public numberCode: string | null = null;
  public testTwoEnName: string | null = null;
  public testTwoName: string | null = null;
  constructor() {
    super();
  }
}
