import {
  Component,
  EventEmitter,
  Input,
  OnInit,
  Output
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import {
  CdkDragDrop,
  DragDropModule,
  moveItemInArray,
  transferArrayItem
} from '@angular/cdk/drag-drop';

import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzModalModule } from 'ng-zorro-antd/modal';

import { EntityFieldMainModel } from '../../../entityField/models/entityField-main-model';


// =========================================================
// Form Designer Models
// =========================================================

export interface FormDesignerColumn {

  columnIndex: number;

  /**
   * Bootstrap 5
   *
   * col-lg-X
   * col-md-X
   * col-sm-X
   *
   * col-xs در Bootstrap 5 وجود ندارد
   * و colXs به صورت col-X استفاده می‌شود.
   */
  colLg: number;
  colMd: number;
  colSm: number;
  colXs: number;

  /**
   * خود EntityFieldMainModel
   *
   * هیچ مدل واسطی برای Field نداریم.
   */
  fields: EntityFieldMainModel[];
}


export interface FormDesignerRow {

  rowIndex: number;

  columnCount: number;

  columns: FormDesignerColumn[];
}


export interface FormDesignerTab {

  tabRecordID: string;

  tabName: string;

  tabIndex: number;

  rows: FormDesignerRow[];
}


interface ColumnSettingsModel {

  colLg: number;
  colMd: number;
  colSm: number;
  colXs: number;
}


// =========================================================
// Component
// =========================================================

@Component({

  selector: 'entity-formDesigner',

  standalone: true,

  imports: [
    CommonModule,
    FormsModule,
    DragDropModule,
    NzSelectModule,
    NzModalModule
  ],

  templateUrl: './entity-formDesigner.component.html',

  styleUrls: [
    './entity-formDesigner.component.css'
  ]
})
export class EntityFormDesignerComponent implements OnInit {


  // ---------------------------------------------------------
  // Inputs
  // ---------------------------------------------------------

  @Input()
  entityRecordID: string | null = null;


  @Input()
  entityFields: EntityFieldMainModel[] = [];


  private _tabs: FormDesignerTab[] = [];


  @Input()
  set tabs(
    value: string | FormDesignerTab[] | null
  ) {
    debugger;
    if (!value) {

      this._tabs = [];

      this.updateDropListIds();

      return;
    }


    let parsedValue: any = value;


    // اگر JSON به صورت string آمده
    if (typeof value === 'string') {

      try {

        parsedValue = JSON.parse(value);

      }
      catch {

        this._tabs = [];

        this.updateDropListIds();

        return;
      }
    }


    // اگر ساختار JSON به صورت
    // { tabs: [...] }
    // باشد، خود آرایه tabs را استخراج کن
    if (
      !Array.isArray(parsedValue) &&
      Array.isArray(parsedValue?.tabs)
    ) {

      parsedValue = parsedValue.tabs;
    }


    // در نهایت باید حتماً آرایه باشد
    if (!Array.isArray(parsedValue)) {

      this._tabs = [];

      this.updateDropListIds();

      return;
    }


    this._tabs =
      this.normalizeTabs(parsedValue);


    this.updateAllIndexes();



    
  }

  refreshTabsField() {
    debugger;
    this._tabs.forEach(tab => {

      tab.rows.forEach(row => {

        row.columns.forEach(column => {

          column.fields.forEach(field => {
            debugger;
            const mainField = this.entityFields.find(
              x => x.recordID === field.recordID
            );

            
            if (!mainField)
              return;

            // مشخصات اصلی فیلد را از لیست اصلی به‌روز کن
            Object.assign(field, mainField);

          });

        });

      });

    });
  }

  get tabs(): FormDesignerTab[] {

    //this._tabs.forEach(tab => {

    //  tab.rows.forEach(row => {

    //    row.columns.forEach(column => {

    //      column.fields.forEach(field => {
    //        debugger;
    //        const mainField = this.entityFields.find(
    //          x => x.recordID === field.recordID
    //        );

    //        if (!mainField)
    //          return;

    //        // مشخصات اصلی فیلد را از لیست اصلی به‌روز کن
    //        Object.assign(field, mainField);

    //      });

    //    });

    //  });

    //});

    return this._tabs;
  }


