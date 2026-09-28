import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },

  // Auth routes (no guard)
  { path: 'auth/login', loadComponent: () => import('./features/auth/login/login.component').then(m => m.LoginComponent) },
  { path: 'auth/register', loadComponent: () => import('./features/auth/register/register.component').then(m => m.RegisterComponent) },
  { path: 'auth/verify-email', loadComponent: () => import('./features/auth/verify-email/verify-email.component').then(m => m.VerifyEmailComponent) },
  { path: 'auth/verify-code', loadComponent: () => import('./features/auth/verify-code/verify-code.component').then(m => m.VerifyCodeComponent) },
  { path: 'auth/forgot-password', loadComponent: () => import('./features/auth/forgot-password/forgot-password.component').then(m => m.ForgotPasswordComponent) },
  { path: 'auth/reset-password', loadComponent: () => import('./features/auth/reset-password/reset-password.component').then(m => m.ResetPasswordComponent) },

  // Protected routes
  {
    path: '',
    canActivate: [authGuard],
    children: [
      { path: 'dashboard', loadComponent: () => import('./features/dashboard/dashboard.component').then(m => m.DashboardComponent) },

      // Products
      { path: 'products', loadComponent: () => import('./features/products/product-list/product-list.component').then(m => m.ProductListComponent) },
      { path: 'products/new', loadComponent: () => import('./features/products/product-form/product-form.component').then(m => m.ProductFormComponent) },
      { path: 'products/:id/edit', loadComponent: () => import('./features/products/product-form/product-form.component').then(m => m.ProductFormComponent) },

      // Machines
      { path: 'machines', loadComponent: () => import('./features/machines/machine-list/machine-list.component').then(m => m.MachineListComponent) },
      { path: 'machines/new', loadComponent: () => import('./features/machines/machine-form/machine-form.component').then(m => m.MachineFormComponent) },
      { path: 'machines/:id/edit', loadComponent: () => import('./features/machines/machine-form/machine-form.component').then(m => m.MachineFormComponent) },

      // Employees
      { path: 'employees', loadComponent: () => import('./features/employees/employee-list/employee-list.component').then(m => m.EmployeeListComponent) },
      { path: 'employees/new', loadComponent: () => import('./features/employees/employee-form/employee-form.component').then(m => m.EmployeeFormComponent) },
      { path: 'employees/:id/edit', loadComponent: () => import('./features/employees/employee-form/employee-form.component').then(m => m.EmployeeFormComponent) },

      // Inventory
      { path: 'inventory', loadComponent: () => import('./features/inventory/inventory-list/inventory-list.component').then(m => m.InventoryListComponent) },

      // Production
      { path: 'production', loadComponent: () => import('./features/production/production-list/production-list.component').then(m => m.ProductionListComponent) },

      // Maintenance
      { path: 'maintenance', loadComponent: () => import('./features/maintenance/maintenance-list/maintenance-list.component').then(m => m.MaintenanceListComponent) },

      // Quality
      { path: 'quality', loadComponent: () => import('./features/quality/quality-list/quality-list.component').then(m => m.QualityListComponent) },

      // Suppliers
      { path: 'suppliers', loadComponent: () => import('./features/suppliers/supplier-list/supplier-list.component').then(m => m.SupplierListComponent) },
      { path: 'suppliers/new', loadComponent: () => import('./features/suppliers/supplier-form/supplier-form.component').then(m => m.SupplierFormComponent) },
      { path: 'suppliers/:id/edit', loadComponent: () => import('./features/suppliers/supplier-form/supplier-form.component').then(m => m.SupplierFormComponent) },

      // Customers
      { path: 'customers', loadComponent: () => import('./features/customers/customer-list/customer-list.component').then(m => m.CustomerListComponent) },
      { path: 'customers/new', loadComponent: () => import('./features/customers/customer-form/customer-form.component').then(m => m.CustomerFormComponent) },
      { path: 'customers/:id/edit', loadComponent: () => import('./features/customers/customer-form/customer-form.component').then(m => m.CustomerFormComponent) },

      // Sales
      { path: 'sales', loadComponent: () => import('./features/sales/sales-list/sales-list.component').then(m => m.SalesListComponent) },

      // Invoices
      { path: 'invoices', loadComponent: () => import('./features/invoices/invoice-list/invoice-list.component').then(m => m.InvoiceListComponent) },

      // Payments
      { path: 'payments', loadComponent: () => import('./features/payments/payment-list/payment-list.component').then(m => m.PaymentListComponent) },

      // Shipments
      { path: 'shipments', loadComponent: () => import('./features/shipments/shipment-list/shipment-list.component').then(m => m.ShipmentListComponent) },

      // Price Lists
      { path: 'price-lists', loadComponent: () => import('./features/price-lists/price-list-list/price-list-list.component').then(m => m.PriceListListComponent) },

      // Utility
      { path: 'unauthorized', loadComponent: () => import('./features/unauthorized/unauthorized.component').then(m => m.UnauthorizedComponent) },
    ]
  },

  { path: '**', redirectTo: 'dashboard' }
];
