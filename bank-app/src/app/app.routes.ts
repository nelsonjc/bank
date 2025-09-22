import { Routes } from '@angular/router';
import { LayoutComponent } from './shared/components/layout/layout.component';
import { CustomersComponent } from './business/customers/container/customers.component';
import { AccountsComponent } from './business/accounts/container/accounts.component';
import { TransactionsComponent } from './business/transactions/container/transactions.component';
import { ReportsComponent } from './business/reports/container/reports.component';

export const routes: Routes = [
     {
    path: '',
    component: LayoutComponent,
    children: [
      { path: 'clientes', component: CustomersComponent },
      { path: 'cuentas', component: AccountsComponent },
      { path: 'movimientos', component: TransactionsComponent },
      { path: 'reportes', component: ReportsComponent },
      { path: '', redirectTo: 'clientes', pathMatch: 'full' },
    ]
  },
  { path: '**', redirectTo: '' }
];
