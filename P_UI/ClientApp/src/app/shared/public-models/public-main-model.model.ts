export class PublicMainModel {

  public recordID!: string | null;
  public rowNum!: number | null;
  public showIndex!: number | null;
  public isActive!: boolean | null;
  public _Description!: string | null;


  public modifyByRecordID!: string | null;
  public createByRecordID!: string | null;
  public createByName!: string | null;
  public modifyByName!: string | null;

  public createByDate!: string | null;
  public persianCreateByDate!: string | null;
  public modifyByDate!: string | null;
  public persianModifyByDate!: string | null;



  public alwaysFilterName!: string | null;
  public viewFilterName! : string | null;
  public pageIndex: number | null = 0;
  public pageSize: number | null = 10;
  public sortColumn!: null | null;
  public sortType!: null | null;
  public totalCount! : 0 | null;
  public searchValue!: string | null | null;
  public elementType!: null | null;
  public refrenceRecordID!: string | null;

  public userCode!: string | null;
  public fromDate!: string | null;
  public toDate!: string | null;
  public persianFromDate!: string | null;
  public persianToDate!: string | null;

  public gridRowColor!: string | null;
  public gridRowTitle!: string | null;





}