  // ---------------------------------------------------------
  // Outputs
  // ---------------------------------------------------------

  @Output()
  tabsChange =
    new EventEmitter<FormDesignerTab[]>();


  // ---------------------------------------------------------
  // General state
  // ---------------------------------------------------------

  activeTabIndex = 0;


  columnCountList: number[] = [
    1,
    2,
    3,
    4,
    5,
    6
  ];


  /**
   * Bootstrap 5 width values
   */
  bootstrapWidthList: number[] = [
    1,
    2,
    3,
    4,
    5,
    6,
    7,
    8,
    9,
    10,
    11,
    12
  ];


  // ---------------------------------------------------------
  // Drag & Drop
  // ---------------------------------------------------------

  availableFieldsDropListId =
    'available-fields-drop-list';


  availableTabDropListId =
    'form-designer-tabs';


  allDropListIds: string[] = [];


  // ---------------------------------------------------------
  // Field selector
  // ---------------------------------------------------------

  fieldSelectorVisible = false;


  selectedRowIndex: number | null = null;


  selectedColumnIndex: number | null = null;


  selectedEntityField: EntityFieldMainModel | null = null;


  // ---------------------------------------------------------
  // Tab modal
  // ---------------------------------------------------------

  tabModalVisible = false;


  editingTab: FormDesignerTab | null = null;


  editingTabName = '';


  isNewTab = false;


  // ---------------------------------------------------------
  // Column settings modal
  // ---------------------------------------------------------

  columnSettingsVisible = false;


  selectedColumn: FormDesignerColumn | null = null;


  /**
   * برای جلوگیری از تغییر مستقیم ستون هنگام Cancel
   */
  columnSettingsModel:
    ColumnSettingsModel | null = null;


  // ---------------------------------------------------------
  // Lifecycle
  // ---------------------------------------------------------

  ngOnInit(): void {

    if (
      !this.tabs ||
      this.tabs.length === 0
    ) {

      this.initializeDesigner();

    }
    else {

      this.activeTabIndex = 0;

      this.updateAllIndexes();
    }
  }


  // ---------------------------------------------------------
  // Tabs change
  // ---------------------------------------------------------

  private emitTabsChange(): void {

    this.tabsChange.emit(this.tabs);
  }


  // ---------------------------------------------------------
  // Initialize
  // ---------------------------------------------------------

  initializeDesigner(): void {

    this._tabs = [];


    this.addTab(
      'اطلاعات اصلی',
      false
    );


    this.activeTabIndex = 0;


    this.updateAllIndexes();


    this.emitTabsChange();
  }


  // ---------------------------------------------------------
  // Active tab
  // ---------------------------------------------------------

  get activeTab(): FormDesignerTab | null {

    if (
      this.activeTabIndex < 0 ||
      this.activeTabIndex >= this.tabs.length
    ) {

      return null;
    }


    return this.tabs[
      this.activeTabIndex
    ];
  }


  get activeRows(): FormDesignerRow[] {

    return this.activeTab?.rows ?? [];
  }


  // ---------------------------------------------------------
  // Default Bootstrap widths
  // ---------------------------------------------------------

  private getDefaultColumnWidths(
    columnCount: number
  ): {
    colLg: number;
    colMd: number;
    colSm: number;
    colXs: number;
  } {

    switch (columnCount) {

      case 1:

        return {
          colLg: 12,
          colMd: 12,
          colSm: 12,
          colXs: 12
        };


      case 2:

        return {
          colLg: 6,
          colMd: 6,
          colSm: 12,
          colXs: 12
        };


      case 3:

        return {
          colLg: 4,
          colMd: 4,
          colSm: 12,
          colXs: 12
        };


      case 4:

        return {
          colLg: 3,
          colMd: 3,
          colSm: 6,
          colXs: 12
        };


      case 5:

        return {
          colLg: 2,
          colMd: 2,
          colSm: 6,
          colXs: 12
        };


      case 6:

        return {
          colLg: 2,
          colMd: 2,
          colSm: 4,
          colXs: 12
        };


      default: {

        const width =
          Math.max(
            1,
            Math.floor(
              12 / columnCount
            )
          );


        return {

          colLg: width,

          colMd: width,

          colSm: 12,

          colXs: 12
        };
      }
    }
  }


