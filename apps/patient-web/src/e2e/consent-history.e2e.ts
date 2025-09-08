import { test, expect } from '@playwright/test';

test('Patient can view full consent history with policy, actor, provenance, and timestamps', async ({ page }) => {
  await page.goto('http://localhost:3000/login');
  await page.fill('input[name="email"]', 'patient@example.com');
  await page.fill('input[name="password"]', 'password');
  await page.click('button[type="submit"]');
  await page.waitForURL('**/dashboard');

  await page.click('a[href="/consent-history"]');
  await expect(page.locator('h1')).toHaveText(/Consent History/);
  await expect(page.locator('text=Policy')).toBeVisible();
  await expect(page.locator('text=Actor')).toBeVisible();
  await expect(page.locator('text=Provenance')).toBeVisible();
  await expect(page.locator('text=Timestamp')).toBeVisible();
});
