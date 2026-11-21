import { PublicMainModel } from "../../../../shared/public-models";

export class LastTestMainModel extends PublicMainModel {
  public filesRecordID: string | null = null;
  public files: string | null = null;
  public filesName: string | null = null;
  public modifyBy: string | null = null;
  public createBy: string | null = null;
  public numberCode: string | null = null;
  public lastTestName: string | null = null;
  public lastTestEnName: string | null = null;
  constructor() {
    super();
  }
}
