import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormBuilder, FormGroup, FormControl, Validators, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Account, ACCOUNT_TYPE } from '../../../../core/models/account/account.model';
import { AccountService } from '../../../../core/services/account/account.service';
import { NotificationService } from '../../../../core/services/notification/notification.service';
import { Customer } from '../../../../core/models/customer/customer.model';
import { CustomerService } from '../../../../core/services/customer/customer.service';

@Component({
  selector: 'app-account-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, FormsModule],
  templateUrl: './account-form.component.html',
  styleUrls: ['./account-form.component.scss']
})
export class AccountFormComponent implements OnInit {

  @Output() close = new EventEmitter<void>();
  @Output() loadAccounts = new EventEmitter<void>();
  @Input() idAccount: string | null = null;

  accountForm!: FormGroup;
  account!: Account;
  isEdit: boolean = false;
  isLoading: boolean = false;

  accountTypes = ACCOUNT_TYPE.list;

  customerControl = new FormControl('', Validators.required);
  customers: Customer[] = [];
  filteredCustomers: Customer[] = [];
  showDropdown: boolean = false;

  constructor(
    private fb: FormBuilder,
    private accountService: AccountService,
    private notificationService: NotificationService,
    private customerService: CustomerService
  ) { }

  ngOnInit(): void {
    this.accountForm = this.fb.group({
      number: ['', Validators.required],
      accountType: ['', Validators.required],
      state: [true, Validators.required],
      idCustomer: ['', Validators.required],
      openingBalance: [0, Validators.required]
    });

    // Cargar clientes
    this.customerService.getAll().subscribe(res => {
      if (res?.success && res.data) {
        this.customers = res.data;
        this.filteredCustomers = [...this.customers];
      }
    });

    this.customerControl.valueChanges.subscribe(value => {
      const term = (value ?? '').toString().toLowerCase();

      this.filteredCustomers = this.customers.filter(c =>
        c.name.toLowerCase().includes(term)
      );

      this.showDropdown = true;

      const idCustomerControl = this.accountForm.get('idCustomer');
      if (idCustomerControl) {
        idCustomerControl.setValue('');
      }
    });

    if (this.idAccount) {
      this.isEdit = true;
      this.isLoading = true;
      this.accountService.getById(this.idAccount).subscribe({
        next: res => {
          if (res) {
            this.account = res;
            this.initForm();
          }
          this.isLoading = false;
        },
        error: err => {
          this.isLoading = false;
          this.notificationService.showError('Error cargando la cuenta');
        }
      });
    }
  }

  private initForm() {
    this.accountForm.patchValue({
      number: this.account.number,
      accountType: this.account.type,
      state: this.account.state,
      idCustomer: this.account.idCustomer,
      openingBalance: this.account.balance
    });

    const cliente = this.customers.find(c => c.idCustomer === this.account.idCustomer);
    if (cliente) {
      this.customerControl.setValue(cliente.name, { emitEvent: false });
    }
  }

  // Selección del cliente
  selectCustomer(customer: Customer) {
    this.customerControl.setValue(customer.name);
    this.accountForm.get('idCustomer')?.setValue(customer.idCustomer);
    this.showDropdown = false;
  }

  onBlur() {
    setTimeout(() => this.showDropdown = false, 200); // Permite click en li
  }

  closeModal() {
    this.close.emit();
  }

  onSubmit(event: Event) {
    event.preventDefault();

    if (this.accountForm.valid) {
      this.isLoading = true;

      const formValue = this.accountForm.value;

      const accountData = {
        idAccount: this.account?.idAccount,
        number: formValue.number,
        accountType: formValue.accountType,
        state: formValue.state,
        idCustomer: formValue.idCustomer,
        openingBalance: Number(formValue.openingBalance)
      };

      if (this.isEdit) {
        this.accountService.update(this.account.idAccount, accountData).subscribe({
          next: () => {
            this.isLoading = false;
            this.notificationService.showSuccess('Cuenta actualizada correctamente');
            this.closeModal();
            this.loadAccounts.emit();
          },
          error: () => {
            this.isLoading = false;
            this.notificationService.showError('Error actualizando la cuenta');
          }
        });
      } else {
        this.accountService.create(accountData).subscribe({
          next: () => {
            this.isLoading = false;
            this.notificationService.showSuccess('Cuenta creada correctamente');
            this.closeModal();
            this.loadAccounts.emit();
          },
          error: () => {
            this.isLoading = false;
            this.notificationService.showError('Error creando la cuenta');
          }
        });
      }
    } else {
      Object.keys(this.accountForm.controls).forEach(controlName => {
        const control = this.accountForm.get(controlName);
        if (control && control.invalid) control.markAsTouched();
      });
    }
  }
}
