import { Component, Input, AfterViewInit, ElementRef, ViewChild, SimpleChanges } from '@angular/core';
import { CommonModule, NgClass, NgStyle } from '@angular/common';
import { NzTooltipModule } from 'ng-zorro-antd/tooltip';
import { NzDropDownModule } from 'ng-zorro-antd/dropdown';
import { NzMenuModule } from 'ng-zorro-antd/menu';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzIconModule } from 'ng-zorro-antd/icon';

@Component({
  selector: 'sfn-toolbar',
  standalone: true,
  imports: [
    CommonModule,
    NgClass,
    NgStyle,
    NzTooltipModule,
    NzDropDownModule,
    NzMenuModule,
    NzButtonModule,
    NzIconModule
  ],
  templateUrl: './sfn-toolbar.component.html',
  styleUrls: ['./sfn-toolbar.component.css']
})
export class SfnToolbarComponent implements AfterViewInit {

  @Input() toolbars: any[] = [];
  visibleTools: any[] = [];
  hiddenTools: any[] = [];

  @ViewChild('toolbarContainer') toolbarContainer!: ElementRef;

  ngAfterViewInit() {
    this.adjustMenu();

    // Watch parent container resize
    const resizeObserver = new ResizeObserver(() => {
      this.adjustMenu();
    });
    resizeObserver.observe(this.toolbarContainer.nativeElement);

    // Watch window resize too
    window.addEventListener('resize', this.adjustMenu.bind(this));
  }

  ngOnDestroy() {
    window.removeEventListener('resize', this.adjustMenu.bind(this));
  }


 

  ngOnChanges(changes: SimpleChanges) {
    if (changes['toolbars']) {
      setTimeout(() => this.adjustMenu(), 10);
    }
  }

  adjustMenu() {
    const tools = this.toolbars.filter(t => !t.hidden);
    const containerWidth = this.toolbarContainer.nativeElement.offsetWidth;

    const sampleBtn = this.toolbarContainer.nativeElement.querySelector('.toolbar-btn');
    const buttonWidth = sampleBtn ? sampleBtn.offsetWidth : 44;
    const ellipsisWidth = buttonWidth;

    let used = 0;
    const visible = [];

    for (let i = 0; i < tools.length; i++) {
      const remaining = tools.length - (i + 1);
      const tool = tools[i];

      // فقط یک دکمه مانده و جا نمی‌شود → همه را نشان بده
      if (remaining === 0 && used + buttonWidth > containerWidth) {
        this.visibleTools = tools;
        this.hiddenTools = [];
        return;
      }

      if (used + buttonWidth + ellipsisWidth <= containerWidth) {
        visible.push(tool);
        used += buttonWidth;
      } else break;
    }

    this.visibleTools = visible;
    this.hiddenTools = tools.slice(visible.length);
  }






}

