import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule, FormsModule } from '@angular/forms';
import { Transaction, TRANSACTION_TYPE } from '../../../../core/models/transaction/transaction.model';
import { Account } from '../../../../core/models/account/account.model';
import { TransactionService } from '../../../../core/services/transaction/transaction.service';
import { AccountService } from '../../../../core/services/account/account.service';
import { NotificationService } from '../../../../core/services/notification/notification.service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-transaction-form',
  imports: [CommonModule, ReactiveFormsModule, FormsModule],
  templateUrl: './transaction-form.component.html',
  styleUrls: ['./transaction-form.component.scss']
})
export class TransactionFormComponent implements OnInit {
  @Output() close = new EventEmitter<void>();
  @Output() loadTransactions = new EventEmitter<void>();
  @Input() idTransaction: string | null = null;

  transactionForm!: FormGroup;
  transaction!: Transaction;
  isEdit: boolean = false;
  isLoading: boolean = false;

  accounts: Account[] = [];
  filteredAccounts: Account[] = [];
  showAccountDropdown = false;

  transactionTypes = TRANSACTION_TYPE.list;

  constructor(
    private fb: FormBuilder,
    private transactionService: TransactionService,
    private accountService: AccountService,
    private notificationService: NotificationService
  ) { }

  ngOnInit(): void {
    this.transactionForm = this.fb.group({
      transactionType: ['', Validators.required],
      value: [0, [Validators.required, Validators.min(0.01)]],
      idAccount: ['', Validators.required],
      idAccountText: ['']
    });

    this.loadAccounts();

    if (this.idTransaction) {
      this.isEdit = true;
      this.isLoading = true;
      this.transactionService.getById(this.idTransaction).subscribe({
        next: res => {
          if (res && res.success && res.data) {
            this.transaction = res.data;
            this.initForm();
          }
          this.isLoading = false;
        },
        error: () => {
          this.isLoading = false;
          this.notificationService.showError('Error cargando la transacción');
        }
      });
    }
  }

  private loadAccounts() {
    this.accountService.getAll().subscribe(accounts => {
      this.accounts = accounts;
      if (this.isEdit && this.transaction) {
        this.setAccountText();
      }
    });
  }

  private initForm() {
    this.transactionForm.patchValue({
      transactionType: this.transaction.transactionType,
      value: this.transaction.value,
      idAccount: this.transaction.idAccount
    });

    if (this.accounts.length > 0) {
      this.setAccountText();
    }
  }

  private setAccountText() {
    const account = this.accounts.find(a => a.idAccount === this.transaction.idAccount);
    if (account) {
      this.transactionForm.patchValue({
        idAccountText: `${account.number} - ${account.customer}`
      });
    }
  }

  closeModal() {
    this.close.emit();
  }

  onAccountFocus() {
    this.showAccountDropdown = true;
    const value = this.transactionForm.get('idAccountText')?.value?.toLowerCase() || '';
    this.filteredAccounts = !value
      ? this.accounts
      : this.accounts.filter(acc =>
        acc.number.toLowerCase().includes(value) ||
        acc.customer.toLowerCase().includes(value)
      );
  }

  filterAccounts() {
    const value = this.transactionForm.get('idAccountText')?.value?.toLowerCase() || '';
    this.filteredAccounts = !value
      ? this.accounts
      : this.accounts.filter(acc =>
        acc.number.toLowerCase().includes(value) ||
        acc.customer.toLowerCase().includes(value)
      );
  }

  selectAccount(acc: Account) {
    this.transactionForm.patchValue({
      idAccount: acc.idAccount,
      idAccountText: `${acc.number} - ${acc.customer}`
    });
    this.showAccountDropdown = false;
  }

  onAccountBlur() {
    setTimeout(() => this.showAccountDropdown = false, 200);
  }

  onSubmit(event: Event) {
    event.preventDefault();
    if (!this.transactionForm.valid) {
      Object.keys(this.transactionForm.controls).forEach(control => {
        this.transactionForm.get(control)?.markAsTouched();
      });
      return;
    }
    this.isLoading = true;
    const formValue = this.transactionForm.value;

    const transactionData = {
      idTransaction: this.transaction?.idTransaction,
      transactionType: formValue.transactionType,
      value: Number(formValue.value),
      idAccount: formValue.idAccount
    };

    if (this.isEdit) {
      this.transactionService.update(this.transaction.idTransaction, transactionData).subscribe({
        next: () => {
          this.isLoading = false;
          this.notificationService.showSuccess('Transacción actualizada correctamente');
          this.closeModal();
          this.loadTransactions.emit();
        },
        error: () => {
          this.isLoading = false;
          this.notificationService.showError('Error actualizando la transacción');
        }
      });
    } else {
      this.transactionService.create(transactionData).subscribe({
        next: () => {
          this.isLoading = false;
          this.notificationService.showSuccess('Transacción creada correctamente');
          this.closeModal();
          this.loadTransactions.emit();
        },
        error: (response) => {
          this.isLoading = false;
          this.notificationService.showError(`Error creando la transacción: ${response.error.error}`);
        }
      });
    }
  }
}
