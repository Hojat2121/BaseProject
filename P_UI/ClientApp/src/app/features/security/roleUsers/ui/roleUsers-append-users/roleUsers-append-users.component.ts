import { ChangeDetectorRef, Component, EventEmitter, Input, OnInit, Output, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RoleUsersService } from '../../services';
import { RoleUsersMainModel } from '../../models';
import { ResponseHandlerService } from '../../../../../shared/public-service/sfnResponseHandlerService';
import { SlideInOutAnimation } from '../../../../../shared/public-animations/animationSlideInOut';
import { FormsModule } from '@angular/forms';
import { SfnReportService } from '../../../../../shared/public-service/sfnReport.service';
import { BrowserStorageService } from '../../../../../shared/public-service/security/browser-storage.service';
import { UsersService } from '../../../../security/users/services';
import { UsersListComponent } from '../../../users/ui/users-list/users-list.component';
import { RoleUsersListComponent } from '../roleUsers-list/roleUsers-list.component';
import { SfnButtonComponent } from '../../../../../shared/components/sfn-button/sfn-button.component';
import { UsersMainModel } from '../../../users/models';

@Component({
  selector: 'roleUsers-append-users',
  standalone: true,
  imports: [FormsModule, CommonModule, SfnButtonComponent, UsersListComponent, RoleUsersListComponent],
  animations: [SlideInOutAnimation],
  templateUrl: './roleUsers-append-users.component.html'
})
export class RoleUsersAppendUsersComponent implements OnInit {
  constructor(
    private cookieService: BrowserStorageService,


  ) { }

  ngOnInit(): void {
    const U_Model: any = this.cookieService.getObject('U_Model');

    this.filterModel = new RoleUsersMainModel();

  }

  @Input() mainModel: RoleUsersMainModel = new RoleUsersMainModel();
  @Output() mainModelChange = new EventEmitter();

  @Input() parentList: any;


  filterModel: RoleUsersMainModel = new RoleUsersMainModel();
  apiUrl: string | null = '';
  selectedRow: RoleUsersMainModel = new RoleUsersMainModel();
  filterIsRed: boolean = false;
  isCollapsedLinkDiv: boolean = true;



  roleUsersfilterModel: RoleUsersMainModel = new RoleUsersMainModel();
  usersfilterModel: UsersMainModel = new UsersMainModel();

  applyRoleUsersFilterModel: RoleUsersMainModel = new RoleUsersMainModel();
  applyUsersfilterModel: UsersMainModel = new UsersMainModel();


  filterDivShowState: string | null = 'out';
  linkDivShowState: string | null = 'left';

  deleteRoleUsers() { };
  insertAppendRoleUsers() { };



}
