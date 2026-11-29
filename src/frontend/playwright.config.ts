import { defineConfig, devices } from '@playwright/test';

// e2e chạy trên origin BFF của môi trường đầy đủ (AppHost ở dev, compose ở CI), không chạy với dev server Angular
// (KTF-TEST-04). Địa chỉ đặt qua biến môi trường E2E_BASE_URL; chưa có kịch bản ở GD2-FE-01.
export default defineConfig({
  testDir: './e2e',
  fullyParallel: true,
  forbidOnly: true,
  retries: 0,
  timeout: 30000,
  expect: { timeout: 5000 },
  reporter: [['list'], ['html', { open: 'never' }]],
  use: {
    baseURL: process.env['E2E_BASE_URL'],
    trace: 'retain-on-failure',
    video: 'retain-on-failure',
  },
  projects: [{ name: 'chromium', use: { ...devices['Desktop Chrome'] } }],
});
