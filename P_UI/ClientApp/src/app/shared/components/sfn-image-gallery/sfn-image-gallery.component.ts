import {
  Component,
  EventEmitter,
  HostListener,
  Input,
  OnChanges,
  OnDestroy,
  Output,
  SimpleChanges
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FilesMainModel } from '../../../features/security/files/models/files-main-model';
import { SfnServerPortService } from '../../../shared/public-service';

export interface SfnGalleryImage {
  src?: string | null;
  url?: string | null;
  image?: string | null;
  big?: string | null;
  medium?: string | null;
  small?: string | null;
  thumbnail?: string | null;
  altText?: string | null;
  description?: string | null;
  title?: string | null;
  base64?: string | null;
  filesName?: string | null;
  filesEnName?: string | null;
}

type GalleryItem = SfnGalleryImage | FilesMainModel | string;

@Component({
  selector: 'sfn-image-gallery',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './sfn-image-gallery.component.html',
  styleUrls: ['./sfn-image-gallery.component.css']
})
export class SfnImageGalleryComponent implements OnChanges, OnDestroy {

  @Input() dataSource: GalleryItem[] = [];
  @Input() images: GalleryItem[] = [];

  @Input() height: number | string = 450;
  @Input() startIndex = 0;

  @Input() showCounter = true;
  @Input() showThumbnails = true;
  @Input() enableZoom = true;
  @Input() enableRotation = true;
  @Input() enableLightbox = true;

  @Output() change = new EventEmitter<number>();
  @Output() imageChange = new EventEmitter<GalleryItem | null>();

  currentIndex = 0;
  isLightboxOpen = false;

  zoomLevel = 1;
  rotation = 0;

  private previousBodyOverflow = '';

  /**
   * Cache آدرس تصاویر دریافت‌شده از سرور
   * کلید Cache همان recordID فایل است.
   */
  private imageUrlCache = new Map<string, string>();

  /**
   * جلوگیری از ارسال درخواست تکراری برای یک تصویر
   */
  private imageLoadingCache = new Map<string, Promise<string>>();

  /**
   * نگهداری ObjectURLها برای آزادسازی حافظه
   */
  private objectUrls = new Set<string>();

  /**
   * آدرس API دریافت تصویر
   */
  private readonly imageContentUrl =
    'api/Security/Files/GetFileContent';

  /**
   * آدرس API دانلود فایل
   */
  private readonly downloadContentUrl =
    'api/Security/Files/DownloadFiles';

  constructor(
    private sfnServerPortService: SfnServerPortService
  ) { }

  ngOnChanges(changes: SimpleChanges): void {
    if (
      changes['dataSource'] ||
      changes['images'] ||
      changes['startIndex']
    ) {
      this.currentIndex = this.clampIndex(this.startIndex);
      this.resetTransform();

      // دریافت تصاویر به‌صورت غیرهم‌زمان
      this.loadGalleryImages();
    }
  }

  ngOnDestroy(): void {
    this.restoreBodyScroll();
    this.clearImageCache();
  }

  // ---------------------------------------------------------
  // اطلاعات گالری
  // ---------------------------------------------------------

  get galleryImages(): GalleryItem[] {
    return this.images?.length
      ? this.images
      : (this.dataSource ?? []);
  }

  get currentImage(): GalleryItem | null {
    return this.galleryImages[this.currentIndex] ?? null;
  }

  get imageUrl(): string {
    return this.getImageUrl(this.currentImage);
  }

  get imageAlt(): string {
    const item = this.currentImage;

    if (!item) {
      return `تصویر ${this.currentIndex + 1}`;
    }

    if (typeof item === 'string') {
      return this.getFileName(item) || `تصویر ${this.currentIndex + 1}`;
    }

    const fields = this.getGalleryFields(item);

    return String(
      fields.altText ??
      fields.description ??
      fields.title ??
      this.getFileName(item) ??
      `تصویر ${this.currentIndex + 1}`
    );
  }

  get imageCaption(): string {
    const item = this.currentImage;

    if (!item || typeof item === 'string') {
      return '';
    }

    const fields = this.getGalleryFields(item);

    return String(
      fields.description ??
      fields.title ??
      this.getFileName(item) ??
      ''
    );
  }

  get galleryHeight(): string {
    return typeof this.height === 'number'
      ? `${this.height}px`
      : this.height;
  }

  get hasImages(): boolean {
    return this.galleryImages.length > 0;
  }

  get zoomLabel(): string {
    return `${Math.round(this.zoomLevel * 100)}٪`;
  }

  get currentFileName(): string {
    return this.getFileName(this.currentImage);
  }

  get currentFileExtension(): string {
    return this.getFileExtension(this.currentImage);
  }

  get currentFileIcon(): string {
    return this.getFileIcon(this.currentImage);
  }

  get isCurrentImage(): boolean {
    return this.isImageFile(this.currentImage);
  }

  // ---------------------------------------------------------
  // مدیریت دریافت تصاویر
  // ---------------------------------------------------------

