import {
  Component,
  EventEmitter,
  Input,
  Optional,
  Output,
  OnInit
} from '@angular/core';

import { FormsModule } from '@angular/forms';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { NzModalRef } from 'ng-zorro-antd/modal';

import { FilesMainModel } from '../../models/files-main-model';
import { FilesService } from '../../services/files.service';

import {
  ResponseHandlerService
} from '../../../../../shared/public-service/sfnResponseHandlerService';

import {
  ResponseModel
} from '../../../../../shared/public-models';

import {
  AppConfigService
} from '../../../../../shared/public-service/sfnAppConfigService';

import {
  SFN_FORM_ELEMENTS
} from '../../../../../shared/components/sfn-form-elements';

@Component({
  selector: 'files-form',
  standalone: true,
  imports: [
    FormsModule,
    NzTabsModule,
    SFN_FORM_ELEMENTS
  ],
  templateUrl: './files-form.component.html',
  styleUrls: ['./files-form.component.css']
})
export class FilesFormComponent implements OnInit {

  @Input() mainModel: FilesMainModel = new FilesMainModel();

  @Output() mainModelChange =
    new EventEmitter<FilesMainModel>();

  @Input() parentList: any;

  position: any;
  nzType: any;
  theme: any;

  constructor(
    private config: AppConfigService,
    private filesService: FilesService,
    private responseHandler: ResponseHandlerService,
    @Optional() private modalRef?: NzModalRef<FilesFormComponent>
  ) {

    this.position = this.config.tabPosition;
    this.nzType = this.config.nzType;
    this.theme = this.config.currentTheme;

  }

  ngOnInit(): void {

    this.mainModel = this.mainModel ?? new FilesMainModel();

    if (this.mainModel.isActive == null) {
      this.mainModel.isActive = true;
    }

  }

  async save(): Promise<void> {

    let res: ResponseModel<any> | null;

    if (this.mainModel.recordID == null) {

      res = await this.filesService.insertFiles(
        this.mainModel
      );

    } else {

      res = await this.filesService.updateFiles(
        this.mainModel
      );

    }

    this.responseHandler.handleResponse(res);

    if (res?.resultTypeCode === 0) {

      this.mainModelChange.emit(this.mainModel);

      this.modalRef?.close();

      this.parentList?.loadData();

    }

  }

  async onDelete(): Promise<void> {

    if (!this.mainModel.recordID) {
      return;
    }

    const delRes =
      await this.responseHandler.showDeleteYesNoModal();

    if (!delRes) {
      return;
    }

    const res: ResponseModel<any> | null =
      await this.filesService.deleteFiles(
        this.mainModel.recordID
      );

    this.responseHandler.handleResponse(res);

    if (res?.resultTypeCode === 0) {

      this.modalRef?.close();

      this.parentList?.loadData();

    }

  }

}
