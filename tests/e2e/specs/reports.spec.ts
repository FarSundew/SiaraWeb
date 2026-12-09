import { test, expect } from '../fixtures/test-fixtures';

test.describe('Panel Analítico y Concentrado de Reportes (Reports Journey)', () => {
  test.beforeEach(async ({ setupMockRoutes }) => {
    if (process.env.MOCK_MODE !== 'false') {
      await setupMockRoutes();
    }
  });

  test('01. Debe cargar la vista principal de Reportes y el tab inicial de KPIs', async ({
    reportsPage,
  }) => {
    await reportsPage.goto('kpi');

    await expect(reportsPage.pageHeading).toBeVisible();
    await expect(reportsPage.pageHeading).toContainText('PANEL DE AUDITORÍA Y REPORTES');
    await expect(reportsPage.kpiTab).toHaveClass(/active/);
  });

  test('02. Debe mostrar las métricas institucionales clave en el Resumen Global', async ({
    reportsPage,
  }) => {
    await reportsPage.goto('kpi');

    // Validar tarjetas de KPIs
    const metricAsignaturas = await reportsPage.getKpiMetric('TOTAL ASIGNATURAS');
    expect(Number(metricAsignaturas)).toBeGreaterThan(0);

    const metricAcreditacion = await reportsPage.getKpiMetric('PROMEDIO ACREDITACIÓN');
    expect(metricAcreditacion).toContain('%');

    const metricReprobacion = await reportsPage.getKpiMetric('PROMEDIO REPROBACIÓN');
    expect(metricReprobacion).toContain('%');
  });

  test('03. Debe renderizar los gráficos interactivos de Chart.js', async ({
    reportsPage,
  }) => {
    await reportsPage.goto('kpi');

    // Comprobar que los lienzos Canvas están visibles
    await expect(reportsPage.chartEntregas).toBeVisible();
    await expect(reportsPage.chartRendimiento).toBeVisible();
    const rendered = await reportsPage.areChartsRendered();
    expect(rendered).toBe(true);
  });

  test('04. Debe cambiar a la pestaña de Semáforo Docente y visualizar el estado de entregas', async ({
    reportsPage,
    page,
  }) => {
    await reportsPage.goto();

    // Cambiar al tab del Semáforo
    await reportsPage.switchTab('semaforo');
    await expect(reportsPage.semaforoTab).toHaveClass(/active/);

    // Validar tabla del semáforo
    await expect(reportsPage.semaforoTable).toBeVisible();
    const rowsCount = await reportsPage.getSemaforoRowCount();
    expect(rowsCount).toBeGreaterThan(0);

    // Debe contener badges de estado ("A TIEMPO" o "PENDIENTE")
    const badgeEstado = page.locator('#semaforo span.badge:has-text("TIEMPO"), #semaforo span.badge:has-text("PENDIENTE")');
    await expect(badgeEstado.first()).toBeVisible();
  });

  test('05. Debe cambiar a la pestaña de Sábana de Rendimiento y mostrar el consolidado académico', async ({
    reportsPage,
    page,
  }) => {
    await reportsPage.goto();

    // Cambiar al tab de Sábana
    await reportsPage.switchTab('sabana');
    await expect(reportsPage.sabanaTab).toHaveClass(/active/);

    // Validar tabla de la Sábana
    await expect(reportsPage.sabanaTable).toBeVisible();
    const rowsCount = await reportsPage.getSabanaRowCount();
    expect(rowsCount).toBeGreaterThan(0);

    // Debe existir enlace a detalles de la asignatura
    const btnDetalles = page.locator('#sabana a:has-text("Detalles")');
    await expect(btnDetalles.first()).toBeVisible();
  });

  test('06. Debe permitir interactuar con la barra de filtros y botones de descarga', async ({
    reportsPage,
  }) => {
    await reportsPage.goto('kpi');

    // Validar dropdowns de exportación PDF y Excel
    await expect(reportsPage.downloadPdfButton).toBeVisible();
    await expect(reportsPage.downloadExcelButton).toBeVisible();

    // Validar campos de filtro
    await expect(reportsPage.periodSelect).toBeVisible();
    await expect(reportsPage.searchInput).toBeVisible();
    await expect(reportsPage.filterButton).toBeVisible();
  });
});
