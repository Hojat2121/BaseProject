import { Component, EventEmitter, Input, Output, ViewChild, ElementRef, AfterViewInit, forwardRef } from '@angular/core';
import { FormsModule, ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';

@Component({
  selector: 'sfn-text-box',
  templateUrl: './sfn-text-box.component.html',
  styleUrls: ['./sfn-text-box.component.css'],
  standalone: true,
  imports: [FormsModule],
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => SfnTextBoxComponent),
      multi: true
    }
  ]
})
export class SfnTextBoxComponent implements ControlValueAccessor, AfterViewInit {

  @ViewChild('inputElement') inputElement!: ElementRef<HTMLInputElement>;

  @Input() rtlEnabled: boolean = true;
  @Input() setFocusIfEnabled: boolean = false;
  @Output() onKeyDown = new EventEmitter<KeyboardEvent>();

  private _disabled: boolean = false;
  @Input()
  set disabledInner(value: boolean) {
    this._disabled = value;
    if (this.setFocusIfEnabled && !value) {
      this.focusElement();
    }
  }
  get disabledInner(): boolean {
    return this._disabled;
  }
  get disabled(): boolean {
    return this._disabled;
  }

  value: string | number | null = null;

  private onChange: (_: any) => void = () => { };
  private onTouched: () => void = () => { };

  ngAfterViewInit() {
    if (this.setFocusIfEnabled && !this.disabled) {
      this.focusElement();
    }
  }

  focusElement(): void {
    if (this.inputElement) {
      this.inputElement.nativeElement.focus();
    }
  }

  onInput(value: string | number) {
    this.value = value;
    this.onChange(value);
  }

  writeValue(value: any): void {
    this.value = value;
  }

  registerOnChange(fn: any): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: any): void {
    this.onTouched = fn;
  }

  setDisabledState?(isDisabled: boolean): void {
    this._disabled = isDisabled;
  }

  onInputKeyDown(event: KeyboardEvent): void {
    this.onKeyDown.emit(event);
  }
}
