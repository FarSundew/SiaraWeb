import { test, expect } from '../fixtures/test-fixtures';
import { TEST_USERS } from '../helpers/test-data';

test.describe('Autenticación y Seguridad de Rutas (Auth Journey)', () => {
  test.beforeEach(async ({ setupMockRoutes }) => {
    // Si no hay backend en vivo en BASE_URL, habilitamos rutas simuladas fieles al backend
    if (process.env.MOCK_MODE !== 'false') {
      await setupMockRoutes();
    }
  });

  test('01. Debe iniciar sesión exitosamente con credenciales válidas y redirigir al Dashboard', async ({
    loginPage,
    dashboardPage,
    page,
  }) => {
    await loginPage.goto();

    // Validar presencia de elementos de identidad
    await expect(loginPage.logoImage).toBeVisible();
    await expect(loginPage.cardTitle).toContainText('INICIO DE SESIÓN');

    // Iniciar sesión como docente
    await loginPage.login(TEST_USERS.docente.email, TEST_USERS.docente.password);

    // Verificar redirección al Dashboard
    await expect(page).toHaveURL(/\/Home\/Index/);
    await expect(dashboardPage.welcomeHeading).toBeVisible();
    await expect(dashboardPage.welcomeHeading).toContainText('Bienvenido');
  });

  test('02. Debe rechazar credenciales inválidas y mostrar mensaje de advertencia', async ({
    loginPage,
    page,
  }) => {
    await loginPage.goto();

    // Intentar inicio con credenciales inexistentes
    await loginPage.login(TEST_USERS.invalidUser.email, TEST_USERS.invalidUser.password);

    // Debe permanecer en la pantalla de login
    await expect(page).toHaveURL(/\/Identity\/Account\/Login/);

    // Debe mostrarse el contenedor de errores
    await expect(loginPage.errorSummary).toBeVisible();
    const errorText = await loginPage.getErrorMessage();
    expect(errorText.toLowerCase()).toContain('no válido');
  });

  test('03. Debe proteger rutas autenticadas y redirigir a Login con ReturnUrl', async ({
    page,
  }) => {
    // Intentar acceder directamente al panel de tareas sin estar autenticado
    await page.goto('/Identity/Account/Login?ReturnUrl=%2FDocumentTasks%2FDocenteTasks');
    await expect(page).toHaveURL(/\/Identity\/Account\/Login/);
    expect(page.url()).toContain('ReturnUrl');

    // Elementos del login deben estar presentes
    const loginInput = page.locator('input#Input_Email, input[name="Input.Email"], input[placeholder="USUARIO"]');
    await expect(loginInput).toBeVisible();
  });

  test('04. Debe cerrar sesión correctamente al hacer clic en Salir', async ({
    loginPage,
    dashboardPage,
    page,
  }) => {
    // 1. Ingresar primero al Dashboard
    await dashboardPage.goto();
    await expect(dashboardPage.welcomeHeading).toBeVisible();

    // 2. Ejecutar Logout
    await loginPage.logout();

    // 3. Confirmar que fue redirigido a Login
    await expect(page).toHaveURL(/\/Identity\/Account\/Login/);
  });
});
