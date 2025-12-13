import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { ComponentRegistry } from './component-registry';
import { SubSystemMainModel } from '../../../features/security/subSystem/models';

export interface TabOrModalItem {
  id: string;
  title: string;
  component: any;
  mainModel?: any;
  parentList?: any;
}

@Injectable({ providedIn: 'root' })
export class EntityShowManagmentService {
  private tabs: TabOrModalItem[] = [];
  private tabs$ = new BehaviorSubject<TabOrModalItem[]>([]);
  getTabs() {
    return this.tabs$.asObservable();
  }

  private modals: TabOrModalItem[] = [];
  private modals$ = new BehaviorSubject<TabOrModalItem[]>([]);
  getModals() {
    return this.modals$.asObservable();
  }

  async showTabOrModal(data: {
    isShowInTab: boolean;
    title: string;
    componentName: string;
    parentList?: any;
    mainModel?: any;
  }) {
    const comp = await ComponentRegistry[data.componentName]();
    if (!comp) {
      console.error(`کامپوننت ${data.componentName} پیدا نشد!`);
      return;
    }

    const item: TabOrModalItem = {
      id: crypto.randomUUID(),
      title: data.title,
      component: comp,
      mainModel: data.mainModel,
      parentList: data.parentList
    };

    if (data.isShowInTab) {
      this.tabs.push(item);
      this.tabs$.next([...this.tabs]);
    } else {
      this.modals.push(item);
      this.modals$.next([...this.modals]);
    }
  }

  closeTab(id: string) {
    this.tabs = this.tabs.filter(t => t.id !== id);
    this.tabs$.next([...this.tabs]);
  }

  closeModal(id: string) {
    this.modals = this.modals.filter(m => m.id !== id);
    this.modals$.next([...this.modals]);
  }

  clearTabs() {
    this.tabs = [];
    this.tabs$.next([]);
  }
}
