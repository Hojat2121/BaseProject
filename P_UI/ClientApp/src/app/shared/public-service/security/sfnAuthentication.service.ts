import { Injectable } from '@angular/core';
import { BrowserStorageService } from './browser-storage.service';
//import { BrowserStorageService } from '..';
@Injectable({
  providedIn: 'root'
})
export class SfnAuthenticationService {

  constructor(
    private cookieService: BrowserStorageService

  ) { }

  //getCurrentToken(): string {
  //  return this.browserStorageService.getSession('access_token');
  //}

  //setCurrentToken(token: any) {
  //  this.browserStorageService.setSession('access_token', token);
  //}

  getCurrentUser(): string {
    return this.cookieService.get('ur');
  }

  setCurrentUser(userRecordID: any) {
    this.cookieService.set('ur', userRecordID);
  }

  getCurrentUserModel(): any {
    return this.cookieService.getObject('urModel');
  }

  setCurrentUserModel(CurrentUserModel: any) {
    debugger;
    let CurrentUserModel2 = JSON.parse(JSON.stringify( CurrentUserModel))
    CurrentUserModel2.smallImageUser = '';
    this.cookieService.setObject('urModel', CurrentUserModel2);
  }


  //removeCurrentToken() {
  //  this.browserStorageService.removeLocal('access_token');
  //}
}

