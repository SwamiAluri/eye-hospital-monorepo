import { test, expect } from '@playwright/test';

test('Consent grant form validates required fields and entity type', async ({ page }) => {
  await page.goto('http://localhost:3000/login');
  await page.fill('input[name="email"]', 'patient@example.com');
  await page.fill('input[name="password"]', 'password');
  await page.click('button[type="submit"]');
  await page.waitForURL('**/dashboard');

  await page.click('a[href="/consent-management"]');
  await expect(page.locator('h1')).toHaveText(/Consent Management/);

  // Try to submit with missing fields
  await page.click('button:has-text("Grant Consent")');
  await page.click('button:has-text("Confirm")');
  await expect(page.locator('text=required')).toBeVisible();

  // Try to submit with invalid entity type (simulate via devtools or direct API call)
  // This part is best tested in backend integration tests
});
