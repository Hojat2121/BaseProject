import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'sfn-switch',
  templateUrl: './sfn-switch.component.html',
  styleUrls: ['./sfn-switch.component.css'],
  standalone: true,
  imports: [FormsModule],
})
export class SfnSwitchComponent {

  @Input() label: string = 'عنوان';

  private _value: boolean = false;
  @Input()
  get value(): boolean {
    return this._value;
  }
  set value(val: boolean) {
    this._value = val;
    this.valueChange.emit(this._value);
  }

  @Output() valueChange = new EventEmitter<boolean>();

  toggle() {
    this.value = !this.value;
  }
}
