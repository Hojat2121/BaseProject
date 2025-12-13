import { PublicMainModel } from "../../../../shared/public-models";

export class MenuMainModel extends PublicMainModel {
  actionMethodRecordID!: string;
  parentMenuRecordID!: string;
  subSystemRecordID!: string;
  actionMethodName!: string;
  parentMenuName!: string;
  subSystemName!: string;
  menuName!: string;
  componentName!: string;
  modalTitle!: string;
  notShowParts!: string;
  icon!: string;
  fullMenuName!: string;
  menuFilterName!: string;

  isShowInTab_list: boolean = true;
  isShowInTab_Form: boolean = true;

  mainModelstr!: string;
  

}
