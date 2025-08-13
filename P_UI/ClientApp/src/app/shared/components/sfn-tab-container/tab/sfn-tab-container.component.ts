// src/app/shared/components/sfn-tab-container/sfn-tab-container.component.ts
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { EntityShowManagmentService, TabOrModalItem } from '../sfn-entity-show-managment-service';

@Component({
  selector: 'sfn-tab-container',
  standalone: true,
  imports: [CommonModule, NzTabsModule],
  templateUrl: './sfn-tab-container.component.html',
  styleUrls: ['./sfn-tab-container.component.css']
})
export class TabContainerComponent implements OnInit {
  tabs: TabOrModalItem[] = [];
  selectedIndex = 0;

  constructor(private entityShowManagmentService: EntityShowManagmentService) { }

  ngOnInit(): void {
    debugger;
    this.entityShowManagmentService.getTabs().subscribe(tabs => {
      this.tabs = tabs;
      this.selectedIndex = tabs.length;
    });
  }

  closeAllTabs() {
    this.entityShowManagmentService.clearTabs();
    this.tabs = [];
    this.selectedIndex = 0;
  }

  closeTab(item: any) {
    this.tabs.splice(item.index - 1, 1);
    if (this.selectedIndex >= this.tabs.length) {
      this.selectedIndex = this.tabs.length;
    }
  }
}
