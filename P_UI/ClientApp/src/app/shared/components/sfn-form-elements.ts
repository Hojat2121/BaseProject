import { SfnButtonComponent } from "./sfn-button/sfn-button.component";
import { SfnSwitchComponent } from "./sfn-switch/sfn-switch.component";
import { SfnTextAreaComponent } from "./sfn-text-area/sfn-text-area.component";
import { SfnTextBoxComponent } from "./sfn-text-box/sfn-text-box.component";

export const SFN_FORM_ELEMENTS = [
  SfnTextAreaComponent,
  SfnTextBoxComponent,
  SfnButtonComponent,
  SfnSwitchComponent,
] as const;
