export class ResponseModel {
  public resultTypeCode: number;
  public selectCount: number;
  public json: string | null;
  public newToken: number;

  public newRowRecordID: string;
  public resultMessageList: string[];
  public resultTechnicalMessageList: string[];
  public resultDeveloperErrorList: string[];
  public selectedList: any[];

  constructor(
    resultTypeCode: number = 0,
    selectCount: number = 0,
    json: string | null = null,
    newToken: number = 0,
    resultMessageList: string[] = [],
    newRowRecordID: string = '',
    resultDeveloperErrorList: string[] = [],
    resultTechnicalMessageList: string[] = [],
    selectedList: any[] = []
  ) {
    this.resultTypeCode = resultTypeCode;
    this.selectCount = selectCount;
    this.json = json;
    this.newToken = newToken;
    this.resultMessageList = resultMessageList;
    this.newRowRecordID = newRowRecordID;
    this.resultDeveloperErrorList = resultDeveloperErrorList;
    this.resultTechnicalMessageList = resultTechnicalMessageList;
    this.selectedList = selectedList;
  }
}
