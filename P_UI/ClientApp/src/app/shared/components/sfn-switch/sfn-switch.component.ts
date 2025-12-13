import { Component, EventEmitter, forwardRef, Input, Output } from '@angular/core';
import { ControlValueAccessor, FormsModule, NG_VALUE_ACCESSOR } from '@angular/forms';

@Component({
  selector: 'sfn-switch',
  templateUrl: './sfn-switch.component.html',
  styleUrls: ['./sfn-switch.component.css'],
  standalone: true,
  imports: [FormsModule],
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => SfnSwitchComponent),
      multi: true
    }
  ]
})
export class SfnSwitchComponent implements ControlValueAccessor {

  @Input() label: string = 'عنوان';

  private _value: boolean = false;
  @Output() valueChange = new EventEmitter<boolean>();

  // ---------------------------
  // ControlValueAccessor methods
  // ---------------------------
  private onChange: any = () => { };
  private onTouched: any = () => { };

  get value(): boolean {
    return this._value;
  }

  set value(val: boolean) {
    if (val !== this._value) {
      this._value = val;
      this.onChange(val);
      this.valueChange.emit(val);
    }
  }

  writeValue(val: boolean): void {
    this._value = val ?? false;
  }

  registerOnChange(fn: any): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: any): void {
    this.onTouched = fn;
  }

  setDisabledState?(isDisabled: boolean): void {
    // اگر نیاز به غیرفعال کردن داشتیم
  }

  toggle() {
    this.value = !this.value;
    this.onTouched();
  }
}
