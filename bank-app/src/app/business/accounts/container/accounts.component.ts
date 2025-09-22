import { Component, OnInit } from '@angular/core';
import { Account } from '../../../core/models/account/account.model';
import { AccountService } from '../../../core/services/account/account.service';
import { NotificationService } from '../../../core/services/notification/notification.service';
import { AccountFormComponent } from "../components/account-form/account-form.component";
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-accounts',
  imports: [AccountFormComponent, CommonModule, FormsModule],
  templateUrl: './accounts.component.html',
  styleUrl: './accounts.component.scss'
})
export class AccountsComponent implements OnInit {

  accounts: Account[] = [];
  searchText: string = '';
  showAccountForm: boolean = false;
  idAccountEdit: string | null = null;

  constructor(
    private accountService: AccountService,
    private notificationService: NotificationService
  ) {}

  ngOnInit(): void {
    this.loadAccounts();
  }

  loadAccounts(): void {
    this.accountService.getAll().subscribe({
      next: (res) => this.accounts = res,
      error: (err) => this.notificationService.showError('Error cargando cuentas')
    });
  }

  filteredAccounts(): Account[] {
    const text = this.searchText.toLowerCase();
    return this.accounts.filter(a =>
      a.number.toLowerCase().includes(text) ||
      a.typeName.toLowerCase().includes(text) ||
      a.customer.toLowerCase().includes(text)
    );
  }

  openNewAccount(): void {
    this.idAccountEdit = null;
    this.showAccountForm = true;
  }

  editAccount(account: Account): void {
    this.idAccountEdit = account.idAccount;
    this.showAccountForm = true;
  }

  closeAccountForm(): void {
    this.showAccountForm = false;
    this.idAccountEdit = null;
  }

  deleteAccount(account: Account): void {
    this.notificationService.showConfirm(`¿Deseas eliminar la cuenta ${account.number}?`)
      .then(confirm => {
        if (confirm) {
          this.accountService.delete(account.idAccount).subscribe({
            next: () => {
              this.notificationService.showSuccess('Cuenta eliminada');
              this.loadAccounts();
            },
            error: () => this.notificationService.showError('Error eliminando la cuenta')
          });
        }
      });
  }

  toggleChangeState(account: Account): void {
    const newState = !account.state;
    this.accountService.changeState(account.idAccount, newState).subscribe({
      next: () => {
        account.state = newState;
        this.notificationService.showSuccess(`Cuenta ${newState ? 'activada' : 'inactivada'}`);
      },
      error: () => this.notificationService.showError('Error cambiando estado')
    });
  }
}