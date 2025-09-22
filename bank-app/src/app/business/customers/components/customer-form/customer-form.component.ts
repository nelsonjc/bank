import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormBuilder, FormGroup, FormsModule, NgModel, ReactiveFormsModule, Validators } from '@angular/forms';
import { Customer, GENDERS } from '../../../../core/models/customer/customer.model';
import { CustomerService } from '../../../../core/services/customer/customer.service';
import { NotificationService } from '../../../../core/services/notification/notification.service';
import { ApiResponseHandlerService } from '../../../../core/services/api-service/api-response-handler.service';
import { CustomerCreateRequest } from '../../../../core/models/customer/customer-create.request';
import { passwordMatchValidator } from '../../../../shared/validators/password-match.validator';
import { CustomerUpdateRequest } from '../../../../core/models/customer/customer-updaterequest';
import { SecurityService } from '../../../../core/services/security/security.service';

@Component({
  selector: 'app-customer-form',
  imports: [CommonModule, ReactiveFormsModule, FormsModule],
  templateUrl: './customer-form.component.html',
  styleUrl: './customer-form.component.scss'
})
export class CustomerFormComponent implements OnInit {


  @Output() close = new EventEmitter<void>();
  @Output() loadCustomers = new EventEmitter<any>();
  @Input() idCustomer: string | null = null;

  customerForm!: FormGroup;
  customer!: Customer;
  isEdit: boolean = false;
  isLoading: boolean = false;

  genders = GENDERS.list;

  constructor(
    private fb: FormBuilder,
    private customerService: CustomerService,
    private notificationService: NotificationService,
    private apiResponseHandler: ApiResponseHandlerService,
    private securityService: SecurityService
  ) {

  }

  ngOnInit(): void {
    this.initForm();

    if (this.idCustomer) {
      this.isEdit = true;

      this.customerService.getById(this.idCustomer).subscribe(
        res => {
          if (res?.data) {
            this.customer = res.data;
            this.isLoading = false;
            this.initForm()
          } else {
            this.isLoading = false;
            this.notificationService.showWarning("No se encontró el usuario.");
          }
        },
        err => {
          this.isLoading = false;
          this.apiResponseHandler.handleApiResponse(err);
        }
      );
    }
  }

  closeModal() {
    this.close.emit();
  }

  onSubmit(event: Event) {
    event.preventDefault();

    if (!this.customerForm.valid) {
      // Marcar controles como tocados si son inválidos
      Object.keys(this.customerForm.controls).forEach((controlName) => {
        const control = this.customerForm.get(controlName);
        if (control && control.invalid) control.markAsTouched();
      });
      return;
    }

    this.isLoading = true;

    if (this.isEdit) {
      const updateCommand: CustomerUpdateRequest = {
        idCustomer: this.customer.idCustomer,
        ...this.customerForm.value,
        gender: Number(this.customerForm.value.gender),
      };

      this.customerService.update(updateCommand).subscribe({
        next: () => {
          this.isLoading = false;
          this.notificationService.showSuccess("Cliente actualizado de forma exitosa");
          this.closeModal();
          this.loadCustomers.emit();
        },
        error: (err) => {
          this.isLoading = false;
          this.apiResponseHandler.handleApiResponse(err);
        }
      });

    } else {
      this.securityService.encrypt(this.customerForm.value.password).then(encryptedPassword => {
        const createCommand: CustomerCreateRequest = {
          ...this.customerForm.value,
          password: encryptedPassword,
          state: this.customerForm.value.state === true || this.customerForm.value.state === 'true',
          gender: Number(this.customerForm.value.gender),
        };

        this.customerService.create(createCommand).subscribe({
          next: () => {
            this.isLoading = false;
            this.notificationService.showSuccess("Cliente creado de forma exitosa");
            this.closeModal();
            this.loadCustomers.emit();
          },
          error: (err) => {
            this.isLoading = false;
            this.apiResponseHandler.handleApiResponse(err);
          }
        });
      });
    }
  }

  private initForm() {
    this.customerForm = this.fb.group({
      name: [this.customer?.name || '', Validators.required],
      gender: [this.customer?.gender || '', Validators.required],
      age: [this.customer?.age || '', Validators.required],
      identificationNumber: [this.customer?.identificationNumber || '', Validators.required],
      address: [this.customer?.address || '', Validators.required],
      phoneNumber: [this.customer?.phoneNumber || '', Validators.required],
      state: [this.customer?.state || false, Validators.required],
      password: ['', this.isEdit ? [] : [Validators.required]],
      repeatPassword: ['', this.isEdit ? [] : [Validators.required]],
    }, { validators: passwordMatchValidator });
  }
}
