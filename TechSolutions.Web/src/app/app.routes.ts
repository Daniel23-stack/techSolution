import { Routes } from '@angular/router';
import { authGuard, guestGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  {
    path: '',
    redirectTo: 'customers',
    pathMatch: 'full'
  },
  {
    path: 'login',
    loadComponent: () => import('./features/auth/login/login.component').then(m => m.LoginComponent),
    canActivate: [guestGuard]
  },
  {
    path: 'register',
    loadComponent: () => import('./features/auth/register/register.component').then(m => m.RegisterComponent),
    canActivate: [guestGuard]
  },
  {
    path: 'customers',
    canActivate: [authGuard],
    children: [
      {
        path: '',
        loadComponent: () => import('./features/customers/customer-list/customer-list.component').then(m => m.CustomerListComponent)
      },
      {
        path: 'create',
        loadComponent: () => import('./features/customers/customer-create/customer-create.component').then(m => m.CustomerCreateComponent)
      },
      {
        path: ':id',
        loadComponent: () => import('./features/customers/customer-details/customer-details.component').then(m => m.CustomerDetailsComponent)
      },
      {
        path: ':id/edit',
        loadComponent: () => import('./features/customers/customer-edit/customer-edit.component').then(m => m.CustomerEditComponent)
      }
    ]
  },
  {
    path: '**',
    redirectTo: 'customers'
  }
];
