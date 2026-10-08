import { PublicMainModel } from "../../../../shared/public-models";

export class EntityFieldMainModel extends PublicMainModel {
  public entityFieldName: string | null = null;
  public entityFieldEnName: string | null = null;
  public entityRecordID: string | null = null;
  public entityName: string | null = null;
  public relationshipEntityName: string | null = null;
  public relationshipEntityRecordID: string | null = null;
  public elementTypeInfoRecordID: string | null = null;
  public elementTypeInfoName: string | null = null;

  public isDisabled: boolean | null = false;
  public isRelationship: boolean | null = false;
  public isNotNull: boolean | null = false;
  public listValues: string | null = null;


  

  public relationshipEntityEnNameUpper: string | null = null;
  public relationshipEntityEnNameLower: string | null = null;

  public relationshipModuleFolderNameUpper: string | null = null;
  public relationshipModuleFolderNameLower: string | null = null;





  constructor() {
    super();
  }
}
