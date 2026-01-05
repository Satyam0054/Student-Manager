import { Component, signal, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../services/api.service';
import { AuthService } from '../../services/auth.service';
import { PaginationModule } from '../../shared/modules/pagination/pagination-module';

interface FacultyData {
  facultyID: number;
  name: string;
  email: string;
  phoneNumber: string;
  designation: string;
  dateOfJoining: string;
  address: string;
  departmentID: number;
  departmentName?: string;
}

@Component({
  selector: 'app-faculty',
  standalone: true,
  imports: [CommonModule, FormsModule, PaginationModule],
  templateUrl: './faculty.html',
  styleUrls: ['./faculty.css']
})
export class Faculty implements OnInit {
  // Inject services using modern functional syntax
  private apiService = inject(ApiService);
  private authService = inject(AuthService);
  
  // Reactive signals for state management
  allFaculties = signal<FacultyData[]>([]); // Stores raw data from API
  faculties = signal<FacultyData[]>([]);    // Stores currently displayed page data
  departments = signal<any[]>([]);
  isLoading = signal<boolean>(false);
  
  isModalOpen = false;
  isEditMode = false;
  modalTitle = '';
  searchText = '';
  
  // Pagination State
  currentPage = 1;
  pageSize = 10;
  totalRecords = 0;
  totalPages = 0;
  
  userRole = '';

  // Initial empty object for form binding
  currentFaculty: FacultyData = {
    facultyID: 0,
    name: '',
    email: '',
    phoneNumber: '',
    designation: '',
    dateOfJoining: new Date().toISOString(),
    address: '',
    departmentID: 0,
    departmentName: ''
  };

  ngOnInit() {
    // Get user role to determine edit permissions
    const rawRole = this.authService.getUserRole();
    this.userRole = rawRole ? rawRole.toLowerCase().trim() : '';
    
    this.loadFaculties();
    this.loadDepartments();
  }

  // Helper to check if user has write access
  canModify(): boolean {
    return this.userRole === 'faculty';
  }

  loadFaculties() {
    this.isLoading.set(true);
    
    // Fetch all records; currently using Client-side pagination logic
    this.apiService.getFaculties(this.currentPage, this.pageSize, this.searchText).subscribe({
      next: (response: any) => {
        const data = response.data || response;
        this.allFaculties.set(data);
        this.applyPagination(); // Update displayed slice
        this.isLoading.set(false);
      },
      error: (err: any) => {
        console.error('Error loading faculties:', err);
        this.isLoading.set(false);
      }
    });
  }

  // Client-side filtering and slicing
  applyPagination() {
    let filtered = this.allFaculties();
    
    // Apply search filter if text exists
    if (this.searchText) {
      const search = this.searchText.toLowerCase();
      filtered = filtered.filter(f => 
        f.name.toLowerCase().includes(search) ||
        f.email.toLowerCase().includes(search) ||
        f.designation.toLowerCase().includes(search) ||
        f.departmentName?.toLowerCase().includes(search)
      );
    }

    this.totalRecords = filtered.length;
    this.totalPages = Math.ceil(this.totalRecords / this.pageSize);

    // Calculate slice indices
    const start = (this.currentPage - 1) * this.pageSize;
    const end = start + this.pageSize;
    this.faculties.set(filtered.slice(start, end));
  }

  loadDepartments() {
    this.apiService.getAll('Department').subscribe({
      next: (response: any) => {
        this.departments.set(response.data || response);
      },
      error: (err: any) => console.error('Error loading departments:', err)
    });
  }

  onSearch() {
    this.currentPage = 1; // Reset to page 1 on search
    this.applyPagination();
  }

  onPageChange(page: number) {
    if (page >= 1 && page <= this.totalPages) {
      this.currentPage = page;
      this.applyPagination();
    }
  }

  openAddModal() {
    if (!this.canModify()) {
      alert('Access Denied. Only Faculty members can add records.');
      return;
    }
    this.isEditMode = false;
    this.modalTitle = 'Add New Faculty';
    
    // Reset form with ID 0 for auto-increment
    this.currentFaculty = {
      facultyID: 0,
      name: '',
      email: '',
      phoneNumber: '',
      designation: '',
      dateOfJoining: new Date().toISOString().split('T')[0],
      address: '',
      departmentID: 0,
      departmentName: ''
    };
    this.isModalOpen = true;
  }

  openEditModal(faculty: FacultyData) {
    if (!this.canModify()) {
      alert('Access Denied. Only Faculty members can edit records.');
      return;
    }
    this.isEditMode = true;
    this.modalTitle = 'Edit Faculty';
    // Clone object and format date for input field
    this.currentFaculty = { 
      ...faculty,
      dateOfJoining: faculty.dateOfJoining.split('T')[0]
    };
    this.isModalOpen = true;
  }

  saveFaculty() {
    if (!this.canModify()) return;

    if (!this.currentFaculty.name || !this.currentFaculty.email || 
        !this.currentFaculty.departmentID) {
      alert('Please fill Name, Email, and Department.');
      return;
    }

    const facultyData = {
      ...this.currentFaculty,
      dateOfJoining: new Date(this.currentFaculty.dateOfJoining).toISOString()
    };

    if (this.isEditMode) {
      this.apiService.updateFaculty(facultyData.facultyID, facultyData).subscribe({
        next: () => {
          this.loadFaculties();
          this.closeModal();
          alert('Faculty updated successfully!');
        },
        error: (err: any) => {
          console.error('Error updating faculty:', err);
          alert('Error updating faculty');
        }
      });
    } else {
      // Create new record (ID 0)
      this.apiService.addFaculty(facultyData).subscribe({
        next: () => {
          this.loadFaculties();
          this.closeModal();
          alert('Faculty added successfully!');
        },
        error: (err: any) => {
          console.error('Error adding faculty:', err);
          alert('Error adding faculty');
        }
      });
    }
  }

  deleteFaculty(id: number) {
    if (!this.canModify()) return;

    if (confirm('Are you sure you want to delete this faculty member?')) {
      this.apiService.deleteFaculty(id).subscribe({
        next: () => {
          this.loadFaculties();
          alert('Faculty deleted successfully!');
        },
        error: (err: any) => {
          console.error('Error deleting faculty:', err);
          alert('Error deleting faculty');
        }
      });
    }
  }

  closeModal() {
    this.isModalOpen = false;
  }

  getEndRecord(): number {
    return Math.min(this.currentPage * this.pageSize, this.totalRecords);
  }
}