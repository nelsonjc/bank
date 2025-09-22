import { Injectable } from '@angular/core';
import { ApiService } from '../api-service/api-service';
import { map, Observable, of, tap } from 'rxjs';
import { Transaction } from '../../models/transaction/transaction.model';
import { ResultModel } from '../../result.model';
import { environment } from '../../../../environments/environment';
import { UrlApis } from '../../enums/api-url.enum';
import { TransactionUpdateRequest } from '../../models/transaction/transaction-update.request';
import { TransactionCreateRequest } from '../../models/transaction/transaction-create.request';

@Injectable({
  providedIn: 'root'
})
export class TransactionService {

  constructor(private apiService: ApiService) { }

  // Obtener todas las transacciones
  getAll(): Observable<ResultModel<Transaction[]> | null> {
    return this.apiService.getAll<ResultModel<Transaction[]>>(environment.apiBaseUrl, UrlApis.Transaction)
      .pipe(
        tap(res => {
          if (!res?.body?.success) {
          }
        }),
        map(res => res?.body ?? null)
      );
  }

  // Obtener transacción por ID
  getById(id: string): Observable<ResultModel<Transaction> | null> {
    if (!id) return of(null);

    return this.apiService.getById<ResultModel<Transaction>>(id, environment.apiBaseUrl, UrlApis.Transaction)
      .pipe(
        tap(res => {
          if (!res?.body?.success) {
          }
        }),
        map(res => res?.body ?? null)
      );
  }

  // Crear nueva transacción
  create(transaction: TransactionCreateRequest): Observable<ResultModel<string>> {
    return this.apiService.post<ResultModel<string>>(environment.apiBaseUrl, UrlApis.Transaction, transaction)
      .pipe(
        map(res => res?.body ?? { success: false, data: '', error: '' } as ResultModel<string>)
      );
  }

  // Actualizar transacción existente
  update(id: string, transaction: TransactionUpdateRequest): Observable<ResultModel<string>> {
    return this.apiService.put<ResultModel<string>>(environment.apiBaseUrl, UrlApis.Transaction, id, transaction)
      .pipe(
        map(res => res?.body ?? { success: false, data: '', error: '' } as ResultModel<string>)
      );
  }

  // Eliminar transacción
  delete(id: string): Observable<ResultModel<boolean>> {
    return this.apiService.delete<ResultModel<boolean>>(environment.apiBaseUrl, UrlApis.Transaction, id)
      .pipe(
        map(res => res?.body ?? { success: false, data: false } as ResultModel<boolean>)
      );
  }
}