  /**
   * تصاویر گالری را بررسی می‌کند.
   * اگر تصویر URL یا Base64 نداشته باشد، با recordID از سرور می‌گیرد.
   */
  private loadGalleryImages(): void {
    const items = this.galleryImages;

    for (const item of items) {
      if (!this.isImageFile(item)) {
        continue;
      }

      if (this.getExistingImageUrl(item)) {
        continue;
      }

      const recordID = this.getRecordID(item);

      if (!recordID) {
        continue;
      }

      // دریافت تصاویر بدون متوقف کردن حلقه
      void this.loadImageUrl(item).catch(error => {
        console.error(
          'خطا در دریافت تصویر گالری:',
          recordID,
          error
        );
      });
    }
  }

  /**
   * دریافت تصویر با recordID و ذخیره در Cache
   */
  private async loadImageUrl(item: GalleryItem): Promise<string> {
    if (!this.isImageFile(item)) {
      return '';
    }

    const existingUrl = this.getExistingImageUrl(item);

    if (existingUrl) {
      return existingUrl;
    }

    const recordID = this.getRecordID(item);

    if (!recordID) {
      return '';
    }

    // بررسی Cache
    const cachedUrl = this.imageUrlCache.get(recordID);

    if (cachedUrl) {
      return cachedUrl;
    }

    // بررسی درخواست در حال اجرا
    const pendingRequest = this.imageLoadingCache.get(recordID);

    if (pendingRequest) {
      return pendingRequest;
    }

    const request = this.sfnServerPortService
      .getFileBlob(
        this.imageContentUrl,
        { RecordID: recordID }
      )
      .then(blob => {

        if (!blob.type.toLowerCase().startsWith('image/')) {
          throw new Error(
            `نوع محتوای دریافتی تصویر نیست: ${blob.type}`
          );
        }

        const objectUrl = URL.createObjectURL(blob);

        this.objectUrls.add(objectUrl);
        this.imageUrlCache.set(recordID, objectUrl);

        return objectUrl;
      })
      .finally(() => {
        this.imageLoadingCache.delete(recordID);
      });

    this.imageLoadingCache.set(recordID, request);

    return request;
  }

  /**
   * آدرس‌های موجود در مدل را بررسی می‌کند.
   * این متد برای سازگاری با داده‌های قدیمی نگه داشته شده است.
   */
  private getExistingImageUrl(item: GalleryItem | null): string {
    if (!item) {
      return '';
    }

    if (typeof item === 'string') {
      return this.normalizeImageUrl(item);
    }

    const fields = this.getGalleryFields(item);
    const dynamicFields = item as any;

    // ابتدا آدرس‌های آماده تصویر
    const urlCandidates = [
      fields.big,
      fields.src,
      fields.url,
      fields.image,
      fields.medium,
      fields.small,
      fields.thumbnail
    ];

    for (const candidate of urlCandidates) {
      const value = String(candidate ?? '').trim();

      if (value) {
        return this.normalizeImageUrl(value);
      }
    }

    // سازگاری با فیلدهای Base64 قدیمی
    const base64Candidates = [
      fields.base64,
      dynamicFields.systemFileBase64Image,
      dynamicFields.systemFileBase64,
      dynamicFields.smallSystemFileBase64Image
    ];

    for (const candidate of base64Candidates) {
      const value = String(candidate ?? '').trim();

      if (!value) {
        continue;
      }

      if (/^data:image\//i.test(value)) {
        return this.normalizeImageUrl(value);
      }

      const normalizedBase64 = value
        .replace(/\s/g, '');

      const extension = this.getFileExtension(item);

      const mimeType = this.getImageMimeType(
        normalizedBase64,
        extension
      );

      return `data:${mimeType};base64,${normalizedBase64}`;
    }

    return '';
  }

  /**
   * استخراج recordID از مدل
   */
  private getRecordID(item: GalleryItem | null): string {
    if (!item || typeof item === 'string') {
      return '';
    }

    const dynamicFields = item as any;

    return String(
      dynamicFields.recordID ??
      dynamicFields.RecordID ??
      ''
    ).trim();
  }

  /**
   * آزادسازی URLهای ساخته‌شده
   */
  private clearImageCache(): void {
    for (const objectUrl of this.objectUrls) {
      URL.revokeObjectURL(objectUrl);
    }

    this.objectUrls.clear();
    this.imageUrlCache.clear();
    this.imageLoadingCache.clear();
  }

  // ---------------------------------------------------------
  // انتخاب تصویر
  // ---------------------------------------------------------

  selectImage(index: number): void {
    if (!this.galleryImages.length) {
      return;
    }

    this.currentIndex = this.clampIndex(index);
    this.resetTransform();

    this.change.emit(this.currentIndex);
    this.imageChange.emit(this.currentImage);

    // اگر تصویر از سرور دریافت نشده باشد، دریافت شود.
    const item = this.currentImage;

    if (item && this.isImageFile(item)) {
      void this.loadImageUrl(item).catch(error => {
        console.error('خطا در دریافت تصویر:', error);
      });
    }
  }