  // ---------------------------------------------------------
  // Create row
  // ---------------------------------------------------------

  createRow(
    columnCount: number,
    rowIndex: number
  ): FormDesignerRow {

    columnCount = Math.max(
      1,
      Math.min(
        6,
        Number(columnCount)
      )
    );


    const row: FormDesignerRow = {

      rowIndex,

      columnCount,

      columns: []
    };


    const widths =
      this.getDefaultColumnWidths(
        columnCount
      );


    for (
      let columnIndex = 0;
      columnIndex < columnCount;
      columnIndex++
    ) {

      row.columns.push({

        columnIndex,

        colLg: widths.colLg,

        colMd: widths.colMd,

        colSm: widths.colSm,

        colXs: widths.colXs,

        fields: []
      });
    }


    return row;
  }


  // ---------------------------------------------------------
  // Normalize width
  // ---------------------------------------------------------

  private normalizeWidth(
    value: any,
    defaultValue = 12
  ): number {

    const numberValue =
      Number(value);


    if (
      !Number.isFinite(numberValue) ||
      numberValue <= 0
    ) {

      return defaultValue;
    }


    return Math.min(
      12,
      Math.max(
        1,
        Math.round(numberValue)
      )
    );
  }


  // ---------------------------------------------------------
  // Normalize column
  // ---------------------------------------------------------

  private normalizeColumn(
    column: any,
    columnIndex: number,
    columnCount: number
  ): FormDesignerColumn {

    const defaultWidths =
      this.getDefaultColumnWidths(
        columnCount
      );


    return {

      columnIndex,

      colLg: this.normalizeWidth(
        column?.colLg,
        defaultWidths.colLg
      ),

      colMd: this.normalizeWidth(
        column?.colMd,
        defaultWidths.colMd
      ),

      colSm: this.normalizeWidth(
        column?.colSm,
        defaultWidths.colSm
      ),

      colXs: this.normalizeWidth(
        column?.colXs,
        defaultWidths.colXs
      ),

      fields:
        Array.isArray(column?.fields)
          ? column.fields as EntityFieldMainModel[]
          : []
    };
  }


  // ---------------------------------------------------------
  // Normalize tabs
  // ---------------------------------------------------------

  private normalizeTabs(
    value: any[]
  ): FormDesignerTab[] {

    return value.map(
      (
        tab: any,
        tabIndex: number
      ) => {

        const rawRows =
          Array.isArray(tab?.rows)
            ? tab.rows
            : [];


        const rows: FormDesignerRow[] =
          rawRows.map(
            (
              row: any,
              rowIndex: number
            ) => {

              const rawColumns =
                Array.isArray(row?.columns)
                  ? row.columns
                  : [];


              let columnCount =
                rawColumns.length;


              if (columnCount === 0) {

                columnCount =
                  Number(
                    row?.columnCount
                  ) || 1;
              }


              columnCount = Math.max(
                1,
                Math.min(
                  6,
                  columnCount
                )
              );


              let columns:
                FormDesignerColumn[];


              if (rawColumns.length > 0) {

                columns =
                  rawColumns.map(
                    (
                      column: any,
                      columnIndex: number
                    ) =>
                      this.normalizeColumn(
                        column,
                        columnIndex,
                        columnCount
                      )
                  );

              }
              else {

                columns =
                  this.createRow(
                    columnCount,
                    rowIndex
                  ).columns;
              }


              return {

                rowIndex,

                columnCount:
                  columns.length,

                columns
              };
            }
          );


        return {

          tabRecordID:
            tab?.tabRecordID ||
            this.generateID(),

          tabName:
            tab?.tabName ||
            `تب ${tabIndex + 1}`,

          tabIndex,

          rows
        };
      }
    );
  }


  // ---------------------------------------------------------
  // Add tab
  // ---------------------------------------------------------

  addTab(
    tabName: string = 'تب جدید',
    activate: boolean = true
  ): void {

    const tab: FormDesignerTab = {

      tabRecordID:
        this.generateID(),

      tabName,

      tabIndex:
        this.tabs.length,

      rows: []
    };


    tab.rows.push(
      this.createRow(
        3,
        0
      )
    );


    this.tabs.push(tab);


    this.updateAllIndexes();


    if (activate) {

      this.activeTabIndex =
        this.tabs.length - 1;
    }


    this.emitTabsChange();
  }


