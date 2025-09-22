import { Injectable } from '@angular/core';
import { map, Observable, of, tap } from 'rxjs';
import { ResultModel } from '../../result.model';
import { ApiService } from '../api-service/api-service';
import { environment } from '../../../../environments/environment';
import { UrlApis } from '../../enums/api-url.enum';
import { Account } from '../../models/account/account.model';
import { AccountCreateRequest } from '../../models/account/acount-create.request';
import { AccountUpdateRequest } from '../../models/account/acount-update.request';

@Injectable({
  providedIn: 'root'
})
export class AccountService {

  constructor(
    private apiService: ApiService
  ) {}

  getAll(): Observable<Account[]> {
    return this.apiService.getAll<ResultModel<Account[]>>(environment.apiBaseUrl, UrlApis.Account)
      .pipe(
        tap(response => {
          if (!response?.body?.success) {
          }
        }),
        map(response => response?.body?.data ?? [])
      );
  }

  getById(id: string): Observable<Account | null> {
    if (!id) return of(null);

    return this.apiService.getById<ResultModel<Account>>(id, environment.apiBaseUrl, UrlApis.Account)
      .pipe(
        tap(response => {
          if (!response?.body?.success) {
          }
        }),
        map(response => response?.body?.data ?? null)
      );
  }

  create(request: AccountCreateRequest): Observable<ResultModel<string>> {
    return this.apiService.post<ResultModel<string>>(environment.apiBaseUrl, UrlApis.Account, request)
      .pipe(
        map(response => response?.body ?? { success: false, data: '', error: '' } as ResultModel<string>)
      );
  }

  update(id: string, request: AccountUpdateRequest): Observable<ResultModel<string>> {
    return this.apiService.put<ResultModel<string>>(environment.apiBaseUrl, UrlApis.Account, id, request)
      .pipe(
        map(response => response?.body ?? { success: false, data: '', error: '' } as ResultModel<string>)
      );
  }

  changeState(id: string, state: boolean): Observable<ResultModel<boolean>> {
    return this.apiService.changeState<ResultModel<boolean>>(environment.apiBaseUrl, UrlApis.Account, id, state)
      .pipe(
        map(response => response?.body ?? { success: false, data: false } as ResultModel<boolean>)
      );
  }

  delete(id: string): Observable<ResultModel<boolean>> {
    return this.apiService.delete<ResultModel<boolean>>(environment.apiBaseUrl, UrlApis.Account, id)
      .pipe(
        map(response => response?.body ?? { success: false, data: false } as ResultModel<boolean>)
      );
  }
}