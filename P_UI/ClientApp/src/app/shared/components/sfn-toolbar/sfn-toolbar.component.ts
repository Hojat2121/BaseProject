
import {
  Component,
  Input,
  AfterViewInit,
  OnChanges,
  OnDestroy,
  ElementRef,
  ViewChild,
  SimpleChanges,
  HostBinding
} from '@angular/core';

import { CommonModule, NgClass } from '@angular/common';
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
    NzTooltipModule,
    NzDropDownModule,
    NzMenuModule,
    NzButtonModule,
    NzIconModule
  ],
  templateUrl: './sfn-toolbar.component.html',
  styleUrls: ['./sfn-toolbar.component.css']
})
export class SfnToolbarComponent
  implements AfterViewInit, OnChanges, OnDestroy {

  @Input() toolbars: any[] = [];

  visibleTools: any[] = [];
  hiddenTools: any[] = [];

  @ViewChild('toolbarContainer')
  toolbarContainer!: ElementRef<HTMLElement>;

  // عرض طبیعی Toolbar بر اساس تعداد دکمه‌ها
  @HostBinding('style.width.px')
  toolbarWidth = 0;

  private resizeObserver?: ResizeObserver;

  private readonly buttonWidth = 40;
  private readonly buttonHeight = 38;
  private readonly buttonGap = 1;
  private readonly containerPadding = 2;

  ngOnChanges(changes: SimpleChanges): void {

    if (changes['toolbars']) {

      this.updateToolbarWidth();

      setTimeout(() => {
        this.adjustMenu();
      }, 50);

    }
  }

  ngAfterViewInit(): void {

    this.updateToolbarWidth();

    this.resizeObserver = new ResizeObserver(() => {
      this.adjustMenu();
    });

    this.resizeObserver.observe(
      this.toolbarContainer.nativeElement
    );

    setTimeout(() => {
      this.adjustMenu();
    }, 50);
  }

  ngOnDestroy(): void {
    this.resizeObserver?.disconnect();
  }

  // محاسبه عرض واقعی موردنیاز Toolbar
  private updateToolbarWidth(): void {

    const tools = (this.toolbars || []).filter(t => !t.hidden);

    if (tools.length === 0) {
      this.toolbarWidth = 0;
      return;
    }

    this.toolbarWidth =
      (tools.length * this.buttonWidth) +
      ((tools.length - 1) * this.buttonGap) +
      this.containerPadding;
  }

  // تشخیص خودکار تعداد دکمه‌های قابل نمایش
  adjustMenu(): void {

    if (!this.toolbarContainer?.nativeElement) {
      return;
    }

    const container = this.toolbarContainer.nativeElement;

    const tools = (this.toolbars || []).filter(t => !t.hidden);

    if (tools.length === 0) {
      this.visibleTools = [];
      this.hiddenTools = [];
      return;
    }

    const availableWidth = container.clientWidth;

    const sampleBtn = container.querySelector(
      '.toolbar-btn'
    ) as HTMLElement | null;

    const buttonWidth = sampleBtn
      ? sampleBtn.getBoundingClientRect().width
      : this.buttonWidth;

    const styles = getComputedStyle(container);

    const gap = parseFloat(styles.gap) || this.buttonGap;

    const padding =
      (parseFloat(styles.paddingLeft) || 0) +
      (parseFloat(styles.paddingRight) || 0);

    const ellipsisWidth = this.buttonWidth;

    // عرض موردنیاز برای نمایش تمام دکمه‌ها
    const fullWidth =
      (tools.length * buttonWidth) +
      (Math.max(0, tools.length - 1) * gap) +
      padding;

    // تمام دکمه‌ها جا می‌شوند
    if (fullWidth <= availableWidth) {

      this.visibleTools = tools;
      this.hiddenTools = [];

      return;
    }

    // محاسبه تعداد دکمه‌های قابل نمایش با احتساب سه‌نقطه
    const visible: any[] = [];

    for (let i = 0; i < tools.length; i++) {

      const requiredWidth =
        ((i + 1) * buttonWidth) +
        ((i + 1) * gap) +
        ellipsisWidth +
        padding;

      if (requiredWidth <= availableWidth) {
        visible.push(tools[i]);
      } else {
        break;
      }
    }

    this.visibleTools = visible;
    this.hiddenTools = tools.slice(visible.length);
  }
}
