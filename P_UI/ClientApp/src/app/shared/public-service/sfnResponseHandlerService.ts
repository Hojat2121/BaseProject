import { Injectable } from '@angular/core';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzModalService } from 'ng-zorro-antd/modal';
import { ResponseModel, ResponseType } from '../public-models/Response.model';
import { TechnicalErrorsComponent } from '../components/sfn-technical-errors/technical-errors.component';

@Injectable({ providedIn: 'root' })
export class ResponseHandlerService {

  constructor(
    private message: NzMessageService,
    private modal: NzModalService
  ) { }

  async handleResponse<T>(response: ResponseModel<T> | null): Promise<boolean> {
    if (response != null) {
      if (response?.resultMessageList?.at(-1)?.includes('Warning')) {
        response.resultMessageList.pop();
        await this.showWarningModal2(response.resultMessageList);
      }

      switch (response.resultTypeCode) {
        case ResponseType.Success:
          this.message.success('عملیات با موفقیت انجام گردید', { nzDuration: 3000 });
          return true;

        case ResponseType.Error:
          await this.showErrorModal(response.resultMessageList || [], response.resultTechnicalMessageList || []);
          return false;

        case ResponseType.Warning:
          await this.showWarningModal(response.resultMessageList);
          return true;

        case ResponseType.ConfirmWarning:
          return await this.showConfirmWarningModal(response.resultMessageList);

        default:
          await this.showErrorModal(response.resultMessageList || [], response.resultTechnicalMessageList || []);
          return false;
      }


    }
      return false;

  }

  private async showErrorModal(messages: string[], technicalMessages: string[] = []) {
    const modalRef = this.modal.create({
      nzTitle: 'پیام سیستم',
      nzContent: TechnicalErrorsComponent,
      nzData: { messages, technicalMessages },
      nzFooter: [
        {
          label: 'متوجه شدم',
          onClick: () => modalRef.close()
        }
      ],
      nzWidth: 600
    });

    // optional: می‌تونی instance رو بگیری اگر نیاز به دسترسی داری:
    // const instance = modalRef.getContentComponent();
  }

  private async showWarningModal(messages: string[] | undefined): Promise<void> {
    this.modal.warning({
      nzTitle: 'هشدار',
      nzContent: messages?.join('<br>'),
      nzClosable: true,
      nzOkText: 'متوجه شدم'
    });
  }
  private async showWarningModal2(messages: string[] | undefined): Promise<void> {
    this.modal.warning({
      nzTitle: 'جهت اطلاع',
      nzContent: messages?.join('<br>'),
      nzClosable: true,
      nzOkText: 'متوجه شدم'
    });
  }

  private async showConfirmWarningModal(messages: string[]): Promise<boolean> {
    return new Promise(resolve => {
      this.modal.confirm({
        nzTitle: 'هشدار',
        nzContent: messages.join('<br>') + '<br>آیا می‌خواهید ادامه دهید؟',
        nzOkText: 'بله',
        nzCancelText: 'خیر',
        nzOnOk: () => resolve(true),
        nzOnCancel: () => resolve(false)
      });
    });
  }

  public async showDeleteYesNoModal(): Promise<boolean> {
    return new Promise(resolve => {
      this.modal.confirm({
        nzTitle: 'هشدار',
        nzContent:  'آیا برای حذف مطمئن هستید ؟',
        nzOkText: 'بله',
        nzCancelText: 'خیر',
        nzOnOk: () => resolve(true),
        nzOnCancel: () => resolve(false)
      });
    });
  }


  public async showYesNoModal(messages: string): Promise<boolean> {
    return new Promise(resolve => {
      this.modal.confirm({
        nzTitle: 'هشدار',
        nzContent: messages,
        nzOkText: 'بله',
        nzCancelText: 'خیر',
        nzOnOk: () => resolve(true),
        nzOnCancel: () => resolve(false)
      });
    });
  }


}
