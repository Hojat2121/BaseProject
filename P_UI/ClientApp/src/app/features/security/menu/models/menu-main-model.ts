import { PublicMainModel } from 'src/app/shared/public-models';

export class MenuMainModel extends PublicMainModel {
  rowNum!: number;
  actionMethodRecordID!: string;
  recordID!: string;
  parentMenuRecordID!: string;
  subSystemRecordID!: string;
  createByRecordID!: string;
  modifyByRecordID!: string;
  actionMethodName!: string;
  parentMenuName!: string;
  createByName!: string;
  modifyByName!: string;
  subSystemName!: string;
  menuName!: string;
  componentName!: string;
  modalTitle!: string;
  _Description!: string;
  notShowParts!: string;
  icon!: string;
  showIndex!: number;
  createByDate!: string;
  persianCreateByDate!: string;
  modifyByDate!: string;
  persianModifyByDate!: string;
  fullMenuName!: string;
  isActive!: boolean;
  menuFilterName!: string;

  isShowInTab_list: boolean = true;
  isShowInTab_Form: boolean = true;

  mainModelstr!: string;
  

}
