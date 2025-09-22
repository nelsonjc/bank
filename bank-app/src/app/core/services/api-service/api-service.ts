import { HttpClient, HttpResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { UrlApis } from '../../enums/api-url.enum';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class ApiService {

  constructor(
    private httpClient: HttpClient,
  ) { }

  getAll<Entity>(baseUrl: string, urlApi: UrlApis): Observable<HttpResponse<Entity>> {
    return this.httpClient.get<Entity>(`${baseUrl}${urlApi}`, {
      observe: 'response'
    });
  }

  getById<Entity>(id: string, baseUrl: string, urlApi: UrlApis): Observable<HttpResponse<Entity>> {
    return this.httpClient.get<Entity>(`${baseUrl}${urlApi}/${id}`, {
      observe: 'response',
    });
  }

  getByRouteParams<Entity>(params: any[], baseUrl: string, urlApi: UrlApis): Observable<HttpResponse<Entity>> {
    let url: string = `${baseUrl}${urlApi}`;
    params.map(p => url = `${url}/${p}`);
    return this.httpClient.get<Entity>(url, {
      observe: 'response',
    });
  }

  getByParams<Entity>(params: { key: string, value: any }[], baseUrl: string, urlApi: UrlApis): Observable<HttpResponse<Entity>> {
    let url: string = `${baseUrl}${urlApi}`;
    params.map((p, i) => i === 0 ? url = `${url}?${p.key}=${p.value}` : url = `${url}&${p.key}=${p.value}`);
    return this.httpClient.get<Entity>(url, {
      observe: 'response',
    });
  }

  getByParamsToUrl<Entity>(objParam: any, baseUrl: string, urlApi: UrlApis): Observable<HttpResponse<Entity>> {
    let url: string = `${baseUrl}${urlApi}`;
    let params = this.convertToParams(objParam);
    params.map((p, i) => i === 0 ? url = `${url}?${p.key}=${p.value}` : url = `${url}&${p.key}=${p.value}`);
    return this.httpClient.get<Entity>(url, {
      observe: 'response',
    });
  }

  getByUrl<Entity>(url: string): Observable<HttpResponse<Entity>> {
    return this.httpClient.get<Entity>(url, {
      observe: 'response',
    });
  }

  post<Entity>(baseUrl: string, urlApi: UrlApis, body: any): Observable<HttpResponse<Entity>> {
    return this.httpClient.post<Entity>(`${baseUrl}${urlApi}`, body, {
      observe: 'response',
    });
  }

  put<Entity>(baseUrl: string, urlApi: UrlApis, id: string, body: any): Observable<HttpResponse<Entity>> {
    const url = `${baseUrl}${urlApi}/${id}`;

    return this.httpClient.put<Entity>(url, body, {
      observe: 'response'
    });
  }

  changeState<Entity>(baseUrl: string, urlApi: UrlApis, id: string, state: boolean): Observable<HttpResponse<Entity>> {
    // Construir la URL: baseUrl + urlApi + /id/state
    const url: string = `${baseUrl}${urlApi}/${id}/state`;

    return this.httpClient.patch<Entity>(url, state, {
      observe: 'response',
      headers: { 'Content-Type': 'application/json' }
    });
  }

  delete<Entity>(baseUrl: string, urlApi: UrlApis, id: string): Observable<HttpResponse<Entity>> {
    const url = `${baseUrl}${urlApi}/${id}`;

    return this.httpClient.delete<Entity>(url, {
      observe: 'response',
    });
  }

  downloadByParams(params: { key: string, value: any }[], baseUrl: string, urlApi: UrlApis): Observable<HttpResponse<Blob>> {
    let url: string = `${baseUrl}${urlApi}`;

    // Construcción de la URL con parámetros
    params.map((p, i) =>
      i === 0 ? (url = `${url}?${p.key}=${p.value}`) : (url = `${url}&${p.key}=${p.value}`)
    );

    // Llamada HTTP con configuración para descargar un archivo
    return this.httpClient.get<Blob>(url, {
      observe: 'response', // Observa toda la respuesta (necesario para obtener headers y cuerpo)
      responseType: 'blob' as 'json', // Importante: especifica que la respuesta es un Blob
    });
  }

  private convertToParams<T extends Record<string, any>>(obj: T): { key: string; value: any }[] {
    return Object.entries(obj).map(([key, value]) => ({
      key,
      value,
    }));
  }

}
