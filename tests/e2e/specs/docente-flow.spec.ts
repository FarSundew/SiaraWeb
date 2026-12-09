import { test, expect } from '../fixtures/test-fixtures';
import { TEST_SUBJECTS } from '../helpers/test-data';

test.describe('Flujo del Docente y Gestión de Entregas (Docente Flow)', () => {
  test.beforeEach(async ({ setupMockRoutes }) => {
    if (process.env.MOCK_MODE !== 'false') {
      await setupMockRoutes();
    }
  });

  test('01. Debe desplegar la bandeja de tareas con encabezado institucional y requerimientos activos', async ({
    docenteTasksPage,
  }) => {
    await docenteTasksPage.goto();

    // Validar título y descripción
    await expect(docenteTasksPage.pageTitle).toBeVisible();
    await expect(docenteTasksPage.pageTitle).toContainText('MIS REQUERIMIENTOS Y TAREAS');

    // Comprobar que existen tarjetas de tareas
    const taskCount = await docenteTasksPage.getTaskCount();
    expect(taskCount).toBeGreaterThan(0);
  });

  test('02. Debe clasificar requerimientos por fases: Inicial y Seguimientos', async ({
    docenteTasksPage,
  }) => {
    await docenteTasksPage.goto();

    // Validar tarea de Fase Inicial
    const taskInicial = docenteTasksPage.getTaskCardByPhase('Inicial');
    await expect(taskInicial).toBeVisible();
    await expect(taskInicial).toContainText('Instrumentación Didáctica');

    // Validar tarea de Fase Seguimiento 1
    const taskSeg1 = docenteTasksPage.getTaskCardByPhase('Seguimiento1');
    await expect(taskSeg1).toBeVisible();
    await expect(taskSeg1).toContainText('1er Reporte Parcial');
  });

  test('03. Debe permitir acceder al buzón de evidencias PDF para una asignatura', async ({
    docenteTasksPage,
    page,
  }) => {
    await docenteTasksPage.goto();

    const subject = TEST_SUBJECTS.defaultSubject;
    const taskInicial = docenteTasksPage.getTaskCardByPhase('Inicial');
    const subjectCard = taskInicial.locator(`.card:has(span.badge:text-is("${subject.code}"))`);
    await expect(subjectCard).toBeVisible();

    // Botón de subir evidencias
    const btnEvidencias = subjectCard.locator('a:has-text("Evidencias")');
    await expect(btnEvidencias).toBeVisible();
    expect(await btnEvidencias.getAttribute('href')).toContain('/Documents/Upload/');
  });

  test('04. Debe permitir acceder a la captura de calificaciones en fases de seguimiento', async ({
    docenteTasksPage,
    page,
  }) => {
    await docenteTasksPage.goto();

    const subject = TEST_SUBJECTS.defaultSubject;
    const taskSeg1 = docenteTasksPage.getTaskCardByPhase('Seguimiento1');
    const subjectCard = taskSeg1.locator(`.card:has(span.badge:text-is("${subject.code}"))`);
    await expect(subjectCard).toBeVisible();

    // Botón Calificar
    const btnCalificar = subjectCard.locator('a:has-text("Calificar")');
    await expect(btnCalificar).toBeVisible();
    expect(await btnCalificar.getAttribute('href')).toContain('/AcademicTrackings/Capture/');
  });

  test('05. Debe bloquear el acceso a fases posteriores si no se han completado las fases previas', async ({
    docenteTasksPage,
  }) => {
    await docenteTasksPage.goto();

    // En Seguimiento 2, la materia secundaria no tiene entregado Seguimiento 1
    const taskSeg2 = docenteTasksPage.getTaskCardByPhase('Seguimiento2');
    await expect(taskSeg2).toBeVisible();

    const lockAlert = taskSeg2.locator('.alert-danger:has-text("Fase Bloqueada")');
    await expect(lockAlert).toBeVisible();
    await expect(lockAlert).toContainText('Entrega previa requerida');
  });
});
