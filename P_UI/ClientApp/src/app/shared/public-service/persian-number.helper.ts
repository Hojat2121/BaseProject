//export function toPersianDigits(value: any): string {
//  if (value === null || value === undefined) return '';
//  return value.toString().replace(/\d/g, (d: string) => '۰۱۲۳۴۵۶۷۸۹'[+d]);
//}

export function toPersianDigits(value: any): string {
  if (value === null || value === undefined) return '';
  return value
    .toString()
    .replace(/\d/g, (d: string) => '۰۱۲۳۴۵۶۷۸۹'[+d]);
}
