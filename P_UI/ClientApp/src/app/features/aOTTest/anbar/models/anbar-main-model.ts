import { PublicMainModel } from "../../../../shared/public-models";

export class AnbarMainModel extends PublicMainModel {
  public kala: string | null = null;
  public modifyBy: string | null = null;
  public createBy: string | null = null;
  public numberCode: string | null = null;
  public anbarEnName: string | null = null;
  public anbarName: string | null = null;
  constructor() {
    super();
  }
}
