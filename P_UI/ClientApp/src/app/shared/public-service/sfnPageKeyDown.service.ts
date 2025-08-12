import { Injectable } from '@angular/core';
//import { TabsComponent } from '../../tabs/tabs.component';

@Injectable({
  providedIn: 'root'
})

export class SfnPageKeyDownService {
  constructor(
    //private tabsComponent: TabsComponent
  ) { }

  onPageKeyDownManage(event:any) {
    //this.tabsComponent.onPageKeyDown(event);

    switch (event.code) {
      case 'Escape':
        var elements = document.getElementsByClassName('hiddenByEscKey')
        for (var i = 0; i < elements.length; i++) {
          let currentElement: any = elements[i];
          currentElement.style.display = 'none';
        }
        break;
      case 'Enter':
        break;
      default:
    }
  }
}
