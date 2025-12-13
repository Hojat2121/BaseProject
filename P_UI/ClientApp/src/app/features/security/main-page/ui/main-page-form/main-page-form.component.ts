import { Component, HostListener } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { NzLayoutModule } from 'ng-zorro-antd/layout';
import {   NzMenuModule } from 'ng-zorro-antd/menu';
import { NzSwitchModule } from 'ng-zorro-antd/switch';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { MenuMainModel } from '../../../menu/models';
import { MenuService } from '../../../menu/services';
import { EntityShowManagmentService } from '../../../../../shared/components/sfn-tab-container/sfn-entity-show-managment-service';
import { TabContainerComponent } from '../../../../../shared/components/sfn-tab-container/tab/sfn-tab-container.component';
import { ModalContainerComponent } from '../../../../../shared/components/sfn-tab-container/modal/modal-container.component';
import { SubSystemMainModel } from '../../../subSystem/models';
import { NzDrawerModule } from 'ng-zorro-antd/drawer';
import { SubSystemSelectComponent } from '../../../subSystem/ui/sub-system-select/sub-system-select.component';
import { AppConfigService } from '../../../../../shared/public-service/sfnAppConfigService';
import { SfnAlertService } from '../../../../../shared/public-service';
import { ResponseModel } from '../../../../../shared/public-models';

@Component({
  selector: 'app-main-page',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    NzLayoutModule,

    NzMenuModule,


    NzSwitchModule,
    NzIconModule,
    //SubSystemFormComponent,
    SubSystemSelectComponent,

    TabContainerComponent,
    ModalContainerComponent,
    NzDrawerModule
  ],
  templateUrl: './main-page-form.component.html',
  styleUrls: ['./main-page-form.component.css']
})

export class MainPageFormComponent {
  constructor(
    public appConfig: AppConfigService,
    public menuService: MenuService,
    public sfnAlertService: SfnAlertService,
    public entityShowManagmentService: EntityShowManagmentService
    
  ) {

  }

  ngOnInit(): void {
    // مقدار اولیه تم را ست کن
    this.isDark = this.appConfig.currentTheme === 'dark';

    // سابسکرایب به تغییرات تم
    this.appConfig.theme$.subscribe(theme => {
      this.isDark = theme === 'dark';
    });
  }
  ngModelValue: any = 'b052b3b3-7cb8-4aeb-b3b3-748ca965bed5';
  menus: any = [];

  isDark = false;
  isCollapsed = true;  // true یعنی بسته
  isMobile = window.innerWidth < 768;
  selectedMenu: string = '';
  menuItems: any[] = [];

  toggleTheme(): void {
    // isDark همین الان به مقدار جدید تغییر کرده، پس نیازی به معکوس کردن نیست
    this.appConfig.setTheme(this.isDark ? 'dark' : 'light');
  }

  onselectedSubSystem(selectedItem: any): void {
    if (selectedItem != null) {
      let menuMainModel = new MenuMainModel();
      menuMainModel.subSystemRecordID = selectedItem.recordID;
      menuMainModel.pageSize = 999999;
      //this.subSystemEnName = selectedItem._Description;


      //if (selectedItem._Description == 'AccSubSystem') {
      //  let fiscalYearMainModel: FiscalYearMainModel = new FiscalYearMainModel();
      //  fiscalYearMainModel.alwaysFilterName = 'GetLastYear'
      //  this.fiscalYearService.getFiscalYearList(fiscalYearMainModel).then((responseModel: ResponseModel) => {
      //    if (responseModel.resultTypeCode == 0) {
      //      this.defaultFiscalYearRecordID = responseModel.selectedList[0].recordID;
      //      this.browserStorageService.setSession('defaultFiscalYearRecordID', responseModel.selectedList[0].recordID);

      //    }
      //  });

      //}

      this.menuService.getPageMenu(menuMainModel).then((data: ResponseModel) => {
        debugger;
        if (data.resultTypeCode == 0)
        {
          //this.menus = data.selectedList;
          this.menuItems = data.selectedList;
        }
        else
          this.sfnAlertService.alert(data);
      })


    }
  }




  onMenuClick(item: any) {
    const subSystemMainModel = new SubSystemMainModel();
    this.entityShowManagmentService.showTabOrModal({
      isShowInTab: item.isShowInTab ?? 1,
      title: item.title,
      componentName: item.showModalModel.componentName,
      mainModel: JSON.parse(item.mainModelstr) ?? subSystemMainModel
    });
  }


  @HostListener('window:resize')
  onResize() {
    this.isMobile = window.innerWidth < 768;
    if (!this.isMobile) this.isCollapsed = false; // دسکتاپ همیشه باز
    if (this.isMobile) this.isCollapsed = true;   // موبایل بسته
  }

}
