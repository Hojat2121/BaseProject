import { Component, Input } from '@angular/core';
import { ShowAlertModalModel } from '../../public-models/show-alert-modal';
import { SfnComponentsService } from '../../public-service/sfnComponents.service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { SfnButtonComponent } from '../sfn-button/sfn-button.component';
import { SfnTextAreaComponent } from '../sfn-text-area/sfn-text-area.component';
import { NzModalModule } from 'ng-zorro-antd/modal';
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
    SfnButtonComponent,
    SfnTextAreaComponent,
    NzModalModule,
    NzButtonModule,
    NzIconModule,
    NzInputModule
  ],
})
export class SfnAlertModalComponent {
  @Input() showAlertModalModelInner: ShowAlertModalModel = new ShowAlertModalModel();

  loginAlertColor = '';
  hiddenButtons = false;
  showDiv = false;
  errorSendDescription = '';

  isVisible = true;  // برای کنترل نمایش مدال

  constructor(public sfnComponentsService: SfnComponentsService) { }

  ngOnInit() { }

  async setShowAlertModel(showAlertModalModel: ShowAlertModalModel) {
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
    }

    this.showAlertModalModelInner = showAlertModalModel;

    if (!this.showAlertModalModelInner.titles || this.showAlertModalModelInner.titles.length === 0) {
      this.showAlertModalModelInner.titles = this.showAlertModalModelInner.alertModel?.resultMessageList || [];
    }

    if (this.showAlertModalModelInner.alertModel?.resultTypeCode === 4000) { // loginAlerts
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

  private delay(ms: number) {
    return new Promise(resolve => setTimeout(resolve, ms));
  }

  clicked(btnclicked: string) {
    switch (btnclicked) {
      case 'Yes':
        this.showAlertModalModelInner.onClick?.();
        break;
      case 'No':
        this.showAlertModalModelInner.onNobtnClick?.();
        break;
      case 'SendError':
        this.showAlertModalModelInner.onClick?.(this.errorSendDescription);
        break;
      default:
    }
    this.closeModal();
  }

  closeModal() {
    this.isVisible = false;
  }
}
