import { test, expect } from '@playwright/test';

// E2E: Patient grants, revokes, and views consent

test('Patient can grant, revoke, and view consent', async ({ page }) => {
  await page.goto('http://localhost:3000/login');
  await page.fill('input[name="email"]', 'patient@example.com');
  await page.fill('input[name="password"]', 'password');
  await page.click('button[type="submit"]');
  await page.waitForURL('**/dashboard');

  // Go to consent management
  await page.click('a[href="/consent-management"]');
  await expect(page.locator('h1')).toHaveText(/Consent Management/);

  // Grant consent
  await page.click('button:has-text("Grant Consent")');
  await page.click('button:has-text("Confirm")');
  await expect(page.locator('text=granted')).toBeVisible();

  // Revoke consent
  await page.click('button:has-text("Revoke Consent")');
  await page.click('button:has-text("Confirm")');
  await expect(page.locator('text=revoked')).toBeVisible();

  // View history
  await page.click('a[href="/consent-history"]');
  await expect(page.locator('h1')).toHaveText(/Consent History/);
});
