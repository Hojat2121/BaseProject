import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { ComponentRegistry } from './component-registry';

export interface TabItem {
  id: string;
  title: string;
  component: any;
  mainModel: any;
}

export interface componentUI {
  isShowInTab: boolean;
  componentName: string;
  title: string;
  mainModel: any;
}

@Injectable({ providedIn: 'root' })
export class EntityShowManagmentService {
  private tabs: TabItem[] = [];
  private tabs$ = new BehaviorSubject<TabItem[]>([]);

  getTabs() {
    return this.tabs$.asObservable();
  }

  showTabOrModal(componentUIModel: componentUI) {
    if (componentUIModel.isShowInTab) {
      const completeTab: TabItem = {
        id: crypto.randomUUID(),
        title: componentUIModel.title ?? 'بدون عنوان',
        component: ComponentRegistry[componentUIModel.componentName],
        mainModel: componentUIModel.mainModel ?? { mainModel: {} }
      };
      this.addTab(completeTab) 
    }
  }

 addTab(tab:  TabItem) {
    // اگر میخوای تکراری نباشه این کامنت رو بردار
    // if (!this.tabs.find(t => t.path === tab.path)) {
    //if (tab.data == null || tab.data.ma)
    //const completeTab: TabItem = {
    //  id: tab.id ?? crypto.randomUUID(),
    //  title: tab.title ?? 'بدون عنوان',
    //  component: tab.component ?? null,
    //  mainModel: tab.mainModel ?? { mainModel: {} }
    //};
   this.tabs.push(tab);
    this.tabs$.next(this.tabs);

    // }
  }

  removeTab(id: string) {
    this.tabs = this.tabs.filter(t => t.id !== id);
    this.tabs$.next(this.tabs);
  }

  clearTabs() {
    this.tabs = [];
    this.tabs$.next(this.tabs);
  }
}
