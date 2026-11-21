import { SfnButtonComponent } from "./sfn-button/sfn-button.component";
import { SfnDateBoxComponent } from "./sfn-date-box/sfn-date-box.component";
import { SfnFileUploaderComponent } from "./sfn-file-uploader/sfn-file-uploader.component";
import { SfnGalleryComponent } from "./sfn-gallery/sfn-gallery.component";
import { SfnImageGalleryComponent } from "./sfn-image-gallery/sfn-image-gallery.component";
import { SfnSwitchComponent } from "./sfn-switch/sfn-switch.component";
import { SfnTabComponent } from "./sfn-tab/sfn-tab.component";
import { SfnTabsComponent } from "./sfn-tabs/sfn-tabs.component";
import { SfnTextAreaComponent } from "./sfn-text-area/sfn-text-area.component";
import { SfnTextBoxComponent } from "./sfn-text-box/sfn-text-box.component";

export const SFN_FORM_ELEMENTS = [
  SfnTextAreaComponent,
  SfnTextBoxComponent,
  SfnButtonComponent,
  SfnSwitchComponent,
  SfnTabComponent,
  SfnTabsComponent,
  SfnDateBoxComponent,
  SfnImageGalleryComponent,
  SfnGalleryComponent,
  SfnFileUploaderComponent
] as const;
