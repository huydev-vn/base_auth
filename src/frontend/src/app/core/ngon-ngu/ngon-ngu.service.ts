import { HttpClient } from '@angular/common/http';
import { inject, Injectable, isDevMode } from '@angular/core';
import { Translation, TranslocoLoader, TranslocoMissingHandler } from '@jsverse/transloco';
import { Observable } from 'rxjs';

/** Đổi alias camelCase của scope (`phanQuyen`) thành thư mục kebab-case (`phan-quyen`). */
export function aliasSangThuMuc(alias: string): string {
  return alias.replace(/[A-Z]/g, (chu) => `-${chu.toLowerCase()}`);
}

/**
 * Nạp tệp dịch `i18n/<lang>.json` và `i18n/<module-kebab>/<lang>.json` (DT-I18N-01),
 * đồng thời xử lý khóa thiếu (KTF-I18N-01): phát triển/test ném lỗi, production trả khóa
 * và ghi `console.error`.
 */
@Injectable({ providedIn: 'root' })
export class NgonNguService implements TranslocoLoader, TranslocoMissingHandler {
  private readonly http = inject(HttpClient);

  getTranslation(lang: string): Observable<Translation> {
    const [dau, cuoi] = lang.includes('/') ? lang.split('/') : [undefined, lang];
    const duongDan =
      dau === undefined ? `i18n/${cuoi}.json` : `i18n/${aliasSangThuMuc(dau)}/${cuoi}.json`;
    return this.http.get<Translation>(duongDan);
  }

  handle(khoa: string): string {
    if (isDevMode()) {
      throw new Error(`Thiếu khóa i18n: ${khoa}`);
    }
    console.error(`Thiếu khóa i18n: ${khoa}`);
    return khoa;
  }
}
