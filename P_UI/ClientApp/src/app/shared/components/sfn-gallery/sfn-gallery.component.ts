import {
  AfterViewInit,
  ChangeDetectorRef,
  Component,
  Input,
  OnInit,
  EventEmitter,
  Output,
  ViewChild,
  ViewEncapsulation
} from '@angular/core';
import { SfnAlertService, SfnServerPortService } from '../../public-service';
import { SfnFileTypeService } from '../../public-service/sfnFileType';
import { SfnImageGalleryComponent } from '../sfn-image-gallery/sfn-image-gallery.component';
import { FilesService } from '../../../features/security/files/services/files.service';
import { FilesMainModel } from '../../../features/security/files/models/files-main-model';
import { EntityMultiRecordIDModel, ResponseModel } from '../../public-models';
import { SfnToolbarComponent } from '../sfn-toolbar/sfn-toolbar.component';

//import { SfnServerPortService, SfnAlertService } from 'src/app/shared/public-service';
//import { ResponseModel, EntityMultiRecordIDModel } from 'src/app/shared/public-models';
//import { FilesMainModel } from 'src/app/features/security/files/models';
//import { FilesService } from 'src/app/features/security/files/services';
//import { SfnFileTypeService } from '../../public-service/sfnFileType';

//import {
//  SfnImageGalleryComponent
//} from 'src/app/shared/sfn-image-gallery/sfn-image-gallery.component';

@Component({
  selector: 'sfn-gallery',
  standalone: true,
  imports: [
    SfnImageGalleryComponent,
    SfnToolbarComponent
  ],
  templateUrl: './sfn-gallery.component.html',
  styleUrls: ['./sfn-gallery.component.css'],
  encapsulation: ViewEncapsulation.None
})
export class SfnGalleryComponent implements OnInit, AfterViewInit {

  constructor(
    private cdr: ChangeDetectorRef,
    private sfnServerPortService: SfnServerPortService,
    private filesService: FilesService,
    private sfnAlertService: SfnAlertService,
    private sfnFileTypeService: SfnFileTypeService
  ) { }

  // -----------------------------------------
  // وضعیت کامپوننت
  // -----------------------------------------

  toolbarChanging = false;

  disabled = false;

  @Input('disabled')
  set disabledInner(value: boolean) {
    this.disabled = value;

    if (this.toolbars.length > 0 && !this.toolbarChanging) {
      this.resetToolbar();
    }
  }

  dataSource: FilesMainModel[] = [];

  currentFile: FilesMainModel | null = null;

  mainModel: FilesMainModel = new FilesMainModel();

  // -----------------------------------------
  // تنظیمات گالری
  // -----------------------------------------

  @Input('height')
  set heightInner(value: number | string) {
    this.galleryHeight = value;
  }

  galleryHeight: number | string = 300;

  @Input() slideshowDelay: number = 2000;
  @Input() loop = true;
  @Input() showIndicator = true;
  @Input() showNavButtons = true;
  @Input() stretchImages = true;
  @Input() max = 999999999;

  @ViewChild(SfnImageGalleryComponent)
  gallery?: SfnImageGalleryComponent;

  // -----------------------------------------
  // مدل فیلتر
  // -----------------------------------------

  filterModelImported: FilesMainModel = new FilesMainModel();

  filterModel: FilesMainModel = new FilesMainModel();

  @Input('filterModel')
  set filterModelInner(value: FilesMainModel) {
    this.filterModelImported = value ?? new FilesMainModel();
  }

  @Input('baseTableRecordID')
  set baseTableRecordIDInner(value: string | null) {
    this.filterModel.baseTableRecordID = value;
    this.refresh();
  }

  //@Input('baseTableRecordName')
  //set baseTableRecordNameInner(value: string) {
  //  this.filterModel.baseTableRecordName = value;
  //}

  @Input('baseTableName')
  set baseTableNameInner(value: string | null) {
    this.filterModel.baseTableName = value;
  }

  @Input('searchValue')
  set searchValueInner(value: string) {
    this.filterModel.searchValue = value;
  }

  @Input('viewFilterName')
  set viewFilterNameInner(value: string) {
    this.filterModel.viewFilterName = value;
  }

  @Input('applyFilterModel')
  set applyFilterModelInner(value: boolean) {
    if (!value) {
      return;
    }

    this.filterModel = Object.assign(
      new FilesMainModel(),
      this.filterModelImported
    );

    this.applyFilterModelChange.emit(false);
    this.filterModelChange.emit(this.filterModel);

    this.refresh();
  }

  @Output() applyFilterModelChange = new EventEmitter<boolean>();

  @Output() filterModelChange = new EventEmitter<FilesMainModel>();

  setFilterModel(filterModel: FilesMainModel): void {
    this.filterModel = Object.assign(
      new FilesMainModel(),
      filterModel
    );

    this.filterModelChange.emit(this.filterModel);

    this.refresh();
  }

