import { PublicMainModel } from "../../../../shared/public-models";

export class SubSystemMainModel extends PublicMainModel {
  public subSystemName: string | null = null;

  constructor() {
    super();
  }
}
