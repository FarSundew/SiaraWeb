import { Page, Locator, expect } from '@playwright/test';

/**
 * Page Object Model para la Captura de Seguimiento Académico y Rendimiento.
 * Ruta: /AcademicTrackings/Capture/{subjectId}?taskId={taskId}
 */
export class AcademicTrackingPage {
  readonly page: Page;
  readonly pageHeading: Locator;
  readonly subjectInfo: Locator;
  readonly unitNumberInput: Locator;
  readonly totalStudentsInput: Locator;
  readonly approvedStudentsInput: Locator;
  readonly failedStudentsInput: Locator;
  readonly droppedStudentsInput: Locator;
  readonly correctiveActionSection: Locator;
  readonly failurePercentageLabel: Locator;
  readonly observationsInput: Locator;
  readonly submitButton: Locator;
  readonly backButton: Locator;
  readonly successAlert: Locator;
  readonly errorAlert: Locator;
  readonly statsTable: Locator;
  readonly statsRows: Locator;

  constructor(page: Page) {
    this.page = page;
    this.pageHeading = page.locator('h3:has-text("SEGUIMIENTO ACADÉMICO")');
    this.subjectInfo = page.locator('p.text-muted strong.text-dark');
    this.unitNumberInput = page.locator('input[name="UnitNumber"]');
    this.totalStudentsInput = page.locator('input#txtTotal');
    this.approvedStudentsInput = page.locator('input#txtApproved');
    this.failedStudentsInput = page.locator('input#txtFailed');
    this.droppedStudentsInput = page.locator('input#txtDropped');
    this.correctiveActionSection = page.locator('#seccionAccionCorrectiva');
    this.failurePercentageLabel = page.locator('#lblPorcentajeReprobacion');
    this.observationsInput = page.locator('#txtObservations');
    this.submitButton = page.locator('form#trackingForm button[type="submit"]');
    this.backButton = page.locator('a:has-text("Regresar a Mis Tareas")');
    this.successAlert = page.locator('.alert-success');
    this.errorAlert = page.locator('.alert-danger');
    this.statsTable = page.locator('table.table');
    this.statsRows = page.locator('table.table tbody tr');
  }

  async goto(subjectId: number | string, taskId: number | string) {
    await this.page.goto(`/AcademicTrackings/Capture/${subjectId}?taskId=${taskId}`);
    await this.page.waitForLoadState('domcontentloaded');
  }

  /**
   * Llena los campos numéricos de la unidad
   */
  async fillMetrics(data: {
    total: number;
    approved: number;
    failed: number;
    dropped: number;
    observations?: string;
  }) {
    await this.totalStudentsInput.fill(data.total.toString());
    await this.approvedStudentsInput.fill(data.approved.toString());
    await this.failedStudentsInput.fill(data.failed.toString());
    await this.droppedStudentsInput.fill(data.dropped.toString());

    // Si la acción correctiva es visible y se proporcionaron observaciones, llenarlas
    if (data.observations) {
      await this.observationsInput.fill(data.observations);
    }
  }

  /**
   * Verifica si la sección de acción correctiva está visible
   */
  async isCorrectiveActionVisible(): Promise<boolean> {
    return await this.correctiveActionSection.isVisible();
  }

  /**
   * Obtiene el texto del porcentaje de reprobación calculado dinámicamente en el DOM
   */
  async getCalculatedFailureText(): Promise<string> {
    return (await this.failurePercentageLabel.innerText()).trim();
  }

  /**
   * Envía el formulario de seguimiento
   */
  async submit() {
    await this.submitButton.click();
    await this.page.waitForLoadState('domcontentloaded');
  }

  /**
   * Regresa a la bandeja del docente
   */
  async goBack() {
    await this.backButton.click();
    await this.page.waitForLoadState('domcontentloaded');
  }

  /**
   * Cuenta cuántos registros de temas están en la tabla
   */
  async getRecordedThemesCount(): Promise<number> {
    const emptyRow = this.statsTable.locator('td:has-text("Aún no hay temas registrados")');
    if (await emptyRow.isVisible()) {
      return 0;
    }
    return await this.statsRows.count();
  }
}
