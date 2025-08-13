// modal-container.component.ts
import { Component, OnInit, OnDestroy, ViewContainerRef, ComponentRef } from '@angular/core';
import { Subscription } from 'rxjs';
import { NzModalService, NzModalRef, NzModalModule } from 'ng-zorro-antd/modal';
import { EntityShowManagmentService, TabOrModalItem } from '../sfn-entity-show-managment-service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'modal-container',
  standalone: true,
  imports: [CommonModule, NzModalModule],
  template: `<ng-container></ng-container>`,
})
export class ModalContainerComponent implements OnInit, OnDestroy {
  private modalSub!: Subscription;
  private modalRefs: NzModalRef[] = [];
  private componentRefs: ComponentRef<any>[] = [];

  constructor(
    private modalService: EntityShowManagmentService,
    private nzModal: NzModalService,
    private viewContainerRef: ViewContainerRef
  ) { }

  ngOnInit() {
    let prevCount = 0; // تعداد قبلی مودال‌ها

    this.modalSub = this.modalService.getModals().subscribe(modals => {
      // فقط مودال‌هایی که جدید اضافه شده‌اند را باز کن
      const newModals = modals.slice(prevCount);
      newModals.forEach(modal => this.openModal(modal));

      prevCount = modals.length; // به‌روزرسانی تعداد قبلی
    });
  }

  private openModal(modal: TabOrModalItem) {
    debugger;
    // ساخت مودال با کلاس کامپوننت به عنوان nzContent
    const modalRef = this.nzModal.create({
      nzTitle: modal.title,
      nzContent: modal.component, // فقط کلاس کامپوننت
      nzFooter: null,
      nzMaskClosable: false,
      nzWidth: 1000,
      nzBodyStyle: { height: '600px', overflow: 'auto', padding: '0px' },
      nzOnCancel: () => this.modalService.closeModal(modal.id)
    });

    // گرفتن reference کامپوننت داینامیک و ست کردن mainModel
    const instance = (modalRef.componentInstance as any);
    if (instance && modal.mainModel) {
      instance.mainModel = modal.mainModel;
    }

    this.modalRefs.push(modalRef);
  }



  ngOnDestroy() {
    this.modalRefs.forEach(mr => mr.destroy());
    this.componentRefs.forEach(cr => cr.destroy());
    if (this.modalSub) this.modalSub.unsubscribe();
  }
}
