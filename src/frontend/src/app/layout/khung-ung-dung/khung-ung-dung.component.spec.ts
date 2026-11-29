import { render, screen } from '@testing-library/angular';
import { cungCapChoTest, dangKyBanDichChung } from '../../../testing/ho-tro-render';
import { KhungUngDungComponent } from './khung-ung-dung.component';

describe('KhungUngDungComponent', () => {
  it('khi hiển thị thì có đầu trang với tên hệ thống và vùng nội dung chính', async () => {
    dangKyBanDichChung();
    await render(KhungUngDungComponent, { providers: cungCapChoTest() });

    expect(await screen.findByRole('heading', { name: 'Hệ thống quản trị' })).toBeTruthy();
    expect(screen.getByRole('main')).toBeTruthy();
  });
});
