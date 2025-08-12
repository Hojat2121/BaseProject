import { Component, Input, Output, EventEmitter } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { NzInputModule } from 'ng-zorro-antd/input';

@Component({
  selector: 'sfn-text-area',
  templateUrl: './sfn-text-area.component.html',
  styleUrls: ['./sfn-text-area.component.css'],
  standalone: true,
  imports: [CommonModule, FormsModule, NzInputModule],
})
export class SfnTextAreaComponent {
  @Output() ngModelChange = new EventEmitter<string>();

  @Input() placeholder: string = '';
  @Input() maxLength: number = 0;
  @Input() disabled: boolean = false;
  @Input() readOnly: boolean = false;
  @Input() autoSize: boolean | { minRows?: number; maxRows?: number } = false;
  @Input() rows: number = 4;
  @Input() name: string = '';
  @Input() spellcheck: boolean = true;



  @Input() ngModel: any;
  @Input() accessKey?: string;
  @Input() tabIndex?: number;
  @Input() minHeight?: string | number;
  @Input() maxHeight?: string | number;
  @Input() hint?: string;
  @Input() focusStateEnabled?: boolean;
  @Input() isValid?: boolean;
  @Input() height?: string | number;
  @Input() width?: string | number;

  @Output() onBlur = new EventEmitter<Event>();
  @Output() onFocus = new EventEmitter<Event>();
  @Output() onInput = new EventEmitter<Event>();


  @Output() onChange = new EventEmitter<any>();
  @Output() onFocusIn = new EventEmitter<any>();
  @Output() onFocusOut = new EventEmitter<any>();
  @Output() onKeyDown = new EventEmitter<any>();
  @Output() onKeyUp = new EventEmitter<any>();
  @Output() onKeyPress = new EventEmitter<any>();
  @Output() onPaste = new EventEmitter<any>();
  @Output() onCut = new EventEmitter<any>();
  @Output() onCopy = new EventEmitter<any>();
}

