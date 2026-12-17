import { HttpClient } from '@angular/common/http';
import { inject, Injectable, signal } from '@angular/core';
import { environment } from '../../environments/environment';
import { ServiceDto } from '../../types/serviceDto';
import { tap } from 'rxjs/internal/operators/tap';
import { BranchDto } from '../../types/branchDto';

@Injectable({
  providedIn: 'root',
})
export class AppointmentsService {
  private http = inject(HttpClient);
  private baseUrl = environment.apiUrl;

  services = signal<ServiceDto[] | null>(null);
  branches = signal<BranchDto[] | null>(null);

  getServices() {
    return this.http
      .get<ServiceDto[]>(`${this.baseUrl}appointment/services`)
      .pipe(tap((serviceList) => this.services.set(serviceList)));
  }

  getBranches() {
    return this.http
      .get<BranchDto[]>(`${this.baseUrl}appointment/branches`)
      .pipe(tap((branchList) => this.branches.set(branchList)));
  }
}