  // ---------------------------------------------------------
  // Select tab
  // ---------------------------------------------------------

  selectTab(
    tabIndex: number
  ): void {

    if (
      tabIndex < 0 ||
      tabIndex >= this.tabs.length
    ) {

      return;
    }


    this.activeTabIndex =
      tabIndex;
  }


  // ---------------------------------------------------------
  // New tab
  // ---------------------------------------------------------

  openNewTab(): void {

    this.editingTab = null;


    this.editingTabName =
      `تب ${this.tabs.length + 1}`;


    this.isNewTab = true;


    this.tabModalVisible = true;
  }


  // ---------------------------------------------------------
  // Edit tab
  // ---------------------------------------------------------

  openEditTab(
    tab: FormDesignerTab
  ): void {

    this.editingTab = tab;


    this.editingTabName =
      tab.tabName;


    this.isNewTab = false;


    this.tabModalVisible = true;
  }


  // ---------------------------------------------------------
  // Save tab
  // ---------------------------------------------------------

  saveTab(): void {

    const name =
      this.editingTabName?.trim();


    if (!name) {

      return;
    }


    if (this.isNewTab) {

      this.addTab(
        name,
        true
      );

    }
    else if (this.editingTab) {

      this.editingTab.tabName =
        name;


      this.updateAllIndexes();


      this.emitTabsChange();
    }


    this.closeTabModal();
  }


  // ---------------------------------------------------------
  // Close tab modal
  // ---------------------------------------------------------

  closeTabModal(): void {

    this.tabModalVisible = false;


    this.editingTab = null;


    this.editingTabName = '';


    this.isNewTab = false;
  }


  // ---------------------------------------------------------
  // Delete tab
  // ---------------------------------------------------------

  deleteTab(
    tabIndex: number
  ): void {

    if (
      tabIndex < 0 ||
      tabIndex >= this.tabs.length
    ) {

      return;
    }


    if (this.tabs.length <= 1) {

      return;
    }


    this.tabs.splice(
      tabIndex,
      1
    );


    if (
      this.activeTabIndex >=
      this.tabs.length
    ) {

      this.activeTabIndex =
        this.tabs.length - 1;

    }
    else if (
      tabIndex <
      this.activeTabIndex
    ) {

      this.activeTabIndex--;
    }


    this.updateAllIndexes();


    this.emitTabsChange();
  }


  // ---------------------------------------------------------
  // Drop tab
  // ---------------------------------------------------------

  dropTab(
    event: CdkDragDrop<FormDesignerTab[]>
  ): void {

    if (
      event.previousIndex ===
      event.currentIndex
    ) {

      return;
    }


    const activeTab =
      this.activeTab;


    moveItemInArray(
      this.tabs,
      event.previousIndex,
      event.currentIndex
    );


    if (activeTab) {

      const newIndex =
        this.tabs.indexOf(
          activeTab
        );


      if (newIndex !== -1) {

        this.activeTabIndex =
          newIndex;
      }
    }


    this.updateAllIndexes();


    this.emitTabsChange();
  }


  // ---------------------------------------------------------
  // Add row
  // ---------------------------------------------------------

  addRow(
    columnCount: number = 3
  ): void {

    const tab =
      this.activeTab;


    if (!tab) {

      return;
    }


    const rowIndex =
      tab.rows.length;


    tab.rows.push(
      this.createRow(
        columnCount,
        rowIndex
      )
    );


    this.updateAllIndexes();


    this.emitTabsChange();
  }


  // ---------------------------------------------------------
  // Delete row
  // ---------------------------------------------------------

  deleteRow(
    rowIndex: number
  ): void {

    const tab =
      this.activeTab;


    if (!tab) {

      return;
    }


    if (
      rowIndex < 0 ||
      rowIndex >= tab.rows.length
    ) {

      return;
    }


    tab.rows.splice(
      rowIndex,
      1
    );


    this.updateAllIndexes();


    this.emitTabsChange();
  }


  // ---------------------------------------------------------
  // Change row column count
  // ---------------------------------------------------------

