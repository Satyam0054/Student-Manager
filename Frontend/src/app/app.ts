import { Component, inject } from '@angular/core';
import { RouterOutlet, Router, NavigationEnd } from '@angular/router';
import { Navbar } from './components/navbar/navbar';
import { CommonModule } from '@angular/common'; 
import { filter } from 'rxjs/operators';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, Navbar, CommonModule],
  template: `
    @if (showNavbar) {
      <app-navbar></app-navbar>
    }

    <main class="main-content">
      <router-outlet></router-outlet>
    </main>
  `,
  styles: [`
    .main-content { font-family: 'Arial', sans-serif; }
  `]
})
export class App {
  private router = inject(Router);
  showNavbar = false;

  constructor() {
    // Listen to route changes
    this.router.events.pipe(
      filter(event => event instanceof NavigationEnd)
    ).subscribe((event: any) => {
      // Hide Navbar on Login and Register pages
      const hiddenRoutes = ['/login', '/register', '/'];
      this.showNavbar = !hiddenRoutes.includes(event.urlAfterRedirects);
    });
  }
}