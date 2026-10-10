import { PublicMainModel } from "../../../../shared/public-models";

export class MizMainModel extends PublicMainModel {
  public sandali: string | null = null;
  public sandaliRecordID: string | null = null;
  public sandaliName: string | null = null;
  public modifyBy: string | null = null;
  public createBy: string | null = null;
  public numberCode: string | null = null;
  public mizEnName: string | null = null;
  public mizName: string | null = null;
  constructor() {
    super();
  }
}
