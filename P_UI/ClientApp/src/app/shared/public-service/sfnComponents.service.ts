import { Injectable, ComponentFactoryResolver } from '@angular/core';
import { Router } from '@angular/router';

@Injectable({
  providedIn: 'root'
})
export class SfnComponentsService {
  constructor(
    private router: Router,
     private componentFactoryResolver: ComponentFactoryResolver

  ) { }

  GetComponent(componentName: string): any {
    let component = null;
    for (var i = 0; i < this.router.config.length; i++) {
      if (this.router.config[i].path === componentName) component = this.router.config[i].component;
    }
    return component;
  }

  insertComponent(componentName: string, content: any) {
    let component: any;
    component = this.GetComponent(componentName);
    let sfnModalComponentFactory = this.componentFactoryResolver.resolveComponentFactory(component);
    return content.createComponent(sfnModalComponentFactory);
  }


}
