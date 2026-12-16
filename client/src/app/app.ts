import { Component, signal, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { AppointmentsService } from '../core/services/appointments-service';
@Component({
  selector: 'app-root',
  imports: [RouterOutlet],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {
  protected readonly title = signal('Appointment Booking System');
  protected appointmentsService = inject(AppointmentsService);

  constructor() {
    this.appointmentsService.getServices().subscribe();
  }
}
