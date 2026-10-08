import { Component, Input, Output, EventEmitter } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { NzInputModule } from 'ng-zorro-antd/input';

@Component({
  selector: 'sfn-text-area',
  templateUrl: './sfn-text-area.component.html',
  styleUrls: ['./sfn-text-area.component.css'],
  standalone: true,
  imports: [
    FormsModule,
    NzInputModule
  ],
})
export class SfnTextAreaComponent {

  @Input() ngModel: any = '';
  @Output() ngModelChange = new EventEmitter<any>();

  @Input() placeholder: string = '';
  @Input() maxLength: number = 0;

  @Input() disabled: boolean = false;
  @Input() readOnly: boolean = false;

  @Input() autoSize: boolean | { minRows?: number; maxRows?: number } = false;
  @Input() rows: number = 4;

  @Input() name: string = '';
  @Input() spellcheck: boolean = true;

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

  @Output() onChange = new EventEmitter<Event>();
  @Output() onFocusIn = new EventEmitter<Event>();
  @Output() onFocusOut = new EventEmitter<Event>();

  @Output() onKeyDown = new EventEmitter<KeyboardEvent>();
  @Output() onKeyUp = new EventEmitter<KeyboardEvent>();
  @Output() onKeyPress = new EventEmitter<KeyboardEvent>();

  @Output() onPaste = new EventEmitter<ClipboardEvent>();
  @Output() onCut = new EventEmitter<ClipboardEvent>();
  @Output() onCopy = new EventEmitter<ClipboardEvent>();
}