  // -----------------------------------------
  // چرخه حیات
  // -----------------------------------------

  ngOnInit(): void {
    this.resetToolbar();
  }

  ngAfterViewInit(): void {
    this.refresh();
  }

  // -----------------------------------------
  // انتخاب تصویر در گالری جدید
  // -----------------------------------------

  onChange(index: number): void {
    this.currentFile = this.dataSource[index] ?? null;
  }

  private selectGalleryImage(index: number): void {
    if (!this.dataSource.length) {
      this.currentFile = null;
      return;
    }

    const safeIndex = Math.min(
      Math.max(index, 0),
      this.dataSource.length - 1
    );

    this.currentFile = this.dataSource[safeIndex];

    this.gallery?.selectImage(safeIndex);
  }

  // -----------------------------------------
  // بارگذاری فایل‌ها
  // -----------------------------------------

  loadData(): void {
    this.refresh();
  }


  refresh(): void {
    this.dataSource = [];
    this.currentFile = null;

    this.sfnServerPortService
      .post(this.filesService.listUrl, this.filterModel)
      .then((data: ResponseModel | null) => {

        this.dataSource = this.ngxGalleryDataSourceMapper(
          data?.selectedList ?? []
        );

        if (data?.resultTypeCode === 0) {
          const selectedList: FilesMainModel[] =
            data.selectedList ?? [];

          this.dataSource =
            this.ngxGalleryDataSourceMapper(selectedList);

          if (this.dataSource.length > 0) {
            this.selectGalleryImage(0);
          } else {
            this.currentFile = null;
          }
        }

        this.updateToolbarVisibility();
        this.cdr.detectChanges();



      })
      .catch(() => {
        this.dataSource = [];
        this.currentFile = null;
        this.updateToolbarVisibility();
        this.cdr.detectChanges();
      });
  }

  clientRefresh(): void {
    this.dataSource = [...this.dataSource];

    this.updateToolbarVisibility();
    this.cdr.detectChanges();
  }

  private updateToolbarVisibility(): void {
    if (this.toolbars.length === 0) {
      return;
    }

    this.toolbars[0].hidden =
      this.dataSource.length >= this.max;
  }

  // -----------------------------------------
  // تبدیل اطلاعات فایل به تصویر گالری
  // -----------------------------------------





  ngxGalleryDataSourceMapper(
    selectedList: FilesMainModel[]
  ): FilesMainModel[] {

    return (selectedList ?? []).map((selectedFile) => {

      const file = Object.assign(
        new FilesMainModel(),
        selectedFile
      );

      const base64 = String(file.systemFileBase64 ?? '').trim();

      let imageUrl = '';

      if (base64) {

        if (base64.startsWith('data:image/')) {
          imageUrl = base64;
        } else {

          let mimeType = 'image/jpeg';

          if (base64.startsWith('iVBORw0KGgo')) {
            mimeType = 'image/png';
          } else if (base64.startsWith('R0lGOD')) {
            mimeType = 'image/gif';
          } else if (base64.startsWith('UklGR')) {
            mimeType = 'image/webp';
          }

          imageUrl = `data:${mimeType}; base64, ${base64} `;
        }
      }

      return {
        ...file,
        big: imageUrl,
        medium: imageUrl,
        small: imageUrl,
        thumbnail: imageUrl,
        description: file.description || file.filesName || ''
      } as FilesMainModel;
    });
  }




  private getImageMimeType(
    fileType: string,
    base64: string
  ): string {

    const mimeTypes: { [key: string]: string } = {
      png: 'image/png',
      jpg: 'image/jpeg',
      jpeg: 'image/jpeg',
      ico: 'image/x-icon',
      gif: 'image/gif',
      bmp: 'image/bmp',
      webp: 'image/webp',
      svg: 'image/svg+xml'
    };

    if (mimeTypes[fileType]) {
      return mimeTypes[fileType];
    }

    // تشخیص نوع تصویر از ابتدای Base64
    if (base64.startsWith('/9j/')) {
      return 'image/jpeg';
    }

    if (base64.startsWith('iVBORw0KGgo')) {
      return 'image/png';
    }

    if (base64.startsWith('R0lGOD')) {
      return 'image/gif';
    }

    if (base64.startsWith('UklGR')) {
      return 'image/webp';
    }

    return 'application/octet-stream';
  }


  // -----------------------------------------
  // نوار ابزار
  // -----------------------------------------

  toolbars: any[] = [];

