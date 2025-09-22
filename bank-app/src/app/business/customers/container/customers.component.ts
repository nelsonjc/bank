import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { Customer } from '../../../core/models/customer/customer.model';
import { CustomerService } from '../../../core/services/customer/customer.service';
import { ResultModel } from '../../../core/result.model';
import { ApiResponseHandlerService } from '../../../core/services/api-service/api-response-handler.service';
import { CustomerFormComponent } from "../components/customer-form/customer-form.component";
import { NotificationService } from '../../../core/services/notification/notification.service';

@Component({
  selector: 'app-customers',
  imports: [CommonModule, FormsModule, CustomerFormComponent],
  templateUrl: './customers.component.html',
  styleUrl: './customers.component.scss'
})
export class CustomersComponent implements OnInit {
  isLoading: boolean = false;
  showCustomerForm: boolean = false;
  searchText: string = '';
  customers: Customer[] = [];
  idCustomerEdit: string | null = null;

  constructor(
    private customerService: CustomerService,
    private apiResponseHandler: ApiResponseHandlerService,
    private notificationService: NotificationService
  ) {

  }

  ngOnInit(): void {
    this.isLoading = true;
    this.loadCustomers();
  }

  filteredClientes(): Customer[] {
    if (!this.searchText) return this.customers;
    const term = this.searchText.toLowerCase();
    return this.customers.filter(c =>
      c.name.toLowerCase().includes(term) ||
      c.identificationNumber.includes(term) ||
      c.address.toLowerCase().includes(term)
    );
  }

  openNewCustomer() {
    this.showCustomerForm = true;
  }

  closeNewCustomer() {
    this.showCustomerForm = false;
    this.idCustomerEdit = null;
  }

  toggleChangeState(customer: any) {
    this.notificationService.showConfirm(
      `¿Estás seguro de que quieres ${customer.state ? 'inactivar' : 'activar'} el Cliente: '${customer.name}'?`
    ).then((result) => {
      if (result) {
        this.customerService.changeState(customer.idCustomer, !customer.state).subscribe({
          next: (response) => {
            if (response.success) {
              this.loadCustomers();
              this.notificationService.showSuccess(`El cliente: '${customer.name}' ha sido ${customer.state ? 'desactivado' : 'activado'}`);
            }
            else {
              this.apiResponseHandler.handleApiResponse(response.error);
            }
          },
          error: (error) => {
            this.apiResponseHandler.handleApiResponse(error);
          }
        });
      }
    });
  }

  deleteCustomer(customer: any) {
    this.notificationService.showConfirm(
      `¿Estás seguro de que quieres eliminar el Cliente: '${customer.name}'?`
    ).then((result) => {
      if (result) {
        this.customerService.delete(customer.idCustomer).subscribe({
          next: (response) => {
            if (response.success) {
              this.loadCustomers();
              this.notificationService.showSuccess(`El cliente: '${customer.name}' ha sido eliminado`);
            }
            else {
              this.apiResponseHandler.handleApiResponse(response.error);
            }
          },
          error: (error) => {
            this.apiResponseHandler.handleApiResponse(error);
          }
        });
      }
    });
  }

  editCustomer(customer: any) {
    this.idCustomerEdit = customer.idCustomer;
    this.showCustomerForm = true;
  }

  loadCustomers() {
    this.customerService.getAll().subscribe(
      (response: ResultModel<Customer[]> | null) => {
        if (response && response.data) {
          this.customers = response.data;
          this.isLoading = false;
        } else {
          this.customers = [];
          this.isLoading = false;
        }
      },
      (error) => {
        this.isLoading = false;
        this.apiResponseHandler.handleApiResponse(error);
      }
    );
  }
}

