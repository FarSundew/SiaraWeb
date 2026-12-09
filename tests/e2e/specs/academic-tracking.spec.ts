import { test, expect } from '../fixtures/test-fixtures';
import { TRACKING_DATA_CASES, TEST_SUBJECTS } from '../helpers/test-data';

test.describe('Captura y Auditoría de Seguimiento Académico (Academic Tracking)', () => {
  test.beforeEach(async ({ setupMockRoutes }) => {
    if (process.env.MOCK_MODE !== 'false') {
      await setupMockRoutes();
    }
  });

  test('01. Debe cargar el formulario de seguimiento con información de la asignatura y fase', async ({
    academicTrackingPage,
  }) => {
    await academicTrackingPage.goto(TEST_SUBJECTS.defaultSubject.id, 2);

    await expect(academicTrackingPage.pageHeading).toBeVisible();
    await expect(academicTrackingPage.pageHeading).toContainText('SEGUIMIENTO ACADÉMICO');
    await expect(academicTrackingPage.subjectInfo).toContainText('Estructura de Datos');
  });

  test('02. Debe mantener oculta la acción correctiva cuando la reprobación es menor al 40%', async ({
    academicTrackingPage,
  }) => {
    await academicTrackingPage.goto(TEST_SUBJECTS.defaultSubject.id, 2);

    const tc = TRACKING_DATA_CASES.lowFailure;
    await academicTrackingPage.fillMetrics({
      total: tc.total,
      approved: tc.approved,
      failed: tc.failed,
      dropped: tc.dropped,
    });

    // Validar que la sección de acción correctiva permanece oculta
    await expect(academicTrackingPage.correctiveActionSection).toHaveClass(/d-none/);
  });

  test('03. Debe desplegar dinámicamente la sección de acción correctiva cuando la reprobación es >= 40%', async ({
    academicTrackingPage,
  }) => {
    await academicTrackingPage.goto(TEST_SUBJECTS.defaultSubject.id, 2);

    const tc = TRACKING_DATA_CASES.highFailureExact40;
    await academicTrackingPage.fillMetrics({
      total: tc.total,
      approved: tc.approved,
      failed: tc.failed,
      dropped: tc.dropped,
      observations: tc.observations,
    });

    // Validar que la sección se vuelve visible (se retira la clase d-none)
    await expect(academicTrackingPage.correctiveActionSection).not.toHaveClass(/d-none/);

    // Validar cálculo dinámico del porcentaje en pantalla
    const calculatedText = await academicTrackingPage.getCalculatedFailureText();
    expect(calculatedText).toContain('40.0%');
    expect(calculatedText).toContain('>= 40%');

    // Campo de observaciones debe ser obligatorio
    await expect(academicTrackingPage.observationsInput).toHaveAttribute('required', 'required');
  });

  test('04. Debe validar la coherencia de alumnos y mostrar feedback de error si no coincide el total', async ({
    academicTrackingPage,
  }) => {
    await academicTrackingPage.goto(TEST_SUBJECTS.defaultSubject.id, 2);

    // Ingresar datos incoherentes: Total 30, pero aprobados 10, reprobados 5, desertores 0 (suma = 15 != 30)
    await academicTrackingPage.fillMetrics({
      total: 30,
      approved: 10,
      failed: 5,
      dropped: 0,
    });

    await academicTrackingPage.submit();

    // Debe mostrar alerta de error indicando la discrepancia
    await expect(academicTrackingPage.errorAlert).toBeVisible();
    await expect(academicTrackingPage.errorAlert).toContainText('debe coincidir exactamente con el total');
  });

  test('05. Debe registrar exitosamente cuando los datos son válidos y consistentes', async ({
    academicTrackingPage,
  }) => {
    await academicTrackingPage.goto(TEST_SUBJECTS.defaultSubject.id, 2);

    const tc = TRACKING_DATA_CASES.lowFailure;
    await academicTrackingPage.fillMetrics({
      total: tc.total,
      approved: tc.approved,
      failed: tc.failed,
      dropped: tc.dropped,
    });

    await academicTrackingPage.submit();

    // Debe mostrar alerta de éxito
    await expect(academicTrackingPage.successAlert).toBeVisible();
    await expect(academicTrackingPage.successAlert).toContainText('exitosamente');
  });

  test('06. Debe mostrar la tabla de estadísticas históricas de temas registrados', async ({
    academicTrackingPage,
  }) => {
    await academicTrackingPage.goto(TEST_SUBJECTS.defaultSubject.id, 2);

    await expect(academicTrackingPage.statsTable).toBeVisible();
    const count = await academicTrackingPage.getRecordedThemesCount();
    expect(count).toBeGreaterThan(0);

    // Verificar columnas de porcentaje de acreditación y reprobación
    const firstRow = academicTrackingPage.statsRows.first();
    await expect(firstRow).toContainText('Tema 1');
    await expect(firstRow).toContainText('%');
  });
});
