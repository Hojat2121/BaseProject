export class ResponseModel<T = any> {
  public resultTypeCode: number = 0;
  public selectCount: number = 0;
  public json?: string;
  public newToken?: number;
  public newRowRecordID?: string;
  public resultMessageList: string[] = [];
  public resultTechnicalMessageList: string[] = [];
  public resultDeveloperErrorList: string[] = [];
  public selectedList: T[] = [];

  constructor(init?: Partial<ResponseModel<T>>) {
    Object.assign(this, init);
  }
}


export enum ResponseType {
  Success = 0,
  Error = 1,
  Warning = 2,
  ConfirmWarning = 3
}
