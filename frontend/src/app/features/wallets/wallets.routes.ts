import { Routes } from '@angular/router';

export const WALLETS_ROUTES: Routes = [
  { path: '', loadComponent: () => import('./wallet-list.page').then((m) => m.WalletListPage) },
  { path: 'new', loadComponent: () => import('./wallet-form.page').then((m) => m.WalletFormPage) },
  { path: ':id/edit', loadComponent: () => import('./wallet-form.page').then((m) => m.WalletFormPage) },
];
