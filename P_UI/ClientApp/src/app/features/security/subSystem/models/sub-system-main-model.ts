import { PublicMainModel } from "../../../../shared/public-models";

export class SubSystemMainModel extends PublicMainModel {
  public rowNum: number | null = null;
  public recordID: string | null = null;
  public modifyByRecordID: string | null = null;
  public createByRecordID: string | null = null;
  public modifyByName: string | null = null;
  public createByName: string | null = null;
  public _Description: string | null = null;
  public subSystemName: string | null = null;
  public showIndex: number | null = null;
  public createByDate: string | null = null;
  public persianCreateByDate: string | null = null;
  public modifyByDate: string | null = null;
  public persianModifyByDate: string | null = null;
  public isActive: boolean | null = null;

  constructor() {
    super();
  }
}
