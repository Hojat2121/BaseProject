import { bootstrapApplication } from '@angular/platform-browser';
import { App } from './app/app';
import { importProvidersFrom, provideZoneChangeDetection } from '@angular/core';
import { HttpClientModule } from '@angular/common/http';
import { provideRouter } from '@angular/router';

import { routes } from './app/app.routes';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { provideAnimations } from '@angular/platform-browser/animations';  // ✅ این رو اضافه کن
import { provideToastr } from 'ngx-toastr';

bootstrapApplication(App, {
  providers: [
    provideZoneChangeDetection(),importProvidersFrom(HttpClientModule),
    provideRouter(routes),
    importProvidersFrom(NzModalModule),
    provideAnimations(),   // ✅ این رو اضافه کن
    provideToastr(), // 👈 ا
  ]
});
