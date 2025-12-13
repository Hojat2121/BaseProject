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
  templateUrl: './modal-container.component.html',
  styleUrl: './modal-container.component.css',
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
    const isMobile = window.innerWidth <= 768;

    const modalRef = this.nzModal.create({
      nzTitle: modal.title,
      nzContent: modal.component,
      nzFooter: null,
      nzMaskClosable: false,
      nzWidth: isMobile ? '95%' : '90%',   // ✅ دسکتاپ 90% صفحه
      nzStyle: isMobile ? { top: '0px' } : {},
      nzBodyStyle: {
        height: isMobile ? '90vh' : '75vh',
        overflow: 'auto',
        padding: '0px'
      },
      nzOnCancel: () => this.modalService.closeModal(modal.id)
    });

    const instance = modalRef.componentInstance as any;
    if (instance) {
      if (modal.mainModel) instance.mainModel = modal.mainModel;
      if (modal.parentList) instance.parentList = modal.parentList;
    }

    this.modalRefs.push(modalRef);
  }




  ngOnDestroy() {
    this.modalRefs.forEach(mr => mr.destroy());
    this.componentRefs.forEach(cr => cr.destroy());
    if (this.modalSub) this.modalSub.unsubscribe();
  }
}
