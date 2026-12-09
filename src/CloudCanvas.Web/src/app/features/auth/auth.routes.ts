import { Routes } from '@angular/router';

export default [
  {
    path: 'login-failed',
    loadComponent: () => import('./pages/login-failed/login-failed').then(m => m.LoginFailed),
  },
] satisfies Routes;