import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';  // اضافه کن این رو

@Component({
  selector: 'sfn-button',
  templateUrl: './sfn-button.component.html',
  styleUrls: ['./sfn-button.component.css'],
  standalone: true,
  imports: [CommonModule]  // اینجا اضافه کن
})
export class SfnButtonComponent {
  @Input() fontSize: number = 13;
  @Input() disabled: boolean = false;
  @Input() btnTitle = '';
  @Input() icon = '';
  @Input() addedClass = '';
  @Input() color: string = '#1dfd05';

  @Input('btnType') set typeInner(type: string) {
    switch (type) {
      case 'success':
        this.color = 'var(--success-color)';
        break;
      case 'error':
        this.color = 'var(--error-color)';
        break;
      case 'info':
      default:
        this.color = 'var(--info-color)';
        break;
    }
  }

  @Output() onClick = new EventEmitter<any>();
}
