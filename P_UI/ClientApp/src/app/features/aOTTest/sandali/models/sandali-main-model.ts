import { PublicMainModel } from "../../../../shared/public-models";

export class SandaliMainModel extends PublicMainModel {
  public mizlist: string | null = null;
  public deliveryDate: string | null = null;
  public sendDate: string | null = null;
  public mizRecordID: string | null = null;
  public mizName: string | null = null;
  public miz: string | null = null;
  public modifyBy: string | null = null;
  public createBy: string | null = null;
  public sandaliEnName: string | null = null;
  public numberCode: string | null = null;
  public sandaliName: string | null = null;
  constructor() {
    super();
  }
}
