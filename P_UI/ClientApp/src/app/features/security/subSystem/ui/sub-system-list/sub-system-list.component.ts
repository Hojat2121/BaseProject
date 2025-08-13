import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { SfnDataGridComponent } from '../../../../../shared/components/sfn-data-grid/sfn-data-grid.component';
import { SubSystemService } from '../../services';
import { SubSystemMainModel } from '../../models';
import { SfnToolbarComponent } from '../../../../../shared/components/sfn-toolbar/sfn-toolbar.component';
import { SfnSearchBoxComponent } from '../../../../../shared/components/sfn-search-box/sfn-search-box.component';

@Component({
  selector: 'app-sub-system-list',
  standalone: true,
  imports: [CommonModule, SfnDataGridComponent, SfnToolbarComponent, SfnSearchBoxComponent],
  templateUrl: './sub-system-list.component.html'
})
export class SubSystemListComponent implements OnInit {
  apiUrl: string  = '';
  searchValue: string = '';
  selectedRow: any = null;

  columns = [
    { field: 'subSystemName', headerName: 'نام زیرسیستم', width: 150 },
    { field: 'persianCreateByDate', headerName: 'تاریخ ایجاد', width: 150 },
    { field: 'modifyByName', headerName: 'کاربر ویرایش کننده', width: 150 },
    { field: 'showIndex', headerName: 'ردیف نمایش', width: 150 },
    { field: 'persianModifyByDate', headerName: 'تاریخ ویرایش', width: 150 },
    { field: 'createByName', headerName: 'کاربر ایجاد کننده', width: 150 },
    { field: '_Description', headerName: 'توضیحات', width: 150 },
  ];
  filterModel: SubSystemMainModel = new SubSystemMainModel();

  @Input() mainModel: SubSystemMainModel = new SubSystemMainModel();
  @Output() mainModelChange = new EventEmitter();

  constructor(private subSystemService: SubSystemService) { }

  ngOnInit(): void {
    this.apiUrl = this.subSystemService.listUrl;
    this.filterModel = new SubSystemMainModel();
  }


  toolbars = [
    {
      title: 'جدید',
      icon: 'fas fa-plus',
      iconColor: null,
      onClick: () => { }
    },
    {
      title: 'ویرایش',
      icon: 'fas fa-pen',
      iconColor: null,
      onClick: () => {
        debugger;
        if (!this.selectedRow) {
          alert('لطفا یک رکورد را برای ویرایش انتخاب کنید.');
          return;
        }
        this.subSystemService.showForm(this.selectedRow,null,true);
      }
    },
    {
      title: 'حذف',
      icon: 'fas fa-trash-alt',
      iconColor: null,
      onClick: () => { }
    },
    {
      title: 'بارگزاری',
      icon: 'fas fa-sync-alt',
      iconColor: null,
      onClick: () => { }
    }
  ];

  onRowSelected(row: any) {
    debugger;
    this.selectedRow = row;
  }

  openEditTab(row: any) {
    // اینجا باید کد باز کردن تب جدید یا نمایش فرم ویرایش رو بنویسی
    console.log('ویرایش رکورد:', row);
    // مثلا باز کردن یک تب یا نمایش فرم مودال
  }

}
