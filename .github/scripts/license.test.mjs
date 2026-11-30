import assert from 'node:assert/strict';
import { test } from 'node:test';
import { giayPhepTuNuspec, gomGoi, kiemGoiNuget, tangCuaProject } from './license-nuget.mjs';
import { goiTrongBundle, kiemBundle, kiemKhoaNpm } from './license-npm.mjs';
import { TAP_D, danhGiaGoi, thoaTap } from './license-policy.mjs';

test('SPDX: OR cần một vế thuộc tập, AND cần mọi vế', () => {
  assert.equal(thoaTap('MIT', TAP_D), true);
  assert.equal(thoaTap('(MIT OR GPL-3.0-only)', TAP_D), true);
  assert.equal(thoaTap('(Apache-2.0 AND BSD-3-Clause)', TAP_D), true);
  assert.equal(thoaTap('(MIT AND GPL-3.0-only)', TAP_D), false);
  assert.equal(thoaTap('GPL-3.0-only', TAP_D), false);
  assert.equal(thoaTap('(MIT', TAP_D), false);
});

test('đánh giá gói theo tầng', () => {
  assert.equal(danhGiaGoi({ ten: 'a', phienBan: '1', giayPhep: 'MIT', tang: 'truc_tiep' }), null);
  assert.match(danhGiaGoi({ ten: 'a', phienBan: '1', giayPhep: 'ISC', tang: 'truc_tiep' }), /ngoài tập D/);
  assert.equal(danhGiaGoi({ ten: 'a', phienBan: '1', giayPhep: 'ISC', tang: 'san_pham' }), null);
  assert.match(danhGiaGoi({ ten: 'a', phienBan: '1', giayPhep: 'MPL-2.0', tang: 'san_pham' }), /không thuộc tập/);
  assert.equal(danhGiaGoi({ ten: 'a', phienBan: '1', giayPhep: 'MPL-2.0', tang: 'build_test' }), null);
  assert.match(danhGiaGoi({ ten: 'a', phienBan: '1', giayPhep: undefined, tang: 'san_pham' }), /TV-QT-10/);
  assert.match(danhGiaGoi({ ten: 'a', phienBan: '1', giayPhep: 'GPL-3.0-only', tang: 'build_test' }), /không thuộc tập/);
});

test('ngoại lệ có tên cho phụ thuộc trực tiếp', () => {
  const banGhi = { giayPhep: 'PostgreSQL', ghiChu: 'NGOẠI LỆ CÓ TÊN: x' };
  assert.equal(danhGiaGoi({ ten: 'Npgsql', phienBan: '1', giayPhep: 'PostgreSQL', tang: 'truc_tiep', banGhi }), null);
  assert.match(danhGiaGoi({ ten: 'Npgsql', phienBan: '1', giayPhep: 'PostgreSQL', tang: 'truc_tiep', banGhi: { giayPhep: 'PostgreSQL', ghiChu: '' } }), /ngoại lệ có tên/);
});

test('phân loại thủ công thay giấy phép thiếu', () => {
  const phanLoaiThuCong = { giayPhep: 'MIT' };
  assert.equal(danhGiaGoi({ ten: 'a', phienBan: '1', giayPhep: undefined, tang: 'truc_tiep', phanLoaiThuCong }), null);
});

const khoa = (goi) => ({ packages: { '': {}, ...goi } });

test('license-npm: bắt giấy phép ngoài tập, nhận gói trực tiếp theo đường dẫn gốc', () => {
  const k = khoa({
    'node_modules/truc': { version: '1.0.0', license: 'MIT' },
    'node_modules/truc/node_modules/gian': { version: '1.0.0', license: 'ISC' },
    'node_modules/xau': { version: '2.0.0', license: 'GPL-3.0-only', dev: true },
  });
  const loi = kiemKhoaNpm({ dependencies: { truc: '1.0.0' } }, k, []);
  assert.equal(loi.length, 1);
  assert.match(loi[0], /xau@2.0.0/);
});

test('license-npm: bắt gói không có giấy phép và gói ở package.json thiếu trong khóa', () => {
  const loi = kiemKhoaNpm({ dependencies: { thieu: '1.0.0' } }, khoa({ 'node_modules/khong-gp': { version: '1.0.0' } }), []);
  assert.ok(loi.some((l) => /TV-QT-10/.test(l)));
  assert.ok(loi.some((l) => /thieu: có trong package.json/.test(l)));
});

test('license-npm: bundle chứa mã gói ngoài tập G bị bắt', () => {
  const k = khoa({
    'node_modules/ok': { version: '1.0.0', license: 'MIT' },
    'node_modules/mpl': { version: '1.0.0', license: 'MPL-2.0' },
  });
  const txt = 'Package: ok\nLicense: "MIT"\n\nPackage: mpl\nLicense: "MPL-2.0"\n';
  assert.deepEqual(goiTrongBundle(txt), ['ok', 'mpl']);
  const loi = kiemBundle(goiTrongBundle(txt), k);
  assert.equal(loi.length, 1);
  assert.match(loi[0], /mpl@1.0.0/);
  assert.ok(kiemBundle([], k).length > 0);
});

test('license-nuget: đọc biểu thức giấy phép từ nuspec', () => {
  assert.equal(giayPhepTuNuspec('<license type="expression">MIT</license>'), 'MIT');
  assert.equal(giayPhepTuNuspec('<license type="file">LICENSE</license>'), undefined);
});

test('license-nuget: tầng project và gộp gói theo độ nghiêm ngặt', () => {
  assert.equal(tangCuaProject('src/backend/tests/X/obj/project.assets.json'), 'build_test');
  assert.equal(tangCuaProject('src/backend/Hosts/BaseAuth.AppHost/obj/project.assets.json'), 'build_test');
  assert.equal(tangCuaProject('src/backend/Hosts/BaseAuth.Api/obj/project.assets.json'), 'san_pham');
  const lib = { 'P/1.0.0': { type: 'package', path: 'p/1.0.0' } };
  const goi = gomGoi([
    { assets: { libraries: lib, projectFileDependencyGroups: { x: [] }, packageFolders: {} }, tangProject: 'build_test' },
    { assets: { libraries: lib, projectFileDependencyGroups: { x: [] }, packageFolders: {} }, tangProject: 'san_pham' },
  ]);
  assert.equal(goi.length, 1);
  assert.equal(goi[0].tang, 'san_pham');
});

test('license-nuget: bắt giấy phép copyleft bắc cầu trong sản phẩm', () => {
  const dsGoi = [{ ten: 'Xau', phienBan: '1.0.0', tang: 'san_pham' }];
  const loi = kiemGoiNuget(dsGoi, () => '<license type="expression">GPL-3.0-only</license>', []);
  assert.equal(loi.length, 1);
  assert.deepEqual(kiemGoiNuget(dsGoi, () => '<license type="expression">MIT</license>', []), []);
});
