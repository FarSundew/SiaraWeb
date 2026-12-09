/**
 * Constantes y Datos de Prueba para la Suite E2E de SIARAWEB
 */

export const TEST_USERS = {
  admin: {
    email: process.env.TEST_ADMIN_EMAIL || 'admin@tecnm.mx',
    password: process.env.TEST_ADMIN_PASSWORD || 'TecNM#2026Admin!',
    name: 'Administrador del Sistema',
    role: 'Administrador',
  },
  docente: {
    email: process.env.TEST_DOCENTE_EMAIL || 'docente@tecnm.mx',
    password: process.env.TEST_DOCENTE_PASSWORD || 'Docente#2026Pass!',
    name: 'Ing. Carlos Mendoza',
    role: 'Docente',
  },
  jefeCarrera: {
    email: process.env.TEST_JEFE_EMAIL || 'jefatura.sistemas@tecnm.mx',
    password: process.env.TEST_JEFE_PASSWORD || 'Jefe#2026Sistemas!',
    name: 'M.C. Laura Valenzuela',
    role: 'JefeCarrera',
  },
  invalidUser: {
    email: 'usuario.inexistente@tecnm.mx',
    password: 'PasswordErronea123!',
  },
};

export const TEST_SUBJECTS = {
  defaultSubject: {
    id: 1,
    code: 'SCD-1008',
    name: 'Estructura de Datos',
    group: '4A',
    semestre: 4,
  },
  secondarySubject: {
    id: 2,
    code: 'SCC-1017',
    name: 'Métodos Numéricos',
    group: '4B',
    semestre: 4,
  },
};

export const TRACKING_DATA_CASES = {
  lowFailure: {
    unit: 1,
    total: 30,
    approved: 26,
    failed: 4,     // 4/30 = 13.3% (< 40%)
    dropped: 0,
    expectedFailureRate: 13.3,
    requiresObservations: false,
  },
  highFailureExact40: {
    unit: 2,
    total: 30,
    approved: 18,
    failed: 12,    // 12/30 = 40.0% (>= 40%)
    dropped: 0,
    expectedFailureRate: 40.0,
    requiresObservations: true,
    observations: 'Se calendarizan 3 asesorías grupales de refuerzo y taller de problemas prácticos en laboratorio.',
  },
  highFailureCritical: {
    unit: 3,
    total: 25,
    approved: 10,
    failed: 14,    // 14/25 = 56.0% (>= 40%)
    dropped: 1,
    expectedFailureRate: 56.0,
    requiresObservations: true,
    observations: 'Plan remedial urgente: revisión de contenidos previos con ejercicios guiados y asesoría entre pares.',
  },
};
