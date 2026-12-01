import { PublicMainModel } from "../../../../shared/public-models";

export class FactorItemMainModel extends PublicMainModel {
  public factorRecordID: string | null = null;
  public factor: string | null = null;
  public factorName: string | null = null;
  public modifyBy: string | null = null;
  public createBy: string | null = null;
  public numberCode: string | null = null;
  public factorItemEnName: string | null = null;
  public factorItemName: string | null = null;
  constructor() {
    super();
  }
}
