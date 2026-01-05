import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ApiService } from '../../services/api.service';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './home.html',
  styleUrls: ['./home.css']
})
export class HomeComponent implements OnInit {
  // Modern dependency injection using functional syntax
  private api = inject(ApiService);
  private auth = inject(AuthService);
  
  // Reactive signal to store dashboard statistics
  stats = signal({ 
    totalStudents: 0, 
    totalCourses: 0, 
    totalFaculties: 0, 
    totalDepartments: 0 
  });
  
  // Signal to control the loading spinner visibility
  isLoading = signal(true);
  userRole: string = '';

  ngOnInit() {
    // Retrieve the logged-in user's role from Auth Service
    this.userRole = this.auth.getUserRole();

    // Logic to only fetch stats for Faculty/Admin, hiding them for Students
    if (this.userRole !== 'Student') {
      this.fetchDashboardStats();
    } else {
      // Immediately stop loading if user is a Student (no stats to fetch)
      this.isLoading.set(false);
    }
  }

  fetchDashboardStats() {
    this.api.getDashboardStats().subscribe({
      next: (res: any) => {
        this.stats.set(res); // Update signal with fresh data from backend
        this.isLoading.set(false);
      },
      error: (err) => {
        console.error('Failed to load dashboard stats', err);
        this.isLoading.set(false); // Ensure spinner stops even on error
      }
    });
  }
}