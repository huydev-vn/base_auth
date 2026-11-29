import { TestBed } from '@angular/core/testing';
import { http, HttpResponse } from 'msw';
import { firstValueFrom } from 'rxjs';
import { cungCapChoTest } from '../../../testing/ho-tro-render';
import { mayChuMsw } from '../../../testing/may-chu-msw';
import { aliasSangThuMuc, NgonNguService } from './ngon-ngu.service';

describe('NgonNguService', () => {
  beforeEach(() => TestBed.configureTestingModule({ providers: cungCapChoTest() }));

  it('khi nạp ngôn ngữ chung thì đọc i18n/<lang>.json', async () => {
    mayChuMsw.use(http.get('*/i18n/vi.json', () => HttpResponse.json({ chung: { a: 'b' } })));

    const banDich = await firstValueFrom(TestBed.inject(NgonNguService).getTranslation('vi'));

    expect(banDich).toEqual({ chung: { a: 'b' } });
  });

  it('khi nạp scope module thì đọc i18n/<module-kebab>/<lang>.json', async () => {
    mayChuMsw.use(
      http.get('*/i18n/phan-quyen/en.json', () => HttpResponse.json({ phanQuyen: { x: 'y' } })),
    );

    const banDich = await firstValueFrom(
      TestBed.inject(NgonNguService).getTranslation('phanQuyen/en'),
    );

    expect(banDich).toEqual({ phanQuyen: { x: 'y' } });
  });

  it('khi thiếu khóa ở môi trường phát triển thì ném lỗi nêu khóa', () => {
    expect(() => TestBed.inject(NgonNguService).handle('chung.khongCo.khoa')).toThrowError(
      'Thiếu khóa i18n: chung.khongCo.khoa',
    );
  });

  it('khi đổi alias camelCase thì ra thư mục kebab-case', () => {
    expect(aliasSangThuMuc('toChuc')).toBe('to-chuc');
    expect(aliasSangThuMuc('dinhDanh')).toBe('dinh-danh');
  });
});
