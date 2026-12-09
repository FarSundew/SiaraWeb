import { Page, Locator, expect } from '@playwright/test';

/**
 * Page Object Model para la pantalla de Inicio de Sesión de SIARAWEB.
 * Ruta: /Identity/Account/Login
 */
export class LoginPage {
  readonly page: Page;
  readonly emailInput: Locator;
  readonly passwordInput: Locator;
  readonly loginButton: Locator;
  readonly forgotPasswordLink: Locator;
  readonly errorSummary: Locator;
  readonly emailValidationError: Locator;
  readonly passwordValidationError: Locator;
  readonly logoutButton: Locator;
  readonly logoImage: Locator;
  readonly cardTitle: Locator;

  constructor(page: Page) {
    this.page = page;
    this.emailInput = page.locator('input#Input_Email, input[name="Input.Email"], input[placeholder="USUARIO"]');
    this.passwordInput = page.locator('input#Input_Password, input[name="Input.Password"], input[placeholder="CONTRASEÑA"]');
    this.loginButton = page.locator('button#login-submit, button[type="submit"]:has-text("INGRESAR")');
    this.forgotPasswordLink = page.locator('a#forgot-password');
    this.errorSummary = page.locator('.texto-error.validation-summary-errors, [asp-validation-summary="ModelOnly"], div.texto-error ul li');
    this.emailValidationError = page.locator('span[data-valmsg-for="Input.Email"], span.texto-error:below(input#Input_Email)');
    this.passwordValidationError = page.locator('span[data-valmsg-for="Input.Password"], span.texto-error:below(input#Input_Password)');
    this.logoutButton = page.locator('form[action*="/Account/Logout"] button, button:has-text("Salir")');
    this.logoImage = page.locator('img.logo-siara-centro');
    this.cardTitle = page.locator('h3.titulo-pantalla');
  }

  /**
   * Navega a la página de Login
   */
  async goto(returnUrl?: string) {
    const targetUrl = returnUrl 
      ? `/Identity/Account/Login?ReturnUrl=${encodeURIComponent(returnUrl)}`
      : '/Identity/Account/Login';
    await this.page.goto(targetUrl);
    await this.page.waitForLoadState('domcontentloaded');
  }

  /**
   * Ejecuta el inicio de sesión con las credenciales indicadas
   */
  async login(email: string, pass: string) {
    await this.emailInput.waitFor({ state: 'visible' });
    await this.emailInput.fill(email);
    await this.passwordInput.fill(pass);
    await this.loginButton.click();
  }

  /**
   * Realiza el logout del usuario actualmente autenticado
   */
  async logout() {
    await expect(this.logoutButton).toBeVisible();
    await this.logoutButton.click();
    await this.page.waitForLoadState('domcontentloaded');
  }

  /**
   * Verifica si la vista actual corresponde a la pantalla de login
   */
  async isAtLoginPage(): Promise<boolean> {
    return this.page.url().includes('/Identity/Account/Login');
  }

  /**
   * Obtiene el texto del error de validación o del resumen de errores
   */
  async getErrorMessage(): Promise<string> {
    const count = await this.errorSummary.count();
    if (count > 0) {
      return (await this.errorSummary.first().innerText()).trim();
    }
    return '';
  }
}
