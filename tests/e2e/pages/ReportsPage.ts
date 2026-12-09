import { Page, Locator, expect } from '@playwright/test';

/**
 * Page Object Model para el Panel de Auditoría y Reportes Analíticos.
 * Ruta: /Reports/Index
 */
export class ReportsPage {
  readonly page: Page;
  readonly pageHeading: Locator;
  readonly kpiTab: Locator;
  readonly semaforoTab: Locator;
  readonly sabanaTab: Locator;
  readonly periodSelect: Locator;
  readonly departmentSelect: Locator;
  readonly searchInput: Locator;
  readonly filterButton: Locator;
  readonly clearFilterButton: Locator;
  readonly downloadPdfButton: Locator;
  readonly downloadExcelButton: Locator;
  readonly chartEntregas: Locator;
  readonly chartRendimiento: Locator;
  readonly semaforoTable: Locator;
  readonly sabanaTable: Locator;

  constructor(page: Page) {
    this.page = page;
    this.pageHeading = page.locator('h3:has-text("PANEL DE AUDITORÍA Y REPORTES")');
    this.kpiTab = page.locator('button#kpi-tab');
    this.semaforoTab = page.locator('button#semaforo-tab');
    this.sabanaTab = page.locator('button#sabana-tab');
    this.periodSelect = page.locator('select[name="periodoId"]');
    this.departmentSelect = page.locator('select[name="departamentoId"]');
    this.searchInput = page.locator('input[name="search"]');
    this.filterButton = page.locator('button[type="submit"]:has-text("Filtrar")');
    this.clearFilterButton = page.locator('a[title="Limpiar filtros"]');
    this.downloadPdfButton = page.locator('button:has-text("Descargar PDF")');
    this.downloadExcelButton = page.locator('button:has-text("Descargar Excel")');
    this.chartEntregas = page.locator('canvas#entregasChart');
    this.chartRendimiento = page.locator('canvas#rendimientoChart');
    this.semaforoTable = page.locator('#semaforo table');
    this.sabanaTable = page.locator('#sabana table');
  }

  async goto(tab?: 'kpi' | 'semaforo' | 'sabana') {
    const url = tab ? `/Reports/Index?tab=${tab}` : '/Reports/Index';
    await this.page.goto(url);
    await this.page.waitForLoadState('domcontentloaded');
  }

  async switchTab(tab: 'kpi' | 'semaforo' | 'sabana') {
    if (tab === 'kpi') {
      await this.kpiTab.click();
    } else if (tab === 'semaforo') {
      await this.semaforoTab.click();
    } else if (tab === 'sabana') {
      await this.sabanaTab.click();
    }
  }

  async filter(searchQuery: string, deptId?: string) {
    if (deptId && (await this.departmentSelect.isVisible())) {
      await this.departmentSelect.selectOption(deptId);
    }
    await this.searchInput.fill(searchQuery);
    await this.filterButton.click();
    await this.page.waitForLoadState('domcontentloaded');
  }

  async areChartsRendered(): Promise<boolean> {
    const entregasVisible = await this.chartEntregas.isVisible();
    const rendimientoVisible = await this.chartRendimiento.isVisible();
    return entregasVisible && rendimientoVisible;
  }

  async getKpiMetric(label: string): Promise<string> {
    const card = this.page.locator(`.card:has(.text-muted:text-is("${label}"))`);
    return (await card.locator('.fs-2').innerText()).trim();
  }

  async getSemaforoRowCount(): Promise<number> {
    const rows = this.semaforoTable.locator('tbody tr');
    return await rows.count();
  }

  async getSabanaRowCount(): Promise<number> {
    const rows = this.sabanaTable.locator('tbody tr');
    return await rows.count();
  }
}
