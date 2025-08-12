import { Injectable } from '@angular/core';
import * as CryptoJS from 'crypto-js';

@Injectable({
  providedIn: 'root'
})

export class SfnEncryptDecryptToolsService {
  constructor() { }


  encrypt(text: string = '', pass: string = '') {
    if (text == null) text = '';
    if (pass == null) pass = '';
    return CryptoJS.AES.encrypt(text, pass).toString();
  }

  decrypt(text: string = '', pass: string = '') {
    if (text == null) text = '';
    if (pass == null) pass = '';
    return CryptoJS.AES.decrypt(text, pass).toString(CryptoJS.enc.Utf8);
  }

}
