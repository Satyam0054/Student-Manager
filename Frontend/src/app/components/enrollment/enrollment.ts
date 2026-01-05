import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../services/api.service';
import { AuthService } from '../../services/auth.service';
import { PaginationModule } from '../../shared/modules/pagination/pagination-module';

@Component({
  selector: 'app-enrollment',
  standalone: true,
  imports: [CommonModule, FormsModule, PaginationModule],
  templateUrl: './enrollment.html',
  styleUrls: ['./enrollment.css']
})
export class EnrollmentComponent implements OnInit {
  
  // Inject dependencies using modern functional syntax
  private api = inject(ApiService);
  private authService = inject(AuthService);

  // Signals for reactive state: 'all' holds raw data, 'displayed' holds paginated view
  allEnrollments = signal<any[]>([]);
  displayedEnrollments = signal<any[]>([]);

  userRole: string = '';
  currentUserId: number = 0;
  isLoading = signal<boolean>(true);
  
  currentPage = 1;
  pageSize = 5;
  totalRecords = 0;
  searchText = '';

  ngOnInit() {
    // Retrieve user context from Auth service to determine data access
    this.userRole = this.authService.getUserRole();
    this.currentUserId = +this.authService.getUserId();
    this.loadEnrollments();
  }

  loadEnrollments() {
    this.isLoading.set(true);
    
    let requestObservable;
    const role = this.userRole.toLowerCase();

    // Determine which API endpoint to call based on User Role
    if (role === 'student') {
      // Students see only their personal enrollments
      requestObservable = this.api.getStudentEnrollments(this.currentUserId);
      
    } else if (role === 'faculty') {
      // Faculty see all students enrolled in courses they teach
      requestObservable = this.api.getFacultyEnrollments(this.currentUserId);
      
    } else {
      // Fallback/Admin sees global enrollment list
      requestObservable = this.api.getAll('Enrollment');
    }

    requestObservable.subscribe({
      next: (res: any) => {
        const data = Array.isArray(res) ? res : (res.data || []);
        this.allEnrollments.set(data);
        // Apply initial filtering/pagination once data is loaded
        this.applyFilters();
        this.isLoading.set(false);
      },
      error: (err) => {
        console.error('Error loading enrollments', err);
        this.isLoading.set(false);
      }
    });
  }

  // Handles Client-Side filtering and Pagination
  applyFilters() {
    let temp = this.allEnrollments();

    // Filter data if search text is present
    if (this.searchText.trim()) {
      const lowerSearch = this.searchText.toLowerCase();
      temp = temp.filter(item => 
        (item.courseName?.toLowerCase().includes(lowerSearch)) ||
        (item.studentName?.toLowerCase().includes(lowerSearch)) ||
        (item.enrollmentStatus?.toLowerCase().includes(lowerSearch))
      );
    }

    this.totalRecords = temp.length;

    // Calculate slice indices for client-side pagination
    const startIndex = (this.currentPage - 1) * this.pageSize;
    const endIndex = startIndex + this.pageSize;
    
    // Update the UI signal with the specific slice of data
    this.displayedEnrollments.set(temp.slice(startIndex, endIndex));
  }

  onSearch() {
    this.currentPage = 1; // Reset to first page on new search
    this.applyFilters();
  }

  onPageChange(newPage: number) {
    this.currentPage = newPage;
    this.applyFilters(); // Re-slice array for new page
  }

  unenroll(id: number) {
    if(confirm('Are you sure you want to unenroll from this course?')) {
      this.api.deleteEnrollment(id).subscribe({
        next: () => {
          alert('Unenrolled successfully');
          this.loadEnrollments(); // Refresh list to reflect removal
        },
        error: (err) => alert('Failed to unenroll')
      });
    }
  }

  get totalPages() {
    return Math.ceil(this.totalRecords / this.pageSize);
  }
}