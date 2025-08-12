// src/app/shared/components/sfn-tab-container/component-registry.ts

import { SubSystemFormComponent } from "../../../features/security/subSystem/ui/sub-system-form/sub-system-form.component";
import { SubSystemListComponent } from "../../../features/security/subSystem/ui/sub-system-list/sub-system-list.component";

export const ComponentRegistry: { [key: string]: any } = {
  'sub-system-form': SubSystemFormComponent,
  'subSystem-list-shell': SubSystemListComponent,
  // اینجا می‌تونی فرم‌های دیگه هم اضافه کنی
};
