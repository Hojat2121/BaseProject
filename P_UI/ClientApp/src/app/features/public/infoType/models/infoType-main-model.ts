import { PublicMainModel } from "../../../../shared/public-models";

export class InfoTypeMainModel extends PublicMainModel {
  public infoTypeName: string | null = null;
  public infoTypeEnName: string | null = null;
  constructor() {
    super();
  }
}