  resetToolbar(): void {
    this.toolbarChanging = true;

    this.toolbars = [

      // افزودن فایل
      {
        title: 'فایل جدید',
        icon: 'fas fa-plus',
        hidden: this.disabled,

        onClick: () => {
          debugger;
          this.filesService.showForm({ ...this.filterModel, recordID: null }, this, false);


          //this.filesService.showForm(
          //  Object.assign({}, this.filterModel),
          //  null,
          //  (data: any) => {

          //    if (data?.command !== 'Insert' || !data.model) {
          //      return;
          //    }

          //    const file = this.prepareFileForGallery(
          //      data.model
          //    );

          //    this.dataSource = [
          //      ...this.dataSource,
          //      file
          //    ];

          //    this.selectGalleryImage(
          //      this.dataSource.length - 1
          //    );

          //    this.updateToolbarVisibility();
          //    this.cdr.detectChanges();
          //  }
          //);
        }
      },

      // ویرایش فایل
      {
        title: 'ویرایش فایل',
        icon: 'fas fa-pen',
        hidden: this.disabled,

        onClick: () => {
          if (!this.currentFile) {
            this.filesService.showForm({ ...this.filterModel, isActive: true }, this, false);

            //this.sfnAlertService.alert(
            //  'فایلی جهت ویرایش انتخاب نشده است.',
            //  'Error'
            //);
            //return;
          }

          //this.currentFile.baseTableRecordName =
          //  this.filterModel.baseTableRecordName;

          //this.filesService.showForm(
          //  this.currentFile,
          //  null,
          //  (data: any) => {

          //    if (data?.command !== 'Update' || !data.model) {
          //      return;
          //    }

          //    const file = this.prepareFileForGallery(
          //      data.model
          //    );

          //    const index = this.dataSource.findIndex(
          //      item => item.recordID === file.recordID
          //    );

          //    if (index < 0) {
          //      return;
          //    }

          //    this.dataSource = this.dataSource.map(
          //      (item, itemIndex) =>
          //        itemIndex === index ? file : item
          //    );

          //    this.clientRefresh();
          //    this.selectGalleryImage(index);
          //  }
          //);
        }
      },

      // حذف فایل
      {
        title: 'حذف فایل',
        icon: 'fas fa-trash-alt',
        hidden: this.disabled,

        onClick: () => {
          if (!this.currentFile) {
            this.sfnAlertService.alert(
              'فایلی جهت حذف انتخاب نشده است.',
              'Error'
            );
            return;
          }

          const fileRecordID = this.currentFile.recordID;

          //const fileDeleteModel: EntityMultiRecordIDModel = {
          //  recordIDs: [fileRecordID]
          //};

          this.sfnAlertService.alertYesNo(
            'آیا برای حذف فایل مطمئن هستید؟',
            () => {

              this.filesService
                .deleteFiles(fileRecordID)
                .then((result: any) => {

                  this.sfnAlertService.alert(result);

                  if (result.resultTypeCode !== 0) {
                    return;
                  }

                  const deletedIndex =
                    this.dataSource.findIndex(
                      item => item.recordID === fileRecordID
                    );

                  this.dataSource = this.dataSource.filter(
                    item => item.recordID !== fileRecordID
                  );

                  if (this.dataSource.length > 0) {
                    this.selectGalleryImage(
                      Math.min(
                        Math.max(deletedIndex, 0),
                        this.dataSource.length - 1
                      )
                    );
                  } else {
                    this.currentFile = null;
                  }

                  this.clientRefresh();
                });

            },
            'question'
          );
        }
      },

      // دریافت فایل
      {
        title: 'دریافت فایل',
        icon: 'fas fa-file-download',

        onClick: () => {
          if (!this.currentFile) {
            this.sfnAlertService.alert(
              'فایلی جهت دریافت انتخاب نشده است.',
              'Error'
            );
            return;
          }

          this.filesService.downloadFiles(this.currentFile);
        }
      },

      // بارگذاری مجدد
      {
        title: 'بارگذاری',
        icon: 'fas fa-sync-alt',

        onClick: () => {
          this.refresh();
        }
      },

      // نمایش بزرگ تصویر
      {
        title: 'بزرگنمایی',
        icon: 'fa fa-search-plus',

        onClick: () => {
          if (!this.currentFile) {
            this.sfnAlertService.alert(
              'فایلی جهت نمایش انتخاب نشده است.',
              'Error'
            );
            return;
          }

          //this.sfnAlertService.showImage(
          //  this.currentFile.big
          //);
        }
      }

    ];

    this.toolbarChanging = false;
    this.cdr.detectChanges();
  }

  // -----------------------------------------
  // آماده‌سازی فایل برای نمایش
  // -----------------------------------------

  private prepareFileForGallery(
    source: FilesMainModel
  ): FilesMainModel {

    const file = Object.assign(
      new FilesMainModel(),
      source
    );

    file.description = file.filesName;
    //file.label = file._Description;

    //file.small = file.systemFileBase64Image;
    //file.medium = file.systemFileBase64Image;
    //file.big = file.systemFileBase64Image;

    return file;
  }
}
