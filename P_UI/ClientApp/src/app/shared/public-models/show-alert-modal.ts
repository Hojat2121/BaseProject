import { ResponseModel } from './Response.model';

export class ShowAlertModalModel {
  public icon: string = 'fas fa-info';
  public iconColorClass: string = 'text-info';
  public titles: string[] = [];
  public titlesColor: string='';
  public btnType: string = 'Ok';
  public iconType?: string;
  

  public onClick?: (event?: any) => void = undefined; // تابع کلیک
  public onNobtnClick?: (event?: any) => void = undefined; // تابع کلیک دکمه لغو

  public alertModel: ResponseModel = new ResponseModel();

  constructor(init?: Partial<ShowAlertModalModel>) {
    Object.assign(this, init);
  }
}
