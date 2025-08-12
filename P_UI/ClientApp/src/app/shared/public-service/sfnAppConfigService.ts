import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class AppConfigService {
  tabPosition: 'top' | 'bottom' | 'left' | 'right' = 'top';
  nzType: 'line' | 'card' | 'editable-card' = 'line';

  private _theme$ = new BehaviorSubject<'light' | 'dark'>('light');
  theme$ = this._theme$.asObservable();

  setTheme(theme: 'light' | 'dark') {
    this._theme$.next(theme);
    document.body.classList.toggle('dark', theme === 'dark');
    document.body.classList.toggle('light', theme === 'light');
  }

  get currentTheme(): 'light' | 'dark' {
    return this._theme$.getValue();
  }
}
