import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
  {
    path: 'dashboard',
    loadComponent: () => import('./components/dashboard/dashboard.component').then((m) => m.DashboardComponent),
  },
  { path: 'transactions', loadChildren: () => import('./features/transactions/transactions.routes').then((m) => m.TRANSACTIONS_ROUTES) },
  { path: 'wallets', loadChildren: () => import('./features/wallets/wallets.routes').then((m) => m.WALLETS_ROUTES) },
  {
    path: 'configs',
    loadComponent: () => import('./components/configs/configs.component').then((m) => m.ConfigsComponent),
  },
  { path: '**', redirectTo: 'dashboard' },
];
