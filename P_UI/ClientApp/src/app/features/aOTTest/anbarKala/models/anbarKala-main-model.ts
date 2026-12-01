import { PublicMainModel } from "../../../../shared/public-models";

export class AnbarKalaMainModel extends PublicMainModel {
  public kalaRecordID: string | null = null;
  public kalaName: string | null = null;
  public kala: string | null = null;
  public anbar: string | null = null;
  public anbarName: string | null = null;
  public anbarRecordID: string | null = null;
  public modifyBy: string | null = null;
  public createBy: string | null = null;
  public numberCode: string | null = null;
  public anbarKalaEnName: string | null = null;
  public anbarKalaName: string | null = null;
  constructor() {
    super();
  }
}
