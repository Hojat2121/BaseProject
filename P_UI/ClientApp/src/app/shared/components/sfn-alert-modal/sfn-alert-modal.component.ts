
import { Component, Input } from '@angular/core';
import { NzModalRef, NzModalModule } from 'ng-zorro-antd/modal';
import { ShowAlertModalModel } from '../../public-models/show-alert-modal';
import { SfnComponentsService } from '../../public-service/sfnComponents.service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzInputModule } from 'ng-zorro-antd/input';

@Component({
  selector: 'app-sfn-alert-modal',
  templateUrl: './sfn-alert-modal.component.html',
  styleUrls: ['./sfn-alert-modal.component.css'],
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    NzModalModule,
    NzButtonModule,
    NzIconModule,
    NzInputModule
  ],
})
export class SfnAlertModalComponent {

  @Input()
  showAlertModalModelInner: ShowAlertModalModel =
    new ShowAlertModalModel();

  loginAlertColor = '';
  hiddenButtons = false;
  showDiv = false;
  errorSendDescription = '';

  isVisible = true;

  private isClosing = false;

  constructor(
    public sfnComponentsService: SfnComponentsService,
    private modalRef: NzModalRef
  ) { }

  ngOnInit(): void { }

  async setShowAlertModel(
    showAlertModalModel: ShowAlertModalModel
  ): Promise<void> {

    switch (showAlertModalModel.iconType) {
      case 'info':
        showAlertModalModel.icon = 'info-circle';
        showAlertModalModel.iconColorClass = 'text-info';
        break;

      case 'success':
        showAlertModalModel.icon = 'check-circle';
        showAlertModalModel.iconColorClass = 'text-success';
        break;

      case 'danger':
        showAlertModalModel.icon = 'close-circle';
        showAlertModalModel.iconColorClass = 'text-danger';
        break;

      case 'warning':
        showAlertModalModel.icon = 'exclamation-circle';
        showAlertModalModel.iconColorClass = 'text-warning';
        break;

      case 'question':
        showAlertModalModel.icon = 'question-circle';
        showAlertModalModel.iconColorClass = 'text-primary';
        break;

      default:
        break;
    }

    this.showAlertModalModelInner = showAlertModalModel;

    if (
      !this.showAlertModalModelInner.titles ||
      this.showAlertModalModelInner.titles.length === 0
    ) {
      this.showAlertModalModelInner.titles =
        this.showAlertModalModelInner.alertModel?.resultMessageList || [];
    }

    if (
      this.showAlertModalModelInner.alertModel?.resultTypeCode === 4000
    ) {
      this.hiddenButtons = true;

      const colors = ['text-primary', 'text-danger'];

      for (let i = 0; i < 10; i++) {
        this.loginAlertColor = colors[i % 2];
        await this.delay(500);
      }

      await this.delay(1000);

      this.loginAlertColor = '';
      this.hiddenButtons = false;
    }
  }

  private delay(ms: number): Promise<void> {
    return new Promise(resolve => setTimeout(resolve, ms));
  }

  clicked(btnclicked: string): void {

    if (this.isClosing) {
      return;
    }

    const model = this.showAlertModalModelInner;

    // ابتدا مودال را می‌بندیم تا در صورت بروز خطا
    // در callback، مودال باز باقی نماند.
    this.closeModal();

    switch (btnclicked) {
      case 'Yes':
        model.onClick?.();
        break;

      case 'No':
        model.onNobtnClick?.();
        break;

      case 'SendError':
        model.onClick?.(this.errorSendDescription);
        break;

      case 'Ok':
        // فقط بستن مودال
        break;

      default:
        break;
    }
  }

  closeModal(): void {

    if (this.isClosing) {
      return;
    }

    this.isClosing = true;
    this.isVisible = false;

    this.modalRef.close();
  }
}
