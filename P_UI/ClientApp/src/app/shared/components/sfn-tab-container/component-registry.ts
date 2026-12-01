// component-registry.ts
export const ComponentRegistry: { [key: string]: () => Promise<any> } = {
  //--------------------------------------------------------------    subSystem   ----------------------------------------------------------------------------
  'sub-system-form': () =>
    import('../../../features/security/subSystem/ui/sub-system-form/sub-system-form.component')
      .then(m => m.SubSystemFormComponent)

  , 'subSystem-list': () =>
    import('../../../features/security/subSystem/ui/sub-system-list/sub-system-list.component')
      .then(m => m.SubSystemListComponent)
  //--------------------------------------------------------------    menu   ----------------------------------------------------------------------------
  , 'menu-form': () =>
    import('../../../features/security/menu/ui/menu-form/menu-form.component')
      .then(m => m.MenuFormComponent)

  , 'menu-list': () =>
    import('../../../features/security/menu/ui/menu-list/menu-list.component')
      .then(m => m.MenuListComponent)

  //--------------------------------------------------------------    entity   ----------------------------------------------------------------------------
  , 'entity-list': () =>
    import('../../../features/aot/entity/ui/entity-list/entity-list.component')
      .then(m => m.EntityListComponent)


  , 'entity-form': () =>
    import('../../../features/aot/entity/ui/entity-form/entity-form.component')
      .then(m => m.EntityFormComponent)
  //--------------------------------------------------------------    entityField   ----------------------------------------------------------------------------

  , 'entityField-list': () =>
    import('../../../features/aot/entityField/ui/entityField-list/entityField-list.component')
      .then(m => m.EntityFieldListComponent)


  , 'entityField-form': () =>
    import('../../../features/aot/entityField/ui/entityField-form/entityField-form.component')
      .then(m => m.EntityFieldFormComponent)


  //--------------------------------------------------------------    info   ----------------------------------------------------------------------------
  , 'info-list': () =>
    import('../../../features/public/info/ui/info-list/info-list.component')
      .then(m => m.InfoListComponent)


  , 'info-form': () =>
    import('../../../features/public/info/ui/info-form/info-form.component')
      .then(m => m.InfoFormComponent)

  //--------------------------------------------------------------    users   ----------------------------------------------------------------------------
  , 'users-list': () =>
    import('../../../features/security/users/ui/users-list/users-list.component')
      .then(m => m.UsersListComponent)


  , 'users-form': () =>
    import('../../../features/security/users/ui/users-form/users-form.component')
      .then(m => m.UsersFormComponent)


  //--------------------------------------------------------------    role   ----------------------------------------------------------------------------
  , 'role-form': () =>
    import('../../../features/security/role/ui/role-form/role-form.component')
      .then(m => m.RoleFormComponent)

  , 'role-list': () =>
    import('../../../features/security/role/ui/role-list/role-list.component')
      .then(m => m.RoleListComponent)

  //--------------------------------------------------------------    roleUsers   ----------------------------------------------------------------------------
  , 'roleUsers-form': () =>
    import('../../../features/security/roleUsers/ui/roleUsers-form/roleUsers-form.component')
      .then(m => m.RoleUsersFormComponent)

  , 'roleUsers-list': () =>
    import('../../../features/security/roleUsers/ui/roleUsers-list/roleUsers-list.component')
      .then(m => m.RoleUsersListComponent)

  , 'roleUsers-append-role': () =>
    import('../../../features/security/roleUsers/ui/roleUsers-append-role/roleUsers-append-role.component')
      .then(m => m.RoleUsersAppendRoleComponent)

  , 'roleUsers-append-users': () =>
    import('../../../features/security/roleUsers/ui/roleUsers-append-users/roleUsers-append-users.component')
      .then(m => m.RoleUsersAppendUsersComponent)




 
    ,  'miz-form': () =>
    import('../../../features/aOTTest/miz/ui/miz-form/miz-form.component')
    .then(m => m.MizFormComponent)


  , 'miz-list': () =>
    import('../../../features/aOTTest/miz/ui/miz-list/miz-list.component')
      .then(m => m.MizListComponent)

  , 'sandali-form': () =>
    import('../../../features/aOTTest/sandali/ui/sandali-form/sandali-form.component')
      .then(m => m.SandaliFormComponent)

  , 'sandali-list': () =>
    import('../../../features/aOTTest/sandali/ui/sandali-list/sandali-list.component')
      .then(m => m.SandaliListComponent)

  , 'factorItem-form': () =>
    import('../../../features/aOTTest/factorItem/ui/factorItem-form/factorItem-form.component')
      .then(m => m.FactorItemFormComponent)

  , 'factorItem-list': () =>
    import('../../../features/aOTTest/factorItem/ui/factorItem-list/factorItem-list.component')
      .then(m => m.FactorItemListComponent)

  , 'factor-form': () =>
    import('../../../features/aOTTest/factor/ui/factor-form/factor-form.component')
      .then(m => m.FactorFormComponent)

  , 'factor-list': () =>
    import('../../../features/aOTTest/factor/ui/factor-list/factor-list.component')
      .then(m => m.FactorListComponent)

  , 'files-form': () =>
    import('../../../features/security/files/ui/files-form/files-form.component')
      .then(m => m.FilesFormComponent)

  , 'files-list': () =>
    import('../../../features/security/files/ui/files-list/files-list.component')
      .then(m => m.FilesListComponent)

  , 'lastTest-list': () =>
    import('../../../features/aOTTest/lastTest/ui/lastTest-list/lastTest-list.component')
      .then(m => m.LastTestListComponent)

  , 'moduleFolder-form': () =>
    import('../../../features/aot/moduleFolder/ui/moduleFolder-form/moduleFolder-form.component')
      .then(m => m.ModuleFolderFormComponent)

  , 'moduleFolder-list': () =>
    import('../../../features/aot/moduleFolder/ui/moduleFolder-list/moduleFolder-list.component')
      .then(m => m.ModuleFolderListComponent)

  





  , 'testTwo-form': () =>
    import('../../../features/aOTTest/testTwo/ui/testTwo-form/testTwo-form.component')
      .then(m => m.TestTwoFormComponent)

 

  , 'usersTestTwo-form': () =>
    import('../../../features/aOTTest/usersTestTwo/ui/usersTestTwo-form/usersTestTwo-form.component')
      .then(m => m.UsersTestTwoFormComponent)



  , 'usersTestTwo-list-append-users': () =>
    import('../../../features/aOTTest/usersTestTwo/ui/usersTestTwo-list-append-users/usersTestTwo-list-append-users.component')
      .then(m => m.UsersTestTwoListAppendUsersComponent)

  , 'testTwo-list': () =>
    import('../../../features/aOTTest/testTwo/ui/testTwo-list/testTwo-list.component')
      .then(m => m.TestTwoListComponent)

  , 'usersTestTwo-list': () =>
    import('../../../features/aOTTest/usersTestTwo/ui/usersTestTwo-list/usersTestTwo-list.component')
      .then(m => m.UsersTestTwoListComponent)





  , 'kala-form': () =>
    import('../../../features/aOTTest/kala/ui/kala-form/kala-form.component')
      .then(m => m.KalaFormComponent)

  , 'kala-list': () =>
    import('../../../features/aOTTest/kala/ui/kala-list/kala-list.component')
      .then(m => m.KalaListComponent)

  , 'anbar-form': () =>
    import('../../../features/aOTTest/anbar/ui/anbar-form/anbar-form.component')
      .then(m => m.AnbarFormComponent)

  , 'anbar-list': () =>
    import('../../../features/aOTTest/anbar/ui/anbar-list/anbar-list.component')
      .then(m => m.AnbarListComponent)

  , 'anbarKala-form': () =>
    import('../../../features/aOTTest/anbarKala/ui/anbarKala-form/anbarKala-form.component')
      .then(m => m.AnbarKalaFormComponent)

  , 'anbarKala-list': () =>
    import('../../../features/aOTTest/anbarKala/ui/anbarKala-list/anbarKala-list.component')
      .then(m => m.AnbarKalaListComponent)





  , 'anbarKala-list-append-anbar': () =>
    import('../../../features/aOTTest/anbarKala/ui/anbarKala-list-append-anbar/anbarKala-list-append-anbar.component')
      .then(m => m.AnbarKalaListAppendAnbarComponent)

  , 'anbarKala-list-append-kala': () =>
    import('../../../features/aOTTest/anbarKala/ui/anbarKala-list-append-kala/anbarKala-list-append-kala.component')
      .then(m => m.AnbarKalaListAppendKalaComponent)

  , 'setting-form': () =>
    import('../../../features/security/setting/ui/setting-form/setting-form.component')
      .then(m => m.SettingFormComponent)

  , 'setting-list': () =>
    import('../../../features/security/setting/ui/setting-list/setting-list.component')
      .then(m => m.SettingListComponent)
}
