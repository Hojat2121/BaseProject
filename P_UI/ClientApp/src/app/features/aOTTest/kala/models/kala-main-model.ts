import { PublicMainModel } from "../../../../shared/public-models";

export class KalaMainModel extends PublicMainModel {
  public anbarName: string | null = null;
  public anbarRecordID: string | null = null;
  public anbar: string | null = null;
  public modifyBy: string | null = null;
  public createBy: string | null = null;
  public numberCode: string | null = null;
  public kalaEnName: string | null = null;
  public kalaName: string | null = null;
  constructor() {
    super();
  }
}
