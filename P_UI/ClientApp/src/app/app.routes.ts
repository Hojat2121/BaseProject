import { Routes } from '@angular/router';
import { MainPageFormComponent } from './features/security/main-page/ui/main-page-form/main-page-form.component';
import { LoginFormComponent } from './features/security/login/ui/login-form/login-form.component';

export const routes: Routes = [
  { path: '', component: LoginFormComponent }, // صفحه پیش‌فرض
  {
    path: 'main-page-form',
    component: MainPageFormComponent
  }
];