  changeRowColumnCount(
    rowIndex: number,
    newColumnCount: number
  ): void {

    const tab =
      this.activeTab;


    if (!tab) {

      return;
    }


    const row =
      tab.rows[rowIndex];


    if (!row) {

      return;
    }


    newColumnCount = Math.max(
      1,
      Math.min(
        6,
        Number(newColumnCount)
      )
    );


    const oldColumnCount =
      row.columns.length;


    if (
      newColumnCount ===
      oldColumnCount
    ) {

      return;
    }


    const widths =
      this.getDefaultColumnWidths(
        newColumnCount
      );


    // افزایش تعداد ستون‌ها
    if (
      newColumnCount >
      oldColumnCount
    ) {

      for (
        let columnIndex = oldColumnCount;
        columnIndex < newColumnCount;
        columnIndex++
      ) {

        row.columns.push({

          columnIndex,

          colLg: widths.colLg,

          colMd: widths.colMd,

          colSm: widths.colSm,

          colXs: widths.colXs,

          fields: []
        });
      }
    }


    // کاهش تعداد ستون‌ها
    else {

      const removedColumns =
        row.columns.splice(
          newColumnCount
        );


      /*
       * فیلدهای ستون‌های حذف شده
       * به آخرین ستون منتقل می‌شوند.
       */
      if (row.columns.length > 0) {

        const lastColumn =
          row.columns[
          row.columns.length - 1
          ];


        for (
          const removedColumn
          of removedColumns
        ) {

          lastColumn.fields.push(
            ...removedColumn.fields
          );
        }
      }
    }


    row.columnCount =
      newColumnCount;


    /*
     * مهم:
     * وقتی تعداد ستون تغییر می‌کند،
     * تنظیمات پیش‌فرض ستون‌ها
     * بر اساس تعداد جدید اعمال می‌شود.
     */
    row.columns.forEach(
      column => {

        column.colLg =
          widths.colLg;

        column.colMd =
          widths.colMd;

        column.colSm =
          widths.colSm;

        column.colXs =
          widths.colXs;
      }
    );


    this.updateAllIndexes();


    this.emitTabsChange();
  }


  // ---------------------------------------------------------
  // Row field count
  // ---------------------------------------------------------

  getRowFieldCount(
    row: FormDesignerRow
  ): number {

    return row.columns.reduce(
      (
        total,
        column
      ) =>
        total +
        column.fields.length,
      0
    );
  }


  // ---------------------------------------------------------
  // Drop list
  // ---------------------------------------------------------

  getDropListId(
    rowIndex: number,
    columnIndex: number
  ): string {

    return (
      `form-designer-tab-${this.activeTabIndex}` +
      `-row-${rowIndex}` +
      `-column-${columnIndex}`
    );
  }


  updateDropListIds(): void {

    this.allDropListIds = [
      this.availableFieldsDropListId
    ];


    this.tabs.forEach(
      (
        tab,
        tabIndex
      ) => {

        tab.rows.forEach(
          (
            row,
            rowIndex
          ) => {

            row.columns.forEach(
              (
                column,
                columnIndex
              ) => {

                this.allDropListIds.push(

                  `form-designer-tab-${tabIndex}` +
                  `-row-${rowIndex}` +
                  `-column-${columnIndex}`

                );
              }
            );
          }
        );
      }
    );
  }


  // ---------------------------------------------------------
  // Drop field
  // ---------------------------------------------------------

  dropField(
    event: CdkDragDrop<EntityFieldMainModel[]>,
    targetRowIndex: number,
    targetColumnIndex: number
  ): void {

    const sourceId =
      event.previousContainer.id;


    const targetId =
      event.container.id;


    // انتقال از Designer به لیست Available
    if (
      targetId ===
      this.availableFieldsDropListId
    ) {

      const field =
        event.previousContainer.data[
        event.previousIndex
        ];


      if (!field) {

        return;
      }


      const recordID =
        this.getFieldRecordID(
          field
        );


      if (!recordID) {

        return;
      }


      const removed =
        this.removeFieldFromDesigner(
          recordID
        );


      if (removed) {

        this.updateAllIndexes();

        this.emitTabsChange();
      }


      return;
    }


    // انتقال از Available به Designer
    if (
      sourceId ===
      this.availableFieldsDropListId
    ) {

      const sourceField =
        event.previousContainer.data[
        event.previousIndex
        ];


      if (!sourceField) {

        return;
      }


      this.addFieldToColumn(
        sourceField,
        targetRowIndex,
        targetColumnIndex,
        event.currentIndex
      );


      return;
    }


    // جابجایی داخل همان ستون
    if (
      event.previousContainer ===
      event.container
    ) {

      moveItemInArray(
        event.container.data,
        event.previousIndex,
        event.currentIndex
      );
    }

    // انتقال بین ستون‌ها
    else {

      transferArrayItem(
        event.previousContainer.data,
        event.container.data,
        event.previousIndex,
        event.currentIndex
      );
    }


    this.updateAllIndexes();


    this.emitTabsChange();
  }


