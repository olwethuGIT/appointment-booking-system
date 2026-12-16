import { HttpClient } from '@angular/common/http';
import { inject, Injectable, signal } from '@angular/core';
import { environment } from '../../environments/environment';
import { ServiceDto } from '../../types/serviceDto';
import { tap } from 'rxjs/internal/operators/tap';

@Injectable({
  providedIn: 'root',
})
export class AppointmentsService {
  private http = inject(HttpClient);
  private baseUrl = environment.apiUrl;

  servicesList = signal<ServiceDto[] | null>(null);

  getServices() {
    return this.http
      .get<ServiceDto[]>(`${this.baseUrl}appointment/services`)
      .pipe(tap((serviceList) => this.servicesList.set(serviceList)));
  }
}
