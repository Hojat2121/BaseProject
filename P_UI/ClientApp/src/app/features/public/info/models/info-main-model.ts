import { PublicMainModel } from "../../../../shared/public-models";

export class InfoMainModel extends PublicMainModel {
  public infoTypeRecordID: string | null = null;
  public infoTypeName: string | null = null;
  public infoTypeEnName: string | null = null;
  public infoName: string | null = null;
  public infoEnName: string | null = null;
  constructor() {
    super();
  }
}
