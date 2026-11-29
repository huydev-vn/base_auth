import { render, screen } from '@testing-library/angular';
import { cungCapChoTest, dangKyBanDichChung } from '../testing/ho-tro-render';
import { AppComponent } from './app.component';

describe('AppComponent', () => {
  it('khi khởi tạo thì hiển thị tên hệ thống trong khung ứng dụng', async () => {
    dangKyBanDichChung();
    await render(AppComponent, { providers: cungCapChoTest() });

    expect(await screen.findByRole('heading', { name: 'Hệ thống quản trị' })).toBeTruthy();
  });
});
