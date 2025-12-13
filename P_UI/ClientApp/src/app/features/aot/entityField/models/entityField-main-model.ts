import { PublicMainModel } from "../../../../shared/public-models";

export class EntityFieldMainModel extends PublicMainModel {
  public numberCode: number | null = null;
  public entityFieldName: string | null = null;
  public entityFieldEnName: string | null = null;
  public dBTypeInfoRecordID: string | null = null;
  public relationshipEntityRecordID: string | null = null;
  public elementTypeInfoRecordID: string | null = null;
  public entityRecordID: string | null = null;
  public relationshipEntityFieldRecordID: string | null = null;
  public relationshipEntityFieldName: string | null = null;
  public entityName: string | null = null;
  public dBTypeInfoName: string | null = null;
  public relationshipEntityName: string | null = null;
  public elementTypeInfoName: string | null = null;

  constructor() {
    super();
  }
}
