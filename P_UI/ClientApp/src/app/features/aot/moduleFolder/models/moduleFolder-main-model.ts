import { PublicMainModel } from "../../../../shared/public-models";

export class ModuleFolderMainModel extends PublicMainModel {
  public sqlSchema: string | null = null;
  public folderName: string | null = null;
  public modifyBy: string | null = null;
  public createBy: string | null = null;
  public numberCode: string | null = null;
  public moduleFolderEnName: string | null = null;
  public moduleFolderName: string | null = null;
  constructor() {
    super();
  }
}
