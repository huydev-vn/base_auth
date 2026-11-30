import assert from 'node:assert/strict';
import { readFileSync, readdirSync } from 'node:fs';
import { test } from 'node:test';
import { CAI_DAT_MONG_DOI, CHECK_BAT_BUOC, soCaiDatRepo, soCheckBatBuoc, soRuleset } from './repo-settings.mjs';

const doc = (ten) => JSON.parse(readFileSync(new URL(`../rulesets/${ten}.json`, import.meta.url), 'utf8'));

test('nhanh-main.json: check bắt buộc khớp cột BB của GCI-CI-02', () => {
  assert.deepEqual(soCheckBatBuoc(doc('nhanh-main')), []);
});

test('mỗi check bắt buộc là một job có thật trong workflow', () => {
  const thuMuc = new URL('../workflows/', import.meta.url);
  const dsJob = readdirSync(thuMuc)
    .filter((t) => /^ci-.*\.yml$/.test(t))
    .flatMap((t) => [...readFileSync(new URL(t, thuMuc), 'utf8').matchAll(/^ {2}([a-z0-9-]+):\s*$/gm)].map((m) => m[1]));
  for (const c of CHECK_BAT_BUOC) assert.ok(dsJob.includes(c), `không có job ${c} trong ci-*.yml`);
});

test('bắt ruleset thiếu hoặc thừa check bắt buộc', () => {
  const main = doc('nhanh-main');
  const thieu = structuredClone(main);
  thieu.rules.find((q) => q.type === 'required_status_checks').parameters.required_status_checks.pop();
  assert.ok(soCheckBatBuoc(thieu).some((l) => /thiếu check/.test(l)));
  const thua = structuredClone(main);
  thua.rules.find((q) => q.type === 'required_status_checks').parameters.required_status_checks.push({ context: 'la' });
  assert.ok(soCheckBatBuoc(thua).some((l) => /không thuộc cột BB/.test(l)));
});

test('nhanh-main: bypass rỗng, squash duy nhất, cần code owner', () => {
  const main = doc('nhanh-main');
  assert.deepEqual(main.bypass_actors, []);
  const pr = main.rules.find((q) => q.type === 'pull_request').parameters;
  assert.deepEqual(pr.allowed_merge_methods, ['squash']);
  assert.equal(pr.require_code_owner_review, true);
  assert.equal(pr.required_approving_review_count, 1);
});

test('so ruleset thật với tệp: bỏ trường GitHub tự sinh, bắt khác biệt', () => {
  const tep = doc('nhanh-main');
  assert.deepEqual(soRuleset(tep, { ...structuredClone(tep), id: 7, source: 'x', created_at: 't' }), []);
  const khac = structuredClone(tep);
  khac.bypass_actors = [{ actor_id: 1, actor_type: 'RepositoryRole', bypass_mode: 'always' }];
  assert.ok(soRuleset(tep, khac).length > 0);
});

test('so cài đặt repo: bắt merge commit, quyền workflow, báo cáo lỗ hổng riêng tư', () => {
  const tot = { ...CAI_DAT_MONG_DOI };
  const quyen = { default_workflow_permissions: 'read', can_approve_pull_request_reviews: false };
  assert.deepEqual(soCaiDatRepo(tot, quyen, { enabled: true }), []);
  assert.ok(soCaiDatRepo({ ...tot, allow_merge_commit: true }, quyen, { enabled: true }).length === 1);
  assert.ok(soCaiDatRepo(tot, { ...quyen, default_workflow_permissions: 'write' }, { enabled: true }).length === 1);
  assert.ok(soCaiDatRepo(tot, quyen, { enabled: false }).some((l) => /Private vulnerability reporting/.test(l)));
});
