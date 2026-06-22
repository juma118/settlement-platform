import { Routes } from '@angular/router';
import { authGuard } from './core/auth.guard';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'properties' },
  {
    path: 'login',
    loadComponent: () => import('./features/login/login.component').then((m) => m.LoginComponent)
  },
  {
    path: 'properties',
    loadComponent: () => import('./features/properties/properties.component').then((m) => m.PropertiesComponent)
  },
  {
    path: 'transactions',
    canActivate: [authGuard],
    loadComponent: () => import('./features/transactions/transactions.component').then((m) => m.TransactionsComponent)
  },
  {
    path: 'transactions/:id',
    canActivate: [authGuard],
    loadComponent: () => import('./features/transactions/transaction-detail.component').then((m) => m.TransactionDetailComponent)
  },
  { path: '**', redirectTo: 'properties' }
];
