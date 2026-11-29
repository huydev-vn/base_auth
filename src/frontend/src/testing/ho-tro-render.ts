import { provideHttpClient } from '@angular/common/http';
import { EnvironmentProviders, Provider } from '@angular/core';
import { provideRouter } from '@angular/router';
import { provideTransloco, TRANSLOCO_MISSING_HANDLER } from '@jsverse/transloco';
import { http, HttpResponse } from 'msw';
import en from '../../public/i18n/en.json';
import vi from '../../public/i18n/vi.json';
import { NgonNguService } from '../app/core/ngon-ngu/ngon-ngu.service';
import { mayChuMsw } from './may-chu-msw';

/** Provider tối thiểu giống `app.config.ts` cho test component dùng router và Transloco. */
export function cungCapChoTest(): (Provider | EnvironmentProviders)[] {
  return [
    provideHttpClient(),
    provideRouter([]),
    provideTransloco({
      config: {
        availableLangs: ['vi', 'en'],
        defaultLang: 'vi',
        fallbackLang: 'vi',
        reRenderOnLangChange: true,
        prodMode: false,
      },
      loader: NgonNguService,
    }),
    { provide: TRANSLOCO_MISSING_HANDLER, useExisting: NgonNguService },
  ];
}

/** Đăng ký handler MSW trả tệp dịch dùng chung thật của ứng dụng. */
export function dangKyBanDichChung(): void {
  mayChuMsw.use(
    http.get('*/i18n/vi.json', () => HttpResponse.json(vi)),
    http.get('*/i18n/en.json', () => HttpResponse.json(en)),
  );
}
