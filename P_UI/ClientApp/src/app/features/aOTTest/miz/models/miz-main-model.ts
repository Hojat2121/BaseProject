import { PublicMainModel } from "../../../../shared/public-models";

export class MizMainModel extends PublicMainModel {
  public modifyBy: string | null = null;
  public createBy: string | null = null;
  public numberCode: string | null = null;
  public mizEnName: string | null = null;
  public mizName: string | null = null;
  constructor() {
    super();
  }
}
