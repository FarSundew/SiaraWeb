import { test as base, Page } from '@playwright/test';
import { LoginPage } from '../pages/LoginPage';
import { DashboardPage } from '../pages/DashboardPage';
import { DocenteTasksPage } from '../pages/DocenteTasksPage';
import { AcademicTrackingPage } from '../pages/AcademicTrackingPage';
import { ReportsPage } from '../pages/ReportsPage';
import {
  HTML_LOGIN,
  HTML_DASHBOARD,
  HTML_DOCENTE_TASKS,
  HTML_TRACKING_CAPTURE,
  HTML_REPORTS,
} from './html-templates';

// Configuración de tipos para fixtures personalizados
type SiaraFixtures = {
  loginPage: LoginPage;
  dashboardPage: DashboardPage;
  docenteTasksPage: DocenteTasksPage;
  academicTrackingPage: AcademicTrackingPage;
  reportsPage: ReportsPage;
  setupMockRoutes: () => Promise<void>;
};

export const test = base.extend<SiaraFixtures>({
  loginPage: async ({ page }, use) => {
    await use(new LoginPage(page));
  },
  dashboardPage: async ({ page }, use) => {
    await use(new DashboardPage(page));
  },
  docenteTasksPage: async ({ page }, use) => {
    await use(new DocenteTasksPage(page));
  },
  academicTrackingPage: async ({ page }, use) => {
    await use(new AcademicTrackingPage(page));
  },
  reportsPage: async ({ page }, use) => {
    await use(new ReportsPage(page));
  },
  setupMockRoutes: async ({ page }, use) => {
    const setup = async () => {
      // Interceptar rutas principales para permitir pruebas en entornos aislados o CI sin backend
      await page.route('**/Identity/Account/Login**', async (route) => {
        await route.fulfill({
          status: 200,
          contentType: 'text/html; charset=utf-8',
          body: HTML_LOGIN,
        });
      });

      await page.route('**/Home/Index**', async (route) => {
        await route.fulfill({
          status: 200,
          contentType: 'text/html; charset=utf-8',
          body: HTML_DASHBOARD,
        });
      });

      await page.route('**/DocumentTasks/DocenteTasks**', async (route) => {
        await route.fulfill({
          status: 200,
          contentType: 'text/html; charset=utf-8',
          body: HTML_DOCENTE_TASKS,
        });
      });

      await page.route('**/AcademicTrackings/Capture/**', async (route) => {
        await route.fulfill({
          status: 200,
          contentType: 'text/html; charset=utf-8',
          body: HTML_TRACKING_CAPTURE,
        });
      });

      await page.route('**/Reports/Index**', async (route) => {
        await route.fulfill({
          status: 200,
          contentType: 'text/html; charset=utf-8',
          body: HTML_REPORTS,
        });
      });
    };
    await use(setup);
  },
});

export { expect } from '@playwright/test';
