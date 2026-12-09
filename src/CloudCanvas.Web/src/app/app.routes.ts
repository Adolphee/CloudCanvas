import { Routes } from '@angular/router';
import { MsalGuard } from '@azure/msal-angular';
export const routes: Routes = [
    {
        path: 'profile',
        loadComponent: () => import('./guarded/guarded').then(m => m.Guarded),
        canActivate: [
            MsalGuard
        ]
    },
    {
        path: 'home',
        loadComponent: () => import('./home/home').then(m => m.Home)
    },
    {
        path: '',
        loadChildren: () => import('./features/auth/auth.routes'),
    },
    { 
        path: '**', redirectTo: 'home'
    },
];