import { Component, EventEmitter, Input, Output, SimpleChanges } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzFormModule } from 'ng-zorro-antd/form';
import { SfnTextBoxComponent } from 'src/app/shared/components/sfn-text-box/sfn-text-box.component';
import { SfnTextAreaComponent } from 'src/app/shared/components/sfn-text-area/sfn-text-area.component';
import { SubSystemMainModel } from '../../models';
import { AppConfigService } from 'src/app/shared/public-service/sfnAppConfigService';
import { SfnButtonComponent } from '../../../../../shared/components/sfn-button/sfn-button.component';
import { SubSystemService } from '../../services/subSystem.service';

@Component({
  selector: 'sub-system-form',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    NzTabsModule,
    NzInputModule,
    NzFormModule,
    SfnTextBoxComponent,
    SfnTextAreaComponent,
    SfnButtonComponent
  ],
  templateUrl: './sub-system-form.component.html',
  styleUrls: ['./sub-system-form.component.css']
})
export class SubSystemFormComponent {
  constructor(
    private config: AppConfigService,
    private subSystemService: SubSystemService
  ) {
    this.position = this.config.tabPosition;
    this.nzType = this.config.nzType;
    this.theme = this.config.currentTheme;
  }
  ngOnInit() {
    this.mainModel = this.mainModel ?? new SubSystemMainModel();;
  }

  ngOnChanges(changes: SimpleChanges) {
    
  }
  @Input() mainModel: SubSystemMainModel = new SubSystemMainModel();
  @Output() mainModelChange = new EventEmitter();

  position: any;
  nzType: any;  // مثال برای nz-tabset
  theme: any;


  onSave() {
    //if (this.mainModel.recordID == null)
    //  this.subSystemService.insertSubSystem(this.mainModel);
    //else
      this.subSystemService.updateSubSystem(this.mainModel);
  }
  onDelete() {
    //if (this.mainModel.recordID == null)
    //  this.subSystemService.deleteSubSystem( this.mainModel.recordID )
  }
  onClose() {
    //if (this.mainModel.recordID == null)
    //  this.subSystemService.deleteSubSystem(this.mainModel.recordID)
  }

}
