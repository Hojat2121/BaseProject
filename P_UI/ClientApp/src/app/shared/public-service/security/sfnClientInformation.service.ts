import { Injectable } from '@angular/core';

declare function getClientJS(): any;
@Injectable({
  providedIn: 'root'
})
export class SfnClientInformationService {
  sessionStorage: any;
  localStorage: any;
  constructor(
  ) { }

  fingerprint = (function (window, screen, navigator) {

    // https://github.com/darkskyapp/string-hash
    function checksum(str:any) {
      var hash = 5381,
        i = str.length;

      while (i--) hash = (hash * 33) ^ str.charCodeAt(i);

      return hash >>> 0;
    }

    // http://stackoverflow.com/a/4167870/1250044
    function map(arr: any, fn: any) {
      var i = 0, len = arr.length, ret = [];
      while (i < len) {
        ret[i] = fn(arr[i++]);
      }
      return ret;
    }

    return checksum([
      navigator.userAgent,
      [screen.height, screen.width, screen.colorDepth].join('x'),
      new Date().getTimezoneOffset(),
      !!window.sessionStorage,
      !!window.localStorage,
      map(navigator.plugins, function (plugin: any) {
        return [
          plugin.name,
          plugin.description,
          map(plugin, function (mime: any) {
            return [mime.type, mime.suffixes].join('~');
          }).join(',')
        ].join("::");
      }).join(';')
    ].join('###'));

  }(this, screen, navigator));


  getVideoCardInfo() {
    const gl = document.createElement('canvas').getContext('webgl');
    if (!gl) {
      return '123';
    }
    const debugInfo = gl.getExtension('WEBGL_debug_renderer_info');
    let vga = debugInfo ? gl.getParameter(debugInfo.UNMASKED_RENDERER_WEBGL) : '123';





    return {
      vga: vga,
      height: window.screen.availHeight,
      width: window.screen.availWidth
    }
  }




}