  // ---------------------------------------------------------
  // Add field
  // ---------------------------------------------------------

  addFieldToColumn(
    sourceField: EntityFieldMainModel,
    rowIndex: number,
    columnIndex: number,
    sortIndex?: number
  ): void {

    const tab =
      this.activeTab;


    if (!tab) {

      return;
    }


    const row =
      tab.rows[rowIndex];


    if (!row) {

      return;
    }


    const column =
      row.columns[columnIndex];


    if (!column) {

      return;
    }


    const recordID =
      this.getFieldRecordID(
        sourceField
      );


    if (!recordID) {

      return;
    }


    if (
      this.isFieldUsed(recordID)
    ) {

      return;
    }


    /*
     * مستقیماً خود EntityFieldMainModel
     * را داخل Designer قرار می‌دهیم.
     *
     * هیچ wrapper یا FullModel نداریم.
     */
    const field =
      sourceField;


    if (
      sortIndex === undefined ||
      sortIndex >= column.fields.length
    ) {

      column.fields.push(
        field
      );

    }
    else {

      column.fields.splice(
        sortIndex,
        0,
        field
      );
    }


    this.updateAllIndexes();


    this.emitTabsChange();
  }


  // ---------------------------------------------------------
  // Remove field
  // ---------------------------------------------------------

  removeFieldFromDesigner(
    entityFieldRecordID: string
  ): boolean {

    for (
      const tab of this.tabs
    ) {

      for (
        const row of tab.rows
      ) {

        for (
          const column of row.columns
        ) {

          const index =
            column.fields.findIndex(
              field =>
                this.getFieldRecordID(
                  field
                ) === entityFieldRecordID
            );


          if (index !== -1) {

            column.fields.splice(
              index,
              1
            );


            return true;
          }
        }
      }
    }


    return false;
  }


  // ---------------------------------------------------------
  // Drop row
  // ---------------------------------------------------------

  dropRow(
    event: CdkDragDrop<FormDesignerRow[]>
  ): void {

    const tab =
      this.activeTab;


    if (!tab) {

      return;
    }


    if (
      event.previousIndex ===
      event.currentIndex
    ) {

      return;
    }


    moveItemInArray(
      tab.rows,
      event.previousIndex,
      event.currentIndex
    );


    this.updateAllIndexes();


    this.emitTabsChange();
  }


  // ---------------------------------------------------------
  // Update indexes
  // ---------------------------------------------------------

  updateAllIndexes(): void {

    this.tabs.forEach(
      (
        tab,
        tabIndex
      ) => {

        tab.tabIndex =
          tabIndex;


        tab.rows.forEach(
          (
            row,
            rowIndex
          ) => {

            row.rowIndex =
              rowIndex;


            row.columnCount =
              row.columns.length;


            row.columns.forEach(
              (
                column,
                columnIndex
              ) => {

                column.columnIndex =
                  columnIndex;

              }
            );
          }
        );
      }
    );


    this.updateDropListIds();
  }


  // ---------------------------------------------------------
  // Designer fields
  // ---------------------------------------------------------

  getAllDesignerFields():
    EntityFieldMainModel[] {

    const result:
      EntityFieldMainModel[] = [];


    this.tabs.forEach(
      tab => {

        tab.rows.forEach(
          row => {

            row.columns.forEach(
              column => {

                result.push(
                  ...column.fields
                );
              }
            );
          }
        );
      }
    );


    return result;
  }


  isFieldUsed(
    recordID: string
  ): boolean {

    return this
      .getAllDesignerFields()
      .some(
        field =>
          this.getFieldRecordID(
            field
          ) === recordID
      );
  }


