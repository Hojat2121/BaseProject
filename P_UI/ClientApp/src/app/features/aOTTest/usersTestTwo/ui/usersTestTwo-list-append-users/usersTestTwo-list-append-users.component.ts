import { ChangeDetectorRef, Component, EventEmitter, Input, OnInit, Output, ViewChild } from '@angular/core';
import { SfnDataGridComponent } from '../../../../../shared/components/sfn-data-grid/sfn-data-grid.component';
import { UsersTestTwoService } from '../../services/usersTestTwo.service';
import { UsersTestTwoMainModel } from '../../models/usersTestTwo-main-model';
import { ResponseHandlerService } from '../../../../../shared/public-service/sfnResponseHandlerService';
import { SlideInOutAnimation } from '../../../../../shared/public-animations/animationSlideInOut';
import { FormsModule } from '@angular/forms';
import { SfnReportService } from '../../../../../shared/public-service/sfnReport.service';
import { BrowserStorageService } from '../../../../../shared/public-service/security/browser-storage.service';
import { UsersListComponent } from '../../../../security/users/ui/users-list/users-list.component';
import { TestTwoListComponent } from '../../../testTwo/ui/testTwo-list/testTwo-list.component';
import { SFN_FORM_ELEMENTS } from '../../../../../shared/components/sfn-form-elements';
import { UsersTestTwoListComponent } from '../usersTestTwo-list/usersTestTwo-list.component';
import { UsersMainModel } from '../../../../security/users/models';
import { MdlEntityAppend } from '../../../../../shared/public-models';

@Component({
  selector: 'usersTestTwo-list-append-users',
  standalone: true,
  imports: [
    FormsModule,
    UsersListComponent,
    TestTwoListComponent,
    UsersTestTwoListComponent,
    SFN_FORM_ELEMENTS,

  ],
  animations: [SlideInOutAnimation],
  templateUrl: './usersTestTwo-list-append-Users.component.html',
  styleUrls: ['./usersTestTwo-list-append-Users.component.css']
})
export class UsersTestTwoListAppendUsersComponent implements OnInit {

  constructor(
    private usersTestTwoService: UsersTestTwoService,
    private responseHandler: ResponseHandlerService,
    private cdr: ChangeDetectorRef,
    private sfnReportService: SfnReportService,
    private cookieService: BrowserStorageService
  ) { }

  @ViewChild(SfnDataGridComponent) dataGrid!: SfnDataGridComponent;

  @ViewChild(UsersTestTwoListComponent)
  usersTestTwoListComponent!: UsersTestTwoListComponent;

  @ViewChild(UsersListComponent)
  usersListComponent!: UsersListComponent;

  @Input() mainModel: UsersTestTwoMainModel = new UsersTestTwoMainModel();
  @Output() mainModelChange = new EventEmitter();

  @Input() parentList: any;

  @Input() filterModel: UsersTestTwoMainModel = new UsersTestTwoMainModel();
  @Input() usersfilterModel: UsersMainModel = new UsersMainModel();

  usersTestTwoSelectedRows: UsersTestTwoMainModel[] = [];
  usersSelectedRows: UsersMainModel[] = [];
  filterIsRed: boolean = false;
  @Input() isCollapsedLinkDiv: boolean = true;

  filterDivShowState: string | null = 'out';
  linkDivShowState: string | null = 'left';

  toolbars: any[] = [];
  ngOnInit(): void {
    const U_Model: any = this.cookieService.getObject('U_Model');
    this.filterModel.testTwoRecordID = this.mainModel.testTwoRecordID;
    this.usersfilterModel.refrenceRecordID = this.mainModel.testTwoRecordID;
    this.usersfilterModel.alwaysFilterName = 'UseInUsersTestTwoAppend';

  }

  append(): void {

    const appendModel: MdlEntityAppend = new MdlEntityAppend();

    appendModel.selectedRecordIDs = this.usersSelectedRows.map(x => x.recordID);
    appendModel.recordID = this.mainModel.testTwoRecordID;

    this.usersTestTwoService.insertByAppendUsers(appendModel).then(() => {

      this.refreshLists();

      this.usersSelectedRows = [];
      this.usersTestTwoSelectedRows = [];

    });
  }


  disAppend(): void {

    const disAppendModel: MdlEntityAppend = new MdlEntityAppend();

    disAppendModel.selectedRecordIDs = this.usersTestTwoSelectedRows.map(x => x.recordID);

    this.usersTestTwoService.deleteByDisAppend(disAppendModel).then(() => {

      this.refreshLists();

      this.usersSelectedRows = [];
      this.usersTestTwoSelectedRows = [];

    });
  }


  refreshLists(): void {
    this.usersTestTwoListComponent.loadData();
    this.usersListComponent.loadData();
  }

  selectedRowsChange(ss: any) {
  }
}
