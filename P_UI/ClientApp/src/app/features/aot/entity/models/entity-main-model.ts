import { PublicMainModel } from "../../../../shared/public-models" ;

export class EntityMainModel extends PublicMainModel {
  public numberCode: number | null = null;
  public isNtoN: boolean | null = null;
  public entityName: string | null = null;
  public entityEnName: string | null = null;
  public moduleFolderName: string | null = null;
  public schemaName: string | null = null;
  public menuRecordID: string | null = null;
  public ntoNEntity2RecordID: string | null = null;
  public ntoNEntity1RecordID: string | null = null;
  public menuName: string | null = null;
  public ntoNEntity2Name: string | null = null;
  public ntoNEntity1Name: string | null = null;


  public formDesigneJson: string | null = null;
  public moduleFolderRecordID: string | null = null;

  public isLinkTable: boolean = false;
  


  public linkEntity1Name: string | null = null;
  public linkEntity2Name: string | null = null;

  public linkEntity1EnName: string | null = null;
  public linkEntity2EnName: string | null = null;

  public linkEntity1RecordID: string | null = null;
  public linkEntity2RecordID: string | null = null;
  

  
  
  constructor() {
    super();
  }
}
