export class ShowModalModel {
  public modalTitle= '';
  public componentName= '';
  public notShowParts= '';
  public parentList: any = null;
  public height: number | null = null;
  public isFixedBox: boolean = false; // use for login form
  public onClick?: (event?: any) => void = undefined; // use for login form
  public menuFilterName= '';
  public dynamicObject: any = null;

  constructor(init?: Partial<ShowModalModel>) {
    Object.assign(this, init);
  }
}
