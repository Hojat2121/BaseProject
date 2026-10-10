import {
  Component,
  forwardRef,
  Input
} from '@angular/core';

import {
  ControlValueAccessor,
  FormsModule,
  NG_VALUE_ACCESSOR
} from '@angular/forms';

import {
  PersianDateTimePickerModule
} from '@s.motevalian/persian-date-time-picker';

@Component({
  selector: 'sfn-date-box',
  standalone: true,
  imports: [
    FormsModule,
    PersianDateTimePickerModule
  ],
  templateUrl: './sfn-date-box.component.html',
  styleUrls: ['./sfn-date-box.component.css'],
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(
        () => SfnDateBoxComponent
      ),
      multi: true
    }
  ]
})
export class SfnDateBoxComponent
  implements ControlValueAccessor {

  @Input() mode: 'day' | 'month' = 'day';

  @Input() placeholder = 'انتخاب تاریخ';

  @Input() required = false;

  @Input() disabled = false;

  @Input() minDate: Date | null = null;

  @Input() maxDate: Date | null = null;

  @Input() showToday = true;

  @Input() showClear = true;

  value: Date | string | null = null;

  private onChange:
    (value: Date | string | null) => void = () => {};

  private onTouched: () => void = () => {};

  get dateFormat(): string {
    return this.mode === 'month'
      ? 'yyyy/MM'
      : 'yyyy/MM/dd';
  }

  writeValue(
    value: Date | string | null
  ): void {
    if (value == null || value === '') {
      this.value = null;
      return;
    }

    if (value instanceof Date) {
      this.value = value;
      return;
    }

    const match = value.match(
      /^(\d{2})\/(\d{2})\/(\d{4})\s+(\d{2}):(\d{2}):(\d{2})$/
    );

    if (match) {
      const month = Number(match[1]);
      const day = Number(match[2]);
      const year = Number(match[3]);
      const hour = Number(match[4]);
      const minute = Number(match[5]);
      const second = Number(match[6]);
      const date =
        this.mode === 'month'
          ? new Date(
            year,
            month,
            day,
            hour,
            minute,
            second
          )
          : new Date(
            year,
            month -1,
            day,
            hour,
            minute,
            second
          );
      this.value = Number.isNaN(date.getTime())
        ? null
        : date;

      return;
    }

    this.value = value;
  }

  registerOnChange(
    fn: (value: Date | string | null) => void
  ): void {
    this.onChange = fn;
  }

  registerOnTouched(
    fn: () => void
  ): void {
    this.onTouched = fn;
  }

  setDisabledState(
    isDisabled: boolean
  ): void {
    this.disabled = isDisabled;
  }

  onValueChange(

    value: Date | string | null
  ): void {

    console.log('Picker value:', value);
    console.log(
      'Picker date:',
      value instanceof Date ? value.toString() : value
    );


    this.value = value;

    this.onChange(value);

    this.onTouched();
  }
}
