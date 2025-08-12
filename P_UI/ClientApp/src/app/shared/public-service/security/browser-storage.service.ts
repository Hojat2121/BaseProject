import { Injectable } from "@angular/core";
import * as CryptoJS from 'crypto-js';

@Injectable({
  providedIn: 'root'
})
export class BrowserStorageService {
  key = '462355@34566sdf';
  dynamicTabs: any[] = [];

  getSession(key: string): any {
    const data = window.sessionStorage.getItem(key);
    if (data) {
      return JSON.parse(data);
    } else {
      return null;
    }
  }

  setSession(key: string, value: any): void {
    const data = value === undefined ? "" : JSON.stringify(value);
    window.sessionStorage.setItem(key, data);
  }

  removeSession(key: string): void {
    window.sessionStorage.removeItem(key);
  }

  removeAllSessions(): void {
    for (const key in window.sessionStorage) {
      if (window.sessionStorage.hasOwnProperty(key)) {
        this.removeSession(key);
      }
    }
  }

  getLocal(key: string): any {
    const data = window.localStorage.getItem(key);
    if (data) {
      return JSON.parse(data);
    } else {
      return null;
    }
  }

  setLocal(key: string, value: any): void {
    const data = value === undefined ? "" : JSON.stringify(value);
    window.localStorage.setItem(key, data);
  }

  removeLocal(key: string): void {
    window.localStorage.removeItem(key);
  }

  removeAllLocals(): void {
    for (const key in window.localStorage) {
      if (window.localStorage.hasOwnProperty(key)) {
        this.removeLocal(key);
      }
    }
  }

  set(name: string, value: string) {
    let exdays = 20;
    var d = new Date();
    d.setTime(d.getTime() + (exdays * 24 * 60 * 60 * 1000));
    var expires = "expires=" + d.toUTCString();

    value = CryptoJS.AES.encrypt(value, this.key).toString();
    document.cookie = name + "=" + value + ";" + expires + ";path=/";
  }

  get(name: string) {
    var returnVal = '';
    var nameEQ = name + "=";
    var decodedCookie = decodeURIComponent(document.cookie);
    var ca = decodedCookie.split(';');
    for (var i = 0; i < ca.length; i++) {
      var c = ca[i];
      while (c.charAt(0) == ' ') {
        c = c.substring(1);
      }
      if (c.indexOf(nameEQ) == 0) {
        returnVal = c.substring(nameEQ.length, c.length);
        let bytes2 = CryptoJS.AES.decrypt(returnVal, this.key);
        returnVal = bytes2.toString(CryptoJS.enc.Utf8);
      }
    }
    return returnVal;
  }

  getObject(key: string): any {
    const data = this.get(key);
    if (data) {
      return JSON.parse(data);
    } else {
      return null;
    }
  }

  setObject(key: string, value: any): void {
    const data = value === undefined ? "" : JSON.stringify(value);
    this.set(key, data);
  }
}
