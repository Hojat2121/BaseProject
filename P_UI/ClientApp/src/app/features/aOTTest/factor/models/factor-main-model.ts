import { PublicMainModel } from "../../../../shared/public-models";

export class FactorMainModel extends PublicMainModel {
  public factorItem: string | null = null;
  public modifyBy: string | null = null;
  public createBy: string | null = null;
  public numberCode: string | null = null;
  public factorEnName: string | null = null;
  public factorName: string | null = null;
  constructor() {
    super();
  }
}
