import { test, expect } from '@playwright/test';

test('Unauthorized user cannot access consent management', async ({ page }) => {
  await page.goto('http://localhost:3000/consent-management');
  await expect(page.locator('text=Login')).toBeVisible();
});

test('Patient cannot grant consent for another patient', async ({ page }) => {
  // Simulate login as patient1
  await page.goto('http://localhost:3000/login');
  await page.fill('input[name="email"]', 'patient1@example.com');
  await page.fill('input[name="password"]', 'password');
  await page.click('button[type="submit"]');
  await page.waitForURL('**/dashboard');

  // Try to access another patient's consent page (should be forbidden or redirected)
  await page.goto('http://localhost:3000/patient/other-patient-id/consent-management');
  await expect(page.locator('text=Forbidden')).toBeVisible();
});
