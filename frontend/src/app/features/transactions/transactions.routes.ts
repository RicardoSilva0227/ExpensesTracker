import { Routes } from '@angular/router';
import { TransactionsStore } from './transactions.store';

export const TRANSACTIONS_ROUTES: Routes = [
  {
    path: '',
    providers: [TransactionsStore],
    children: [
      { path: '', loadComponent: () => import('./transaction-list.page').then((m) => m.TransactionListPage) },
      { path: 'new', loadComponent: () => import('./transaction-form.page').then((m) => m.TransactionFormPage) },
      { path: ':id/edit', loadComponent: () => import('./transaction-form.page').then((m) => m.TransactionFormPage) },
    ],
  },
];
