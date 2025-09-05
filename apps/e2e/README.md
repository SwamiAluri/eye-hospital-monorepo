# Playwright E2E Test Skeleton

# Install Playwright (if not already)
# pnpm create playwright@latest .

# Example test (test.spec.ts):
import { test, expect } from '@playwright/test';

test('homepage loads', async ({ page }) => {
  await page.goto('http://localhost:3000');
  await expect(page).toHaveTitle(/Hospital/);
});

# To run:
# pnpm exec playwright test
