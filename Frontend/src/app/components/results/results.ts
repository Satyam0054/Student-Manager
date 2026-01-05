import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../services/api.service';
import { AuthService } from '../../services/auth.service';
import { PaginationModule } from '../../shared/modules/pagination/pagination-module';

// Define the shape of our Result Model
interface ResultModel {
  resultID: number;
  enrollmentID: number;
  marks: number | null;
  studentName?: string;
  courseName?: string;
}

@Component({
  selector: 'app-results',
  standalone: true,
  imports: [CommonModule, FormsModule, PaginationModule],
  templateUrl: './results.html',
  styleUrls: ['./results.css']
})
export class ResultsComponent implements OnInit {
  
  private api = inject(ApiService);
  private authService = inject(AuthService);

  // --- Data Signals ---
  allResults = signal<ResultModel[]>([]);       // Holds all fetched data
  displayedResults = signal<ResultModel[]>([]); // Holds data for current page
  
  // Dropdown options for Faculty (List of students they can grade)
  enrollmentOptions = signal<any[]>([]); 

  userRole: string = '';
  currentUserId: number = 0;
  isLoading = signal<boolean>(true);

  // --- Pagination & Search ---
  currentPage = 1;
  pageSize = 5;
  totalRecords = 0;
  searchText = '';

  // --- Modal State ---
  isModalOpen = false;
  isEditMode = false;
  modalTitle = 'Add Result';
  
  currentResult: ResultModel = {
    resultID: 0,
    enrollmentID: 0,
    marks: null
  };

  ngOnInit() {
    this.userRole = this.authService.getUserRole();
    this.currentUserId = +this.authService.getUserId();
    
    // 1. Load the Results List
    this.loadResults();

    // 2. If Faculty, load the list of students they can grade (for the dropdown)
    if (this.userRole.toLowerCase() === 'faculty') {
      this.loadEnrollmentOptions();
    }
  }

  // --- DATA LOADING ---

  loadResults() {
    this.isLoading.set(true);
    let requestObservable;

    const role = this.userRole.toLowerCase();

    if (role === 'student') {
      requestObservable = this.api.getStudentResults(this.currentUserId);
    } else if (role === 'faculty') {
      requestObservable = this.api.getFacultyResults(this.currentUserId);
    } else {
      // Admin fallback
      requestObservable = this.api.getAll('Result');
    }

    requestObservable.subscribe({
      next: (res: any) => {
        const data = Array.isArray(res) ? res : (res.data || []);
        this.allResults.set(data);
        this.applyFilters(); // Trigger pagination/search
        this.isLoading.set(false);
      },
      error: (err) => {
        console.error('Error loading results', err);
        this.isLoading.set(false);
      }
    });
  }

  loadEnrollmentOptions() {
    // Fetches the students enrolled in this faculty's courses
    this.api.getFacultyEnrollments(this.currentUserId).subscribe({
      next: (res: any) => {
        const data = Array.isArray(res) ? res : (res.data || []);
        this.enrollmentOptions.set(data);
      },
      error: (err) => console.error('Error loading enrollments for dropdown', err)
    });
  }

  // --- FILTERING & PAGINATION ---

  applyFilters() {
    let temp = this.allResults();

    // 1. Search Logic
    if (this.searchText.trim()) {
      const lowerSearch = this.searchText.toLowerCase();
      temp = temp.filter(item => 
        (item.studentName?.toLowerCase().includes(lowerSearch)) ||
        (item.courseName?.toLowerCase().includes(lowerSearch))
      );
    }

    this.totalRecords = temp.length;

    // 2. Pagination Logic
    const startIndex = (this.currentPage - 1) * this.pageSize;
    const endIndex = startIndex + this.pageSize;
    
    this.displayedResults.set(temp.slice(startIndex, endIndex));
  }

  onSearch() {
    this.currentPage = 1;
    this.applyFilters();
  }

  onPageChange(newPage: number) {
    this.currentPage = newPage;
    this.applyFilters();
  }

  // --- CRUD ACTIONS (Faculty Only) ---

  openAddModal() {
    this.isEditMode = false;
    this.modalTitle = 'Add New Result';
    this.currentResult = { resultID: 0, enrollmentID: 0, marks: null };
    this.isModalOpen = true;
  }

  openEditModal(item: ResultModel) {
    this.isEditMode = true;
    this.modalTitle = 'Edit Result';
    // Clone the object to avoid live editing in the table
    this.currentResult = { ...item };
    this.isModalOpen = true;
  }

  closeModal() {
    this.isModalOpen = false;
  }

  saveResult() {
    if (this.currentResult.enrollmentID === 0 || this.currentResult.marks === null) {
      alert('Please select a student and enter marks.');
      return;
    }

    if (this.isEditMode) {
      this.api.updateResult(this.currentResult).subscribe({
        next: () => {
          alert('Result updated successfully');
          this.closeModal();
          this.loadResults();
        },
        error: () => alert('Failed to update result')
      });
    } else {
      this.api.addResult(this.currentResult).subscribe({
        next: () => {
          alert('Result added successfully');
          this.closeModal();
          this.loadResults();
        },
        error: () => alert('Failed to add result')
      });
    }
  }

  deleteResult(id: number) {
    if (confirm('Are you sure you want to delete this result?')) {
      this.api.deleteResult(id).subscribe({
        next: () => this.loadResults(),
        error: () => alert('Failed to delete result')
      });
    }
  }

  get totalPages() { return Math.ceil(this.totalRecords / this.pageSize); }
}