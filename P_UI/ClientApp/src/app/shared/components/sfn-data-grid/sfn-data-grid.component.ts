import { Component, Input, OnInit, OnDestroy, ChangeDetectorRef, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AgGridModule } from 'ag-grid-angular';
import { ModuleRegistry, AllCommunityModule } from 'ag-grid-community';
import { SfnServerPortService } from '../../public-service';
import { ResponseModel } from '../../public-models';
import { Subscription } from 'rxjs';
import { AppConfigService } from '../../public-service/sfnAppConfigService';

ModuleRegistry.registerModules([AllCommunityModule]);

@Component({
  selector: 'sfn-data-grid',
  standalone: true,
  imports: [CommonModule, AgGridModule],
  templateUrl: './sfn-data-grid.component.html',
})
export class SfnDataGridComponent implements OnInit, OnDestroy {

  constructor(
    private sfnServerPortService: SfnServerPortService,
    private appConfigService: AppConfigService,
    private cdr: ChangeDetectorRef // ⬅ اضافه شده
  ) { }

  @Input() columns: any[] = [];
  @Input() apiUrl!: string;
  @Input() filterModel!: any;
  @Output() rowSelected = new EventEmitter<any>();

  rowData: any[] | null = [];

  @Input() defaultColDef: any = {
    sortable: true,
    filter: false,
    resizable: true,
    flex: 1,
    //rowBorder: true  // اضافه کردن خط بین ردیف‌ها و ستون‌ها
  };

  theme: 'light' | 'dark' = 'light';
  private themeSubscription?: Subscription;
  searchText: string | null = '';

  ngOnInit(): void {
    this.theme = this.appConfigService.currentTheme;

    this.themeSubscription = this.appConfigService.theme$.subscribe(theme => {
      this.theme = theme;
      this.cdr.detectChanges(); // ⬅ اضافه شده برای بروزرسانی DOM

    });





    if (this.apiUrl) {
      this.sfnServerPortService.post(this.apiUrl, this.filterModel, true)
        .then((data: ResponseModel | null) => {
          this.rowData = data?.selectedList ?? [];
          this.cdr.detectChanges();  // اطمینان از آپدیت grid بعد از دریافت داده‌ها

          if (this.theme == 'dark') {
            this.theme = 'light'; setTimeout(() => { this.theme = 'dark' }, 20);

          }
          else {
            this.theme = 'dark'; setTimeout(() => { this.theme = 'light' }, 20);
          }



        });
    }
  }

  ngOnDestroy(): void {
    this.themeSubscription?.unsubscribe();
  }


  onSearch() {
    //this.gridApi.setQuickFilter(this.searchText);
  }

  onRowSelected(event: any) {
    debugger;
    if (event.selectedNodes[0].data) {
      this.rowSelected.emit(event.selectedNodes[0].data);
    }
  }
}
