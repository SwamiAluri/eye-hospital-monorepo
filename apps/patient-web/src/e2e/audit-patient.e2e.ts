import { test, expect } from '@playwright/test';

test('Patient sees only their own privacy-relevant audit logs', async ({ page }) => {
  await page.goto('/login');
  await page.fill('input[name="email"]', 'patient@example.com');
  await page.fill('input[name="password"]', 'password');
  await page.click('button[type="submit"]');
  await page.goto('/my-audit-log');
  await expect(page.locator('h1')).toHaveText(/My Audit Log/);
  // Should only see logs for this patient and privacy-relevant events
  await expect(page.locator('td')).toContainText(['login', 'consent', 'billing', 'sos', 'report']);
});

test('Patient cannot see other patients\' logs', async ({ page }) => {
  await page.goto('/login');
  await page.fill('input[name="email"]', 'patient@example.com');
  await page.fill('input[name="password"]', 'password');
  await page.click('button[type="submit"]');
  await page.goto('/my-audit-log');
  // Should not see logs for other patients
  await expect(page.locator('td')).not.toContainText('other-patient-id');
});
