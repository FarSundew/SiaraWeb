import { Page, Locator, expect } from '@playwright/test';

/**
 * Page Object Model para el Tablero Principal / Dashboard de SIARAWEB.
 * Ruta: /Home/Index o /
 */
export class DashboardPage {
  readonly page: Page;
  readonly welcomeHeading: Locator;
  readonly roleBadge: Locator;
  readonly activePeriodBadge: Locator;
  readonly bellButton: Locator;
  readonly unreadNotificationsBadge: Locator;
  readonly notificationsDropdownMenu: Locator;
  readonly tabImportantNotifs: Locator;
  readonly tabNormalNotifs: Locator;
  readonly misTareasCard: Locator;
  readonly panelAnaliticoCard: Locator;
  readonly catalogoAsignaturasCard: Locator;
  readonly plantillaDocenteCard: Locator;
  readonly buzonesMesaCard: Locator;
  readonly kpiCards: Locator;

  constructor(page: Page) {
    this.page = page;
    this.welcomeHeading = page.locator('h2.display-6');
    this.roleBadge = page.locator('span.badge.rounded-pill.bg-warning');
    this.activePeriodBadge = page.locator('span.badge:has-text("Periodo Actual:")');
    this.bellButton = page.locator('button#bellDropdown');
    this.unreadNotificationsBadge = page.locator('#bellDropdown .badge.bg-danger');
    this.notificationsDropdownMenu = page.locator('ul.dropdown-menu[aria-labelledby="bellDropdown"]');
    this.tabImportantNotifs = page.locator('button#pills-important-tab');
    this.tabNormalNotifs = page.locator('button#pills-normal-tab');
    this.misTareasCard = page.locator('a[href*="/DocumentTasks/DocenteTasks"]');
    this.panelAnaliticoCard = page.locator('a[href*="/Reports"]');
    this.catalogoAsignaturasCard = page.locator('a[href*="/Subjects"]');
    this.plantillaDocenteCard = page.locator('a[href*="/Docentes"]');
    this.buzonesMesaCard = page.locator('a[href*="/DocumentTasks"][href*="Index"]');
    this.kpiCards = page.locator('.card:has(h6.text-uppercase)');
  }

  async goto() {
    await this.page.goto('/Home/Index');
    await this.page.waitForLoadState('domcontentloaded');
  }

  async getWelcomeText(): Promise<string> {
    return (await this.welcomeHeading.innerText()).trim();
  }

  async getActivePeriodText(): Promise<string> {
    return (await this.activePeriodBadge.innerText()).trim();
  }

  async openNotifications() {
    await this.bellButton.click();
    await expect(this.notificationsDropdownMenu).toBeVisible();
  }

  async switchNotificationTab(tab: 'importantes' | 'normales') {
    if (tab === 'importantes') {
      await this.tabImportantNotifs.click();
    } else {
      await this.tabNormalNotifs.click();
    }
  }

  async getKpiValue(label: string): Promise<string> {
    const card = this.page.locator(`.card:has(h6:text-is("${label}"))`);
    const valueLocator = card.locator('h2, h3');
    return (await valueLocator.innerText()).trim();
  }
}
