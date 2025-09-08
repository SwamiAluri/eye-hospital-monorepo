import { test, expect } from '@playwright/test';

// E2E: Admin/Auditor audit log scenarios

test('Login event is logged and queryable', async ({ page }) => {
  await page.goto('/login');
  await page.fill('input[name="email"]', 'auditor@example.com');
  await page.fill('input[name="password"]', 'password');
  await page.click('button[type="submit"]');
  await page.goto('/audit-logs');
  await page.fill('input[placeholder="action"]', 'login');
  await page.click('button:has-text("Apply Filters")');
  await expect(page.locator('td')).toContainText('login');
});

test('Billing event is logged and queryable', async ({ page }) => {
  await page.goto('/login');
  await page.fill('input[name="email"]', 'auditor@example.com');
  await page.fill('input[name="password"]', 'password');
  await page.click('button[type="submit"]');
  await page.goto('/audit-logs');
  await page.fill('input[placeholder="entity_type"]', 'billing');
  await page.click('button:has-text("Apply Filters")');
  await expect(page.locator('td')).toContainText('billing');
});

test('Export triggers job and is audited', async ({ page }) => {
  await page.goto('/login');
  await page.fill('input[name="email"]', 'auditor@example.com');
  await page.fill('input[name="password"]', 'password');
  await page.click('button[type="submit"]');
  await page.goto('/audit-logs');
  await page.click('button:has-text("Export CSV")');
  await expect(page.locator('text=job_id')).toBeVisible();
});

test('RBAC: staff cannot export', async ({ page }) => {
  await page.goto('/login');
  await page.fill('input[name="email"]', 'staff@example.com');
  await page.fill('input[name="password"]', 'password');
  await page.click('button[type="submit"]');
  await page.goto('/audit-logs');
  await expect(page.locator('button:has-text("Export CSV")')).toBeDisabled();
});

test('Immutability: audit logs are append-only', async ({ page }) => {
  // This is best tested in backend integration, but UI can check no delete/update buttons
  await page.goto('/login');
  await page.fill('input[name="email"]', 'auditor@example.com');
  await page.fill('input[name="password"]', 'password');
  await page.click('button[type="submit"]');
  await page.goto('/audit-logs');
  await expect(page.locator('button:has-text("Delete")')).toHaveCount(0);
  await expect(page.locator('button:has-text("Update")')).toHaveCount(0);
});
