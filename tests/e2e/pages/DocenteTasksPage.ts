import { Page, Locator, expect } from '@playwright/test';

/**
 * Page Object Model para la Bandeja de Requerimientos y Tareas del Docente.
 * Ruta: /DocumentTasks/DocenteTasks
 */
export class DocenteTasksPage {
  readonly page: Page;
  readonly pageTitle: Locator;
  readonly taskCards: Locator;
  readonly emptyNotice: Locator;
  readonly successAlert: Locator;

  constructor(page: Page) {
    this.page = page;
    this.pageTitle = page.locator('h3:has-text("MIS REQUERIMIENTOS Y TAREAS")');
    this.taskCards = page.locator('div.card.shadow-sm.rounded-4');
    this.emptyNotice = page.locator('div.card:has-text("No hay tareas o requerimientos activos")');
    this.successAlert = page.locator('.alert-success');
  }

  async goto() {
    await this.page.goto('/DocumentTasks/DocenteTasks');
    await this.page.waitForLoadState('domcontentloaded');
  }

  async getTaskCount(): Promise<number> {
    return await this.taskCards.count();
  }

  /**
   * Obtiene la tarjeta de tarea correspondiente a una fase específica (ej. "Inicial", "Seguimiento1", "Seguimiento2", "Final")
   */
  getTaskCardByPhase(phase: string): Locator {
    return this.page.locator(`div.card.shadow-sm.rounded-4:has(span.badge:text-is("${phase}"))`);
  }

  /**
   * Obtiene la tarjeta de una asignatura dada dentro de un requerimiento
   */
  getSubjectCard(subjectCode: string, taskPhase?: string): Locator {
    const parent = taskPhase ? this.getTaskCardByPhase(taskPhase) : this.page;
    return parent.locator(`.card:has(span.badge:text-is("${subjectCode}"))`);
  }

  /**
   * Hace click en el botón "Evidencias" de una materia
   */
  async clickEvidencias(subjectCode: string, taskPhase?: string) {
    const subjectCard = this.getSubjectCard(subjectCode, taskPhase);
    const btn = subjectCard.locator('a:has-text("Evidencias")');
    await expect(btn).toBeVisible();
    await btn.click();
    await this.page.waitForLoadState('domcontentloaded');
  }

  /**
   * Hace click en el botón "Calificar" de una materia
   */
  async clickCalificar(subjectCode: string, taskPhase?: string) {
    const subjectCard = this.getSubjectCard(subjectCode, taskPhase);
    const btn = subjectCard.locator('a:has-text("Calificar")');
    await expect(btn).toBeVisible();
    await btn.click();
    await this.page.waitForLoadState('domcontentloaded');
  }

  /**
   * Verifica si una materia presenta bloqueo secuencial de fase
   */
  async isPhaseLocked(subjectCode: string, taskPhase?: string): Promise<boolean> {
    const subjectCard = this.getSubjectCard(subjectCode, taskPhase);
    const lockAlert = subjectCard.locator('.alert-danger:has-text("Fase Bloqueada")');
    return (await lockAlert.count()) > 0;
  }
}
