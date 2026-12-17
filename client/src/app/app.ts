import { Component, signal, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { AppointmentsService } from '../core/services/appointments-service';
import { Nav } from '../layout/nav/nav';
import { Footer } from '../layout/footer/footer';
import { HomeTile } from '../shared/home-tile/home-tile';
@Component({
  selector: 'app-root',
  imports: [RouterOutlet, Nav, Footer, HomeTile],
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
