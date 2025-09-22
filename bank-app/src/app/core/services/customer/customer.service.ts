import { Injectable } from '@angular/core';
import { map, Observable, of, tap } from 'rxjs';
import { ResultModel } from '../../result.model';
import { Customer } from '../../models/customer/customer.model';
import { ApiService } from '../api-service/api-service';
import { environment } from '../../../../environments/environment';
import { UrlApis } from '../../enums/api-url.enum';
import { CustomerCreateRequest } from '../../models/customer/customer-create.request';
import { CustomerUpdateRequest } from '../../models/customer/customer-updaterequest';

@Injectable({
  providedIn: 'root'
})
export class CustomerService {

  constructor(
    private apiService: ApiService
  ) { }


  getAll(): Observable<ResultModel<Customer[]> | null> {
    return this.apiService.getAll<ResultModel<Customer[]>>(environment.apiBaseUrl, UrlApis.Customer)
      .pipe(
        tap(response => {
          // Verifica si la respuesta fue exitosa
          if (response?.body?.success) {
          } else {
          }
        }),
        map(response => response?.body ?? null) // Retorna el body o null si no existe
      );
  }

  getById(id: string): Observable<ResultModel<Customer> | null> {
    if (id != null && id != '') {
      // Retorna la llamada a la API como un observable
      return this.apiService.getById<ResultModel<Customer>>(id, environment.apiBaseUrl, UrlApis.Customer)
        .pipe(
          tap(response => {
            // Verifica si la respuesta fue exitosa
            if (response?.body?.success) {
            } else {
            }
          }),
          map(response => response?.body ?? null) // Retorna el body o null si no existe
        );
    }
    else {
      return of(null);
    }
  }

  create(request: CustomerCreateRequest): Observable<ResultModel<string>> {
    return this.apiService.post<ResultModel<string>>(environment.apiBaseUrl, UrlApis.Customer, request)
      .pipe(
        map(response => response?.body ?? { success: false, data: '', error: '' } as ResultModel<string>)
      );
  }

  update(request: CustomerUpdateRequest): Observable<ResultModel<string>> {
    return this.apiService.put<ResultModel<string>>(environment.apiBaseUrl, UrlApis.Customer, request.idCustomer, request)
      .pipe(
        map(response => response?.body ?? { success: false, data: '', error: '' } as ResultModel<string>)
      );
  }

  changeState(isCustomer: string, state: boolean): Observable<ResultModel<boolean>> {
    return this.apiService
      .changeState<ResultModel<boolean>>(environment.apiBaseUrl, UrlApis.Customer, isCustomer, state)
      .pipe(
        map(response => {
          return response?.body ?? { success: false, data: false } as ResultModel<boolean>;
        })
      );
  }

  delete(id: string): Observable<ResultModel<boolean>> {
    return this.apiService
      .delete<ResultModel<boolean>>(environment.apiBaseUrl, UrlApis.Customer, id)
      .pipe(
        map(response => response?.body ?? { success: false, data: false } as ResultModel<boolean>)
      );
  }
}