  getFieldRecordID(
    field: EntityFieldMainModel | null
  ): string | null {

    if (!field) {

      return null;
    }


    return (
      (field as any).recordID ??
      (field as any).entityFieldRecordID ??
      null
    );
  }


  getFieldName(
    field: EntityFieldMainModel | null
  ): string {

    if (!field) {

      return '';
    }


    return (
      (field as any).entityFieldName ??
      (field as any).name ??
      ''
    );
  }


  getFieldEnName(
    field: EntityFieldMainModel | null
  ): string {

    if (!field) {

      return '';
    }


    return (
      (field as any).entityFieldEnName ??
      (field as any).enName ??
      ''
    );
  }


  // ---------------------------------------------------------
  // Field selector
  // ---------------------------------------------------------

  openFieldSelector(
    rowIndex: number,
    columnIndex: number
  ): void {

    this.selectedRowIndex =
      rowIndex;


    this.selectedColumnIndex =
      columnIndex;


    this.selectedEntityField =
      null;


    this.fieldSelectorVisible =
      true;
  }


  onEntityFieldSelected(
    value: EntityFieldMainModel | null
  ): void {

    this.selectedEntityField =
      value;
  }


  addSelectedField(): void {

    if (
      this.selectedRowIndex === null ||
      this.selectedColumnIndex === null ||
      !this.selectedEntityField
    ) {

      return;
    }


    const recordID =
      this.getFieldRecordID(
        this.selectedEntityField
      );


    if (!recordID) {

      return;
    }


    if (
      this.isFieldUsed(recordID)
    ) {

      return;
    }


    this.addFieldToColumn(

      this.selectedEntityField,

      this.selectedRowIndex,

      this.selectedColumnIndex
    );


    this.closeFieldSelector();
  }


  closeFieldSelector(): void {

    this.fieldSelectorVisible =
      false;


    this.selectedEntityField =
      null;


    this.selectedRowIndex =
      null;


    this.selectedColumnIndex =
      null;
  }


  // ---------------------------------------------------------
  // Column settings
  // ---------------------------------------------------------

  openColumnSettings(
    column: FormDesignerColumn
  ): void {

    this.selectedColumn =
      column;


    this.columnSettingsModel = {

      colLg:
        column.colLg,

      colMd:
        column.colMd,

      colSm:
        column.colSm,

      colXs:
        column.colXs
    };


    this.columnSettingsVisible =
      true;
  }


  saveColumnSettings(): void {

    if (
      !this.selectedColumn ||
      !this.columnSettingsModel
    ) {

      return;
    }


    this.selectedColumn.colLg =
      this.normalizeWidth(
        this.columnSettingsModel.colLg
      );


    this.selectedColumn.colMd =
      this.normalizeWidth(
        this.columnSettingsModel.colMd
      );


    this.selectedColumn.colSm =
      this.normalizeWidth(
        this.columnSettingsModel.colSm
      );


    this.selectedColumn.colXs =
      this.normalizeWidth(
        this.columnSettingsModel.colXs
      );


    this.updateAllIndexes();


    this.emitTabsChange();


    this.closeColumnSettings();
  }


  closeColumnSettings(): void {

    this.columnSettingsVisible =
      false;


    this.selectedColumn =
      null;


    this.columnSettingsModel =
      null;
  }


  // ---------------------------------------------------------
  // Bootstrap classes
  // ---------------------------------------------------------

  getColumnBootstrapClasses(
    column: FormDesignerColumn
  ): string[] {

    return [

      `col-${column.colXs}`,

      `col-sm-${column.colSm}`,

      `col-md-${column.colMd}`,

      `col-lg-${column.colLg}`

    ];
  }


  // ---------------------------------------------------------
  // Column width text
  // ---------------------------------------------------------

  getColumnWidthText(
    column: FormDesignerColumn
  ): string {

    return (
      `LG:${column.colLg} | ` +
      `MD:${column.colMd} | ` +
      `SM:${column.colSm} | ` +
      `XS:${column.colXs}`
    );
  }


  // ---------------------------------------------------------
  // Generate ID
  // ---------------------------------------------------------

  private generateID(): string {

    return (
      Date.now().toString(36) +
      Math.random()
        .toString(36)
        .substring(2, 9)
    );
  }
}
