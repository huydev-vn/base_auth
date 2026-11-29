import { TestBed } from '@angular/core/testing';
import { DateAdapter, MAT_DATE_LOCALE } from '@angular/material/core';
import { vi } from 'date-fns/locale';
import { appConfig } from './app/app.config';

describe('appConfig', () => {
  it('khi nạp cấu hình ứng dụng thì MAT_DATE_LOCALE là locale vi của date-fns', () => {
    TestBed.configureTestingModule({ providers: appConfig.providers });

    expect(TestBed.inject(MAT_DATE_LOCALE)).toBe(vi);
  });

  it('khi bộ điều hợp ngày định dạng thứ trong tuần thì dùng tiếng Việt', () => {
    TestBed.configureTestingModule({ providers: appConfig.providers });
    const boDieuHop = TestBed.inject<DateAdapter<Date>>(DateAdapter);

    const thuBay = boDieuHop.format(new Date(2026, 10, 28), 'EEEE');

    expect(thuBay).toBe('Thứ Bảy');
  });
});