  previous(): void {
    const count = this.galleryImages.length;

    if (count < 2) {
      return;
    }

    this.selectImage(
      (this.currentIndex - 1 + count) % count
    );
  }

  next(): void {
    const count = this.galleryImages.length;

    if (count < 2) {
      return;
    }

    this.selectImage(
      (this.currentIndex + 1) % count
    );
  }

  // ---------------------------------------------------------
  // Lightbox
  // ---------------------------------------------------------

  openLightbox(): void {
    if (
      !this.enableLightbox ||
      !this.hasImages ||
      !this.isCurrentImage
    ) {
      return;
    }

    if (!this.isLightboxOpen) {
      this.previousBodyOverflow = document.body.style.overflow;
      document.body.style.overflow = 'hidden';
    }

    this.isLightboxOpen = true;
  }

  closeLightbox(): void {
    this.isLightboxOpen = false;
    this.restoreBodyScroll();
  }

  zoomIn(): void {
    if (!this.enableZoom || !this.isCurrentImage) {
      return;
    }

    this.zoomLevel = Math.min(
      4,
      +(this.zoomLevel + 0.25).toFixed(2)
    );
  }

  zoomOut(): void {
    if (!this.enableZoom || !this.isCurrentImage) {
      return;
    }

    this.zoomLevel = Math.max(
      0.5,
      +(this.zoomLevel - 0.25).toFixed(2)
    );
  }

  resetZoom(): void {
    this.zoomLevel = 1;
  }

  rotateLeft(): void {
    if (!this.enableRotation || !this.isCurrentImage) {
      return;
    }

    this.rotation = (this.rotation - 90 + 360) % 360;
  }

  rotateRight(): void {
    if (!this.enableRotation || !this.isCurrentImage) {
      return;
    }

    this.rotation = (this.rotation + 90) % 360;
  }

  onBackdropClick(event: MouseEvent): void {
    if (event.target === event.currentTarget) {
      this.closeLightbox();
    }
  }

  @HostListener('document:keydown', ['$event'])
  onDocumentKeydown(event: KeyboardEvent): void {
    if (!this.isLightboxOpen) {
      return;
    }

    switch (event.key) {
      case 'Escape':
        this.closeLightbox();
        break;

      case 'ArrowLeft':
        this.next();
        break;

      case 'ArrowRight':
        this.previous();
        break;

      case '+':
      case '=':
        this.zoomIn();
        break;

      case '-':
        this.zoomOut();
        break;
    }
  }

  // ---------------------------------------------------------
  // تشخیص نوع فایل
  // ---------------------------------------------------------

