import { Routes } from '@angular/router';

export default [
  {
    title: "Login Failed",
    path: 'login-failed',
    loadComponent: () => import('./pages/login-failed/login-failed').then(m => m.LoginFailed),
  },
] satisfies Routes;