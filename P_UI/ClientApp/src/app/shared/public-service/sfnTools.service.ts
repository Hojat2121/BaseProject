import { Injectable } from '@angular/core';
import { ResponseModel } from '../public-models';
import Num2persian from 'num2persian';

@Injectable({
  providedIn: 'root'
})
export class SfnToolsService {

  constructor() { }

  findIndexInArr(array: any[], attr: string, value: any): number {
    for (let i = 0; i < array.length; i++) {
      if (array[i][attr] === value) {
        return i;
      }
    }
    return -1;
  }

  delay(ms: number): Promise<void> {
    return new Promise(resolve => setTimeout(resolve, ms));
  }

  guid(): string {
    return (
      this.s4() + this.s4() + '-' +
      this.s4() + '-4' +
      this.s4().substr(0, 3) + '-' +
      this.s4() + '-' +
      this.s4() + this.s4() + this.s4()
    ).toLowerCase();
  }

  private s4(): string {
    return (((1 + Math.random()) * 0x10000) | 0).toString(16).substring(1);
  }

  listToTree(arr: any[]): any[] {
    const tree: any[] = [];
    const mappedArr: { [key: string]: any } = {};

    for (let i = 0; i < arr.length; i++) {
      const item = arr[i];
      mappedArr[item.id] = item;
      mappedArr[item.id]['subMenu'] = [];
    }

    for (const id in mappedArr) {
      if (mappedArr.hasOwnProperty(id)) {
        const elem = mappedArr[id];
        if (elem.parentId && mappedArr[elem.parentId]) {
          mappedArr[elem.parentId]['subMenu'].push(elem);
        } else {
          tree.push(elem);
        }
      }
    }

    return tree;
  }

  convertErrorToResponseModel(error: any): ResponseModel {
    const responseModel = new ResponseModel({ resultTypeCode: 1 });

    switch (error?.status) {
      case 400:
        responseModel.resultTypeCode = -30;
        const properties = Object.keys(error.error || {});
        for (const prop of properties) {
          const messages = error.error[prop];
          if (Array.isArray(messages)) {
            responseModel.resultMessageList.push(...messages);
          }
        }
        break;

      default:
        responseModel.resultTypeCode = -40;
        responseModel.resultMessageList.push(`خطا در برقراری ارتباط با سرور  [${error?.status ?? 'نامشخص'}]`);
        break;
    }

    return responseModel;
  }

  getCurentPosition(oField: HTMLInputElement | HTMLTextAreaElement): number {
    let iCaretPos = 0;

    if (oField) {
      const doc = document as any;

      // IE
      if (doc.selection) {
        oField.focus();
        const sel = doc.selection.createRange();
        sel.moveStart('character', -oField.value.length);
        iCaretPos = sel.text.length;
      }
      // Modern browsers
      else if (typeof oField.selectionStart === 'number') {
        iCaretPos = oField.selectionDirection === 'backward'
          ? oField.selectionStart
          : oField.selectionEnd ?? 0;
      }
    }

    return iCaretPos;
  }

  convertNumberToStrNumber(numberVal: number): string {
    return Num2persian(numberVal);
  }
}
