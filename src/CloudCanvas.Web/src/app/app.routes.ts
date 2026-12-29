import { Routes } from '@angular/router';
import { MsalGuard } from '@azure/msal-angular';
export const routes: Routes = [
    {
        title: 'Profile',
        path: 'profile',
        loadComponent: () => import('../app/features/profile/pages/profile-page/profile-page').then(m => m.ProfilePage),
        canActivate: [
            MsalGuard
        ]
    },
    {
        title: 'Galleries',
        path: 'galleries',
        loadComponent: () => import('./features/galleries/galleries').then(m => m.Galleries)
    },
    {
        title: 'Home',
        path: 'home',
        loadComponent: () => import('./features/home/home').then(m => m.Home)
    }, 
    {
        title: 'Home',
        path: '**',
        redirectTo: 'home'
    },
    {
        path: 'auth',
        loadChildren: () => import('./features/auth/auth.routes')
    }
];