import {  Component, EventEmitter, Input, OnInit, Output, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { SfnDataGridComponent } from '../../../../../shared/components/sfn-data-grid/sfn-data-grid.component';
import { RoleUsersService } from '../../services';
import { RoleUsersMainModel } from '../../models';
import { SlideInOutAnimation } from '../../../../../shared/public-animations/animationSlideInOut';
import { FormsModule } from '@angular/forms';
import { BrowserStorageService } from '../../../../../shared/public-service/security/browser-storage.service';
import { RoleListComponent } from '../../../role/ui/role-list/role-list.component';
import { RoleUsersListComponent } from '../roleUsers-list/roleUsers-list.component';
import { SfnButtonComponent } from '../../../../../shared/components/sfn-button/sfn-button.component';
import { RoleMainModel } from '../../../role/models';

@Component({
  selector: 'roleUsers-append-role',
  standalone: true,
  imports: [FormsModule, CommonModule, SfnButtonComponent, RoleListComponent, RoleUsersListComponent],
  animations: [SlideInOutAnimation],
  templateUrl: './roleUsers-append-role.component.html'
})
export class RoleUsersAppendRoleComponent implements OnInit {
  constructor(
    private roleUsersService: RoleUsersService,
    private cookieService: BrowserStorageService,


  ) { }
  @ViewChild(SfnDataGridComponent) dataGrid!: SfnDataGridComponent;

  ngOnInit(): void {
    const U_Model: any = this.cookieService.getObject('U_Model');

    this.apiUrl = this.roleUsersService.listUrl;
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
  rolefilterModel: RoleMainModel = new RoleMainModel();

  applyRoleUsersfilterModel: RoleUsersMainModel = new RoleUsersMainModel();
  applyRolefilterModel: RoleMainModel = new RoleMainModel();

  filterDivShowState: string | null = 'out';
  linkDivShowState: string | null = 'left';

  //--------------------------- linksBtn



  deleteRoleUsers(){ }
  insertAppendRoleUsers() { }

}