  isImageFile(item: GalleryItem | null): boolean {
    if (!item) {
      return false;
    }

    if (typeof item === 'string') {
      const source = item.trim();

      if (!source) {
        return false;
      }

      if (/^data:image\//i.test(source)) {
        return true;
      }

      const extension = this.getFileExtension(source);

      if (extension) {
        return this.isImageExtension(extension);
      }

      return /^https?:\/\/.+\.(jpg|jpeg|png|gif|webp|bmp|svg|avif|tif|tiff)(?:[?#].*)?$/i
        .test(source);
    }

    const fields = this.getGalleryFields(item);
    const dynamicFields = item as any;

    // بررسی پسوند
    const extension = this.getFileExtension(item);

    if (extension) {
      return this.isImageExtension(extension);
    }

    // بررسی MIME Type
    const mimeTypes = [
      dynamicFields.fullFileTypeName,
      dynamicFields.mimeType,
      dynamicFields.contentType,
      dynamicFields.fileType
    ];

    for (const value of mimeTypes) {
      const mimeType = String(value ?? '')
        .split(';')[0]
        .trim()
        .toLowerCase();

      if (mimeType.startsWith('image/')) {
        return true;
      }

      if (this.isImageExtension(mimeType.replace(/^\./, ''))) {
        return true;
      }
    }

    // بررسی Data URL
    const sources = [
      fields.big,
      fields.src,
      fields.url,
      fields.image,
      fields.medium,
      fields.small,
      fields.thumbnail,
      fields.base64,
      dynamicFields.systemFileBase64Image,
      dynamicFields.systemFileBase64,
      dynamicFields.smallSystemFileBase64Image
    ];

    for (const value of sources) {
      const source = String(value ?? '').trim();

      if (/^data:image\//i.test(source)) {
        return true;
      }
    }

    // بررسی امضای Base64
    const base64Candidates = [
      fields.base64,
      dynamicFields.systemFileBase64Image,
      dynamicFields.systemFileBase64,
      dynamicFields.smallSystemFileBase64Image
    ];

    for (const candidate of base64Candidates) {
      let base64 = String(candidate ?? '').trim();

      if (!base64) {
        continue;
      }

      if (base64.includes(',')) {
        base64 = base64.substring(base64.indexOf(',') + 1);
      }

      base64 = base64.replace(/\s/g, '');

      if (
        base64.startsWith('/9j/') ||
        base64.startsWith('iVBORw0KGgo') ||
        base64.startsWith('R0lGOD') ||
        base64.startsWith('UklGR') ||
        base64.startsWith('PHN2Zy')
      ) {
        return true;
      }
    }

    return false;
  }

  // ---------------------------------------------------------
  // نام فایل
  // ---------------------------------------------------------

  getFileName(item: GalleryItem | null): string {
    if (!item) {
      return '';
    }

    if (typeof item === 'string') {
      if (/^data:/i.test(item)) {
        return '';
      }

      try {
        const path = new URL(
          item,
          window.location.origin
        ).pathname;

        return decodeURIComponent(
          path.substring(path.lastIndexOf('/') + 1)
        );
      } catch {
        return item.split(/[?#]/)[0].split('/').pop() ?? '';
      }
    }

    const fields = this.getGalleryFields(item);

    const candidates = [
      fields.filesEnName,
      fields.filesName,
      fields.title
    ]
      .map(value => String(value ?? '').trim())
      .filter(Boolean);

    const nameWithExtension = candidates.find(
      name => /\.[a-z0-9]{1,10}$/i.test(name)
    );

    return nameWithExtension || candidates[0] || '';
  }

  // ---------------------------------------------------------
  // پسوند فایل
  // ---------------------------------------------------------

  getFileExtension(item: GalleryItem | null): string {
    if (!item) {
      return '';
    }

    const getExtension = (value: unknown): string => {
      const text = String(value ?? '').trim();

      if (!text || /^data:/i.test(text)) {
        return '';
      }

      const mime = text.toLowerCase().split(';')[0].trim();

      const mimeExtensions: Record<string, string> = {
        'application/pdf': 'pdf',
        'application/msword': 'doc',
        'application/vnd.openxmlformats-officedocument.wordprocessingml.document': 'docx',
        'application/vnd.ms-excel': 'xls',
        'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet': 'xlsx',
        'application/vnd.ms-excel.sheet.macroenabled.12': 'xlsm',
        'application/vnd.ms-word.document.macroenabled.12': 'docm',
        'application/vnd.ms-powerpoint': 'ppt',
        'application/vnd.openxmlformats-officedocument.presentationml.presentation': 'pptx',
        'text/csv': 'csv',
        'text/plain': 'txt',
        'image/jpeg': 'jpg',
        'image/png': 'png',
        'image/gif': 'gif',
        'image/webp': 'webp',
        'image/bmp': 'bmp',
        'image/svg+xml': 'svg',
        'image/tiff': 'tiff'
      };

      if (mimeExtensions[mime]) {
        return mimeExtensions[mime];
      }

      const clean = text.split(/[?#]/)[0];
      const name = clean.split('/').pop() ?? clean;
      const match = name.match(/\.([a-z0-9]{1,10})$/i);

      if (match) {
        return match[1].toLowerCase();
      }

      const normalized = text.replace(/^\./, '').toLowerCase();

      if (/^(pdf|doc|docx|docm|xls|xlsx|xlsm|csv|ppt|pptx|pptm|txt|zip|rar|7z|jpg|jpeg|png|gif|webp|bmp|svg|avif|tif|tiff|log|mp3|wav|ogg|mp4|avi|mov|webm)$/i.test(normalized)) {
        return normalized;
      }

      return '';
    };

    if (typeof item === 'string') {
      return getExtension(item);
    }

    const fields = this.getGalleryFields(item);
    const dynamicFields = item as any;

    const mimeOrTypeCandidates = [
      dynamicFields.fullFileTypeName,
      dynamicFields.mimeType,
      dynamicFields.contentType,
      dynamicFields.fileType,
      dynamicFields.fileTypeEnName,
      dynamicFields.fileExtension,
      dynamicFields.extension,
      fields.filesEnName,
      fields.filesName,
      fields.title
    ];

    for (const candidate of mimeOrTypeCandidates) {
      const extension = getExtension(candidate);

      if (extension) {
        return extension;
      }
    }

    const urlCandidates = [
      fields.src,
      fields.url,
      fields.image,
      fields.big,
      fields.medium,
      fields.small,
      fields.thumbnail
    ];

    for (const candidate of urlCandidates) {
      const extension = getExtension(candidate);

      if (extension) {
        return extension;
      }
    }

    const base64Candidates = [
      fields.base64,
      dynamicFields.systemFileBase64,
      dynamicFields.systemFileBase64Image,
      dynamicFields.smallSystemFileBase64Image
    ];

    for (const candidate of base64Candidates) {
      const base64 = String(candidate ?? '')
        .replace(/^data:[^,]*,/i, '')
        .replace(/\s/g, '');

      if (base64.startsWith('JVBERi0')) return 'pdf';
      if (base64.startsWith('/9j/')) return 'jpg';
      if (base64.startsWith('iVBORw0KGgo')) return 'png';
      if (base64.startsWith('R0lGOD')) return 'gif';
      if (base64.startsWith('UklGR')) return 'webp';
    }

    return '';
  }

  // ---------------------------------------------------------
  // آیکون فایل
  // ---------------------------------------------------------

  getFileIcon(item: GalleryItem | null): string {
    if (this.isImageFile(item)) {
      return '🖼️';
    }

    switch (this.getFileExtension(item)) {
      case 'pdf':
        return '📕';

      case 'xls':
      case 'xlsx':
      case 'csv':
        return '📗';

      case 'doc':
      case 'docx':
        return '📘';

      case 'ppt':
      case 'pptx':
        return '📙';

      case 'zip':
      case 'rar':
      case '7z':
        return '🗜️';

      case 'txt':
      case 'log':
        return '📝';

      case 'mp3':
      case 'wav':
      case 'ogg':
        return '🎵';

      case 'mp4':
      case 'avi':
      case 'mov':
      case 'webm':
        return '🎬';

      default:
        return '📄';
    }
  }

  getFileExtensionLabel(item: GalleryItem | null): string {
    return this.getFileExtension(item).toUpperCase() || 'FILE';
  }

  // ---------------------------------------------------------
  // تصویر بندانگشتی
  // ---------------------------------------------------------

  thumbnailUrl(item: GalleryItem): string {
    if (!this.isImageFile(item)) {
      return '';
    }

    if (typeof item === 'string') {
      return this.normalizeImageUrl(item);
    }

    const fields = this.getGalleryFields(item);

    // اولویت با تصاویر کوچک‌تر
    const candidates = [
      fields.thumbnail,
      fields.small,
      fields.medium,
      fields.src,
      fields.url,
      fields.image,
      fields.big
    ];

    for (const candidate of candidates) {
      const value = String(candidate ?? '').trim();

      if (value) {
        return this.normalizeImageUrl(value);
      }
    }

    // اگر تصویر در مدل نبود، از Cache استفاده کن.
    const recordID = this.getRecordID(item);

    if (recordID) {
      const cachedUrl = this.imageUrlCache.get(recordID);

      if (cachedUrl) {
        return cachedUrl;
      }
    }

    // سازگاری با Base64 قدیمی
    const existingUrl = this.getExistingImageUrl(item);

    if (existingUrl) {
      return existingUrl;
    }

    // درخواست تصویر در پس‌زمینه
    void this.loadImageUrl(item).catch(error => {
      console.error('خطا در دریافت تصویر بندانگشتی:', error);
    });

    return '';
  }

  thumbnailAlt(index: number): string {
    return `پیش‌نمایش فایل ${index + 1}`;
  }

  trackByIndex(index: number): number {
    return index;
  }

  // ---------------------------------------------------------
  // باز کردن تصویر یا دانلود فایل
  // ---------------------------------------------------------

  async openCurrentFile(): Promise<void> {
    const item = this.currentImage;

    if (!item) {
      return;
    }

    let fileName = this.currentFileName.trim();

    let extension = this.currentFileExtension
      .trim()
      .toLowerCase()
      .replace(/^\./, '');

    try {
      // اگر مدل دارای recordID باشد و فایل URL یا Base64 نداشته باشد،
      // فایل مستقیماً از API دریافت می‌شود.
      if (
        typeof item !== 'string' &&
        this.getRecordID(item) &&
        !this.getExistingImageUrl(item)
      ) {
        await this.openRecordFile(item);
        return;
      }

      let source = '';

      if (typeof item === 'string') {
        source = item.trim();
      } else {
        const fields = this.getGalleryFields(item);
        const dynamicFields = item as any;

        source = String(
          fields.base64 ??
          dynamicFields.systemFileBase64 ??
          dynamicFields.systemFileBase64Image ??
          ''
        ).trim();

        if (!source) {
          source = this.getImageUrl(item).trim();
        }

        const nameCandidates = [
          fields.filesEnName,
          fields.filesName,
          fields.title
        ]
          .map(value => String(value ?? '').trim())
          .filter(Boolean);

        const nameWithExtension = nameCandidates.find(
          name => /\.[a-z0-9]{1,10}$/i.test(name.split(/[?#]/)[0])
        );

        const modelFileName =
          nameWithExtension ||
          nameCandidates[0] ||
          '';

        if (modelFileName) {
          fileName = modelFileName;
        }

        const mimeType = String(
          dynamicFields.fullFileTypeName ??
          dynamicFields.mimeType ??
          dynamicFields.contentType ??
          dynamicFields.fileType ??
          ''
        ).trim();

        const modelExtension = this.getActualFileExtension(
          fileName,
          mimeType
        );

        if (modelExtension) {
          extension = modelExtension;
        }
      }

      if (!source) {
        console.warn(
          'محتوای فایل برای باز کردن یا دانلود موجود نیست.'
        );
        return;
      }

      // اگر URL مستقیم باشد
      if (/^https?:\/\//i.test(source)) {
        try {
          const response = await fetch(source);

          if (!response.ok) {
            throw new Error(
              `دریافت فایل ناموفق بود: ${response.status}`
            );
          }

          const responseBlob = await response.blob();

          const responseMime =
            response.headers.get('content-type') ||
            responseBlob.type ||
            '';

          const detectedExtension = await this.detectFileExtension(
            responseBlob,
            extension,
            responseMime
          );

          if (detectedExtension) {
            extension = detectedExtension;
          }

          fileName = this.ensureFileExtension(
            fileName,
            extension
          );

          if (extension === 'pdf') {
            this.openPdfBlob(responseBlob, fileName);
          } else {
            this.downloadBlob(responseBlob, fileName);
          }

          return;
        } catch (fetchError) {
          console.warn(
            'خواندن مستقیم فایل ممکن نبود؛ دانلود با URL انجام می‌شود.',
            fetchError
          );

          fileName = this.ensureFileExtension(
            fileName,
            extension
          );

          if (extension === 'pdf') {
            const newWindow = window.open(
              source,
              '_blank',
              'noopener'
            );

            if (!newWindow) {
              this.downloadUrl(source, fileName);
            }
          } else {
            this.downloadUrl(source, fileName);
          }

          return;
        }
      }

      let blob: Blob;

      if (/^data:/i.test(source)) {
        const response = await fetch(source);

        if (!response.ok) {
          throw new Error(
            `خواندن Data URL ناموفق بود: ${response.status}`
          );
        }

        blob = await response.blob();
      } else {
        const base64 = source
          .replace(/^data:[^,]*;base64,/i, '')
          .replace(/\s/g, '');

        const binary = atob(base64);
        const bytes = new Uint8Array(binary.length);

        for (let i = 0; i < binary.length; i++) {
          bytes[i] = binary.charCodeAt(i);
        }

        blob = new Blob([bytes], {
          type: this.getMimeType(extension)
        });
      }

      const detectedExtension = await this.detectFileExtension(
        blob,
        extension,
        blob.type
      );

      if (detectedExtension) {
        extension = detectedExtension;
      }

      fileName = this.ensureFileExtension(
        fileName,
        extension
      );

      if (extension === 'pdf') {
        this.openPdfBlob(blob, fileName);
      } else {
        this.downloadBlob(blob, fileName);
      }

    } catch (error) {
      console.error(
        'باز کردن فایل با خطا مواجه شد:',
        error
      );
    }
  }

  /**
   * دریافت فایل غیرتصویری از API با recordID
   */
  private async openRecordFile(item: GalleryItem): Promise<void> {
    const recordID = this.getRecordID(item);

    if (!recordID) {
      return;
    }

    const dynamicFields = item as any;

    let fileName = this.getFileName(item);

    let extension = this.getFileExtension(item);

    const mimeType = String(
      dynamicFields.fullFileTypeName ??
      dynamicFields.mimeType ??
      dynamicFields.contentType ??
      dynamicFields.fileType ??
      ''
    ).trim();

    const newWindow = extension === 'pdf'
      ? window.open('about:blank', '_blank')
      : null;

    try {
      const blob = await this.sfnServerPortService.getFileBlob(
        this.downloadContentUrl,
        { RecordID: recordID }
      );

      const detectedExtension = await this.detectFileExtension(
        blob,
        extension,
        blob.type || mimeType
      );

      if (detectedExtension) {
        extension = detectedExtension;
      }

      fileName = this.ensureFileExtension(
        fileName,
        extension
      );

      if (extension === 'pdf') {
        const objectUrl = URL.createObjectURL(blob);

        this.objectUrls.add(objectUrl);

        if (newWindow) {
          newWindow.location.href = objectUrl;
        } else {
          this.downloadUrl(objectUrl, fileName);
        }
      } else {
        if (newWindow) {
          newWindow.close();
        }

        this.downloadBlob(blob, fileName);
      }

    } catch (error) {
      if (newWindow) {
        newWindow.close();
      }

      console.error(
        'دریافت فایل از سرور با خطا مواجه شد:',
        error
      );
    }
  }

  /**
   * باز کردن PDF
   */
  private openPdfBlob(blob: Blob, fileName: string): void {
    const objectUrl = URL.createObjectURL(blob);

    this.objectUrls.add(objectUrl);

    const newWindow = window.open(objectUrl, '_blank');

    if (!newWindow) {
      this.downloadUrl(objectUrl, fileName);
    }
  }

  // ---------------------------------------------------------
  // تشخیص نوع واقعی فایل
  // ---------------------------------------------------------

  private async detectFileExtension(
    blob: Blob,
    fallbackExtension: string = '',
    mimeType: string = ''
  ): Promise<string> {

    const buffer = await blob.arrayBuffer();
    const bytes = new Uint8Array(buffer);

    // PDF
    if (
      bytes.length >= 5 &&
      bytes[0] === 0x25 &&
      bytes[1] === 0x50 &&
      bytes[2] === 0x44 &&
      bytes[3] === 0x46 &&
      bytes[4] === 0x2D
    ) {
      return 'pdf';
    }

    // JPEG
    if (
      bytes.length >= 3 &&
      bytes[0] === 0xFF &&
      bytes[1] === 0xD8 &&
      bytes[2] === 0xFF
    ) {
      return 'jpg';
    }

    // PNG
    if (
      bytes.length >= 8 &&
      bytes[0] === 0x89 &&
      bytes[1] === 0x50 &&
      bytes[2] === 0x4E &&
      bytes[3] === 0x47
    ) {
      return 'png';
    }

    // GIF
    if (
      bytes.length >= 6 &&
      String.fromCharCode(...bytes.slice(0, 6)).startsWith('GIF8')
    ) {
      return 'gif';
    }

    // WEBP
    if (
      bytes.length >= 12 &&
      String.fromCharCode(...bytes.slice(0, 4)) === 'RIFF' &&
      String.fromCharCode(...bytes.slice(8, 12)) === 'WEBP'
    ) {
      return 'webp';
    }

    // فایل‌های Office جدید و ZIP
    if (
      bytes.length >= 4 &&
      bytes[0] === 0x50 &&
      bytes[1] === 0x4B
    ) {
      const containsAscii = (needle: string): boolean => {
        const target = new TextEncoder().encode(
          needle.toLowerCase()
        );

        if (target.length > bytes.length) {
          return false;
        }

        outer: for (
          let i = 0;
          i <= bytes.length - target.length;
          i++
        ) {
          for (let j = 0; j < target.length; j++) {
            let value = bytes[i + j];

            if (value >= 65 && value <= 90) {
              value += 32;
            }

            if (value !== target[j]) {
              continue outer;
            }
          }

          return true;
        }

        return false;
      };

      if (
        containsAscii('word/document.xml') ||
        containsAscii('word/styles.xml') ||
        containsAscii('word/numbering.xml') ||
        containsAscii('word/_rels/')
      ) {
        return 'docx';
      }

      if (
        containsAscii('xl/workbook.xml') ||
        containsAscii('xl/worksheets/') ||
        containsAscii('xl/sharedStrings.xml') ||
        containsAscii('xl/styles.xml')
      ) {
        return 'xlsx';
      }

      if (
        containsAscii('ppt/presentation.xml') ||
        containsAscii('ppt/slides/') ||
        containsAscii('ppt/slideMasters/')
      ) {
        return 'pptx';
      }

      return 'zip';
    }

    // فایل‌های قدیمی Office
    const isOle =
      bytes.length >= 8 &&
      bytes[0] === 0xD0 &&
      bytes[1] === 0xCF &&
      bytes[2] === 0x11 &&
      bytes[3] === 0xE0 &&
      bytes[4] === 0xA1 &&
      bytes[5] === 0xB1 &&
      bytes[6] === 0x1A &&
      bytes[7] === 0xE1;

    if (isOle) {
      const mimeExtension = this.getActualFileExtension(
        '',
        mimeType
      );

      if (
        ['doc', 'xls', 'ppt'].includes(mimeExtension)
      ) {
        return mimeExtension;
      }

      if (
        ['doc', 'xls', 'ppt'].includes(fallbackExtension)
      ) {
        return fallbackExtension;
      }

      return '';
    }

    const mimeExtension = this.getActualFileExtension(
      '',
      mimeType
    );

    return mimeExtension || fallbackExtension;
  }

  // ---------------------------------------------------------
  // ابزارهای فایل
  // ---------------------------------------------------------

  private ensureFileExtension(
    fileName: string,
    extension: string
  ): string {
    const cleanExtension = (extension || '')
      .trim()
      .toLowerCase()
      .replace(/^\./, '');

    const cleanName = (fileName || '').trim();

    if (!cleanName) {
      return `file.${cleanExtension || 'bin'}`;
    }

    if (!cleanExtension) {
      return cleanName;
    }

    const existingExtension = cleanName
      .split(/[?#]/)[0]
      .match(/\.([a-z0-9]{1,10})$/i)?.[1]
      ?.toLowerCase();

    if (existingExtension === cleanExtension) {
      return cleanName;
    }

    if (existingExtension) {
      return cleanName.replace(
        /\.[a-z0-9]{1,10}$/i,
        `.${cleanExtension}`
      );
    }

    return `${cleanName}.${cleanExtension}`;
  }

  private downloadBlob(blob: Blob, fileName: string): void {
    const objectUrl = URL.createObjectURL(blob);

    this.objectUrls.add(objectUrl);

    this.downloadUrl(objectUrl, fileName);
  }

  private getActualFileExtension(
    fileName: string,
    mimeType: string = ''
  ): string {
    const name = (fileName || '').trim();

    const match = name
      .split(/[?#]/)[0]
      .match(/\.([a-zA-Z0-9]+)$/);

    if (match) {
      return match[1].toLowerCase();
    }

    const mime = (mimeType || '')
      .split(';')[0]
      .trim()
      .toLowerCase();

    const mimeExtensions: Record<string, string> = {
      'application/pdf': 'pdf',
      'application/msword': 'doc',
      'application/vnd.openxmlformats-officedocument.wordprocessingml.document': 'docx',
      'application/vnd.ms-excel': 'xls',
      'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet': 'xlsx',
      'application/vnd.ms-excel.sheet.macroenabled.12': 'xlsm',
      'application/vnd.ms-word.document.macroenabled.12': 'docm',
      'application/vnd.ms-powerpoint': 'ppt',
      'application/vnd.openxmlformats-officedocument.presentationml.presentation': 'pptx',
      'text/csv': 'csv',
      'text/plain': 'txt',
      'image/jpeg': 'jpg',
      'image/png': 'png',
      'image/gif': 'gif',
      'image/webp': 'webp',
      'image/bmp': 'bmp',
      'image/svg+xml': 'svg',
      'image/tiff': 'tiff'
    };

    return mimeExtensions[mime] || '';
  }

  private getGalleryFields(item: GalleryItem): SfnGalleryImage {
    return item as SfnGalleryImage;
  }

  private isImageExtension(extension: string): boolean {
    return /^(jpg|jpeg|png|gif|webp|bmp|svg|avif|tif|tiff)$/i
      .test(extension);
  }

  // ---------------------------------------------------------
  // آدرس تصویر
  // ---------------------------------------------------------

  private getImageUrl(item: GalleryItem | null): string {
    if (!item) {
      return '';
    }

    // ورودی رشته‌ای
    if (typeof item === 'string') {
      return this.normalizeImageUrl(item);
    }

    // ابتدا Cache
    const recordID = this.getRecordID(item);

    if (recordID) {
      const cachedUrl = this.imageUrlCache.get(recordID);

      if (cachedUrl) {
        return cachedUrl;
      }
    }

    // سپس آدرس یا Base64 موجود در مدل
    const existingUrl = this.getExistingImageUrl(item);

    if (existingUrl) {
      return existingUrl;
    }

    // اگر اطلاعات تصویر موجود نیست، از سرور دریافت کن.
    if (recordID && this.isImageFile(item)) {
      void this.loadImageUrl(item).catch(error => {
        console.error('خطا در دریافت تصویر:', error);
      });
    }

    return '';
  }

  private normalizeImageUrl(value: string): string {
    const source = value.trim();

    if (!source) {
      return '';
    }

    if (/^data:image\//i.test(source)) {
      const commaIndex = source.indexOf(',');

      if (commaIndex < 0) {
        return '';
      }

      const header = source.substring(0, commaIndex);
      const content = source.substring(commaIndex + 1);

      return `${header},${content.replace(/\s/g, '')}`;
    }

    return source;
  }

  private getImageMimeType(
    base64: string,
    extension: string
  ): string {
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

    const mimeTypes: Record<string, string> = {
      jpg: 'image/jpeg',
      jpeg: 'image/jpeg',
      png: 'image/png',
      gif: 'image/gif',
      webp: 'image/webp',
      bmp: 'image/bmp',
      svg: 'image/svg+xml',
      avif: 'image/avif',
      tif: 'image/tiff',
      tiff: 'image/tiff'
    };

    return mimeTypes[extension] ?? 'image/jpeg';
  }

  private getMimeType(extension: string): string {
    const mimeTypes: Record<string, string> = {
      pdf: 'application/pdf',
      xls: 'application/vnd.ms-excel',
      xlsx: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet',
      csv: 'text/csv;charset=utf-8',
      doc: 'application/msword',
      docx: 'application/vnd.openxmlformats-officedocument.wordprocessingml.document',
      ppt: 'application/vnd.ms-powerpoint',
      pptx: 'application/vnd.openxmlformats-officedocument.presentationml.presentation',
      txt: 'text/plain;charset=utf-8',
      zip: 'application/zip',
      rar: 'application/vnd.rar',
      '7z': 'application/x-7z-compressed',
      log: 'text/plain;charset=utf-8',
      mp3: 'audio/mpeg',
      wav: 'audio/wav',
      ogg: 'audio/ogg',
      mp4: 'video/mp4',
      avi: 'video/x-msvideo',
      mov: 'video/quicktime',
      webm: 'video/webm'
    };

    return mimeTypes[extension] ?? 'application/octet-stream';
  }

  private downloadUrl(url: string, fileName: string): void {
    const link = document.createElement('a');

    link.href = url;
    link.download = fileName || 'download';
    link.rel = 'noopener';

    document.body.appendChild(link);
    link.click();
    link.remove();
  }

  // ---------------------------------------------------------
  // ابزارهای عمومی
  // ---------------------------------------------------------

  private clampIndex(index: number): number {
    const count = this.galleryImages.length;

    if (!count) {
      return 0;
    }

    const safeIndex = Number.isFinite(index) ? index : 0;

    return Math.min(
      Math.max(safeIndex, 0),
      count - 1
    );
  }

  private resetTransform(): void {
    this.zoomLevel = 1;
    this.rotation = 0;
  }

  private restoreBodyScroll(): void {
    if (typeof document !== 'undefined') {
      document.body.style.overflow = this.previousBodyOverflow;
    }
  }
}
