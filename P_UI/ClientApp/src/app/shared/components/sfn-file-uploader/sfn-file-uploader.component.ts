
import {
  Component,
  forwardRef,
  Input,
  OnDestroy,
  EventEmitter,
  Output
} from '@angular/core';

import { CommonModule } from '@angular/common';

import {
  ControlValueAccessor,
  NG_VALUE_ACCESSOR
} from '@angular/forms';

import {
  NzUploadFile,
  NzUploadModule
} from 'ng-zorro-antd/upload';

@Component({
  selector: 'sfn-file-uploader',
  standalone: true,
  imports: [
    CommonModule,
    NzUploadModule
  ],
  templateUrl: './sfn-file-uploader.component.html',
  styleUrl: './sfn-file-uploader.component.css',
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(
        () => SfnFileUploaderComponent
      ),
      multi: true
    }
  ]
})
export class SfnFileUploaderComponent
  implements ControlValueAccessor, OnDestroy {

  @Input() selectButtonText = 'انتخاب فایل';
  @Input() labelText = 'انتخاب تصویر';
  @Input() accept = 'image/*';
  @Input() maxFileSize = 5 * 1024 * 1024;


  @Input() fullFileTypeName: string | null = null;
  @Output() fullFileTypeNameChange = new EventEmitter<string | null>();

  @Input() fileType: string | null = null;
  @Output() fileTypeChange = new EventEmitter<string | null>();

  value: string | null = null;
  imgURL: string | null = null;
  errorMessage: string | null = null;
  disabled = false;

  private onChange: (value: string | null) => void =
    () => { };

  private onTouched: () => void = () => { };

  // دریافت مقدار از ngModel
  writeValue(value: string | null | undefined): void {
    this.value = value || null;
    this.updatePreview(this.value);
  }

  // ثبت تابع تغییر مقدار برای ngModel
  registerOnChange(
    fn: (value: string | null) => void
  ): void {
    this.onChange = fn;
  }

  // ثبت تابع لمس کنترل
  registerOnTouched(fn: () => void): void {
    this.onTouched = fn;
  }

  // پشتیبانی از غیرفعال کردن کنترل
  setDisabledState(isDisabled: boolean): void {
    this.disabled = isDisabled;
  }


  onFileSelected(event: Event): void {
    if (this.disabled) {
      return;
    }

    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];

    if (!file) {
      return;
    }

    if (file.size > this.maxFileSize) {
      this.errorMessage = 'حجم فایل بیشتر از حد مجاز است.';
      input.value = '';
      return;
    }

    this.errorMessage = null;

    const reader = new FileReader();

    reader.onload = () => {
      if (typeof reader.result !== 'string') {
        this.errorMessage = 'خواندن فایل ناموفق بود.';
        return;
      }

      const dataUrl = reader.result;
      const commaIndex = dataUrl.indexOf(',');

      if (commaIndex < 0) {
        this.errorMessage = 'ساختار فایل معتبر نیست.';
        return;
      }

      const base64 = dataUrl.substring(commaIndex + 1);

      // نوع فایل از نام فایل
      const extension = file.name.split('.').pop()?.toLowerCase() || '';

      this.fileType = extension;
      this.fileTypeChange.emit(extension);

      // نوع کامل فایل (MIME Type)
      this.fullFileTypeName = file.type || 'application/octet-stream';
      this.fullFileTypeNameChange.emit(this.fullFileTypeName);

      // مقدار اصلی فایل
      this.value = base64;
      this.imgURL = dataUrl;

      this.onChange(base64);
      this.onTouched();
    };

    reader.onerror = () => {
      this.errorMessage = 'خطا در خواندن فایل.';
    };

    reader.readAsDataURL(file);
  }

  // حذف فایل انتخاب‌شده
  clearFile(): void {
    if (this.disabled) {
      return;
    }

    this.value = null;
    this.imgURL = null;
    this.errorMessage = null;

    this.fileType = null;
    this.fullFileTypeName = null;

    this.fileTypeChange.emit(null);
    this.fullFileTypeNameChange.emit(null);

    this.onChange(null);
    this.onTouched();
  }

  // نمایش مقدار Base64 دریافتی از مدل
  private updatePreview(value: string | null): void {
    if (!value?.trim()) {
      this.imgURL = null;
      return;
    }

    const normalizedValue = value.trim();

    // اگر مقدار از قبل Data URL باشد
    if (normalizedValue.startsWith('data:')) {
      this.imgURL = normalizedValue;
      return;
    }

    // اگر Base64 خام باشد، نوع تصویر را از Header تشخیص بده
    const mimeType = this.detectImageMimeType(normalizedValue);

    if (!mimeType) {
      this.imgURL = null;
      return;
    }

    this.imgURL =
      `data:${mimeType};base64,${normalizedValue}`;
  }

  // تشخیص نوع رایج تصویر از امضای باینری
  private detectImageMimeType(base64: string): string | null {
    if (base64.startsWith('/9j/')) {
      return 'image/jpeg';
    }

    if (base64.startsWith('iVBORw0KGgo')) {
      return 'image/png';
    }

    if (base64.startsWith('R0lGOD')) {
      return 'image/gif';
    }

    if (base64.startsWith('UklGR')) {
      return 'image/webp';
    }

    if (base64.startsWith('Qk')) {
      return 'image/bmp';
    }

    // نوع فایل مشخص نیست
    return null;
  }

  ngOnDestroy(): void {
    // در این نسخه Object URL ایجاد نمی‌شود.
  }
}
