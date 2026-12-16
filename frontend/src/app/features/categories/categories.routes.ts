import { Routes } from '@angular/router';

export const CATEGORIES_ROUTES: Routes = [
  { path: '', loadComponent: () => import('./category-list.page').then((m) => m.CategoryListPage) },
  { path: 'new', loadComponent: () => import('./category-form.page').then((m) => m.CategoryFormPage) },
  { path: ':id/edit', loadComponent: () => import('./category-form.page').then((m) => m.CategoryFormPage) },
];
