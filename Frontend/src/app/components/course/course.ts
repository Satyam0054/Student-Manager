import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../services/api.service';
import { AuthService } from '../../services/auth.service';
import { PaginationModule } from '../../shared/modules/pagination/pagination-module';

export interface CourseModel {
  courseID: number;
  courseCode: number;
  courseName: string;
  facultyID: number;
  facultyName?: string;
}

@Component({
  selector: 'app-course',
  standalone: true,
  imports: [CommonModule, FormsModule, PaginationModule],
  templateUrl: './course.html',
  styleUrls: ['./course.css'] 
})
export class Course implements OnInit {
  
  // Dependency Injection using the modern inject() syntax
  private api = inject(ApiService);
  private authService = inject(AuthService);

  // Signals for reactive state management 
  courses = signal<CourseModel[]>([]);
  faculties = signal<any[]>([]); 
  
  
  enrolledCourseIds = signal<Set<number>>(new Set<number>());

  isLoading = signal<boolean>(true);

  userRole: string = '';
  currentUserId: number = 0; 

  currentPage = 1;
  pageSize = 5;
  totalRecords = 0;
  searchText = '';

  isModalOpen = false;
  isEditMode = false;
  modalTitle = 'Add Course';
  
  currentCourse: CourseModel = {
    courseID: 0,
    courseCode: 0,
    courseName: '',
    facultyID: 0
  };

  ngOnInit() {
    this.userRole = this.authService.getUserRole();
    this.currentUserId = +this.authService.getUserId(); 

    this.loadFaculties(); 
    this.loadCourses();

    //  Only fetch enrollments if the user is a Student
    if (this.userRole === 'Student') {
      this.loadStudentEnrollments();
    }
  }

  loadFaculties() {
    this.api.getAll('Faculty').subscribe({
      next: (res: any) => {
        const data = Array.isArray(res) ? res : res.data;
        this.faculties.set(data || []);
      },
      error: (err) => console.error(err)
    });
  }

  loadCourses() {
    this.isLoading.set(true);
    // Calls generic pagination endpoint with search & page params
    this.api.getPaged('Course', this.currentPage, this.pageSize, this.searchText)
      .subscribe({
        next: (res: any) => {
          this.courses.set(res.items || res.data || []); 
          this.totalRecords = res.totalCount || 0;
          this.isLoading.set(false);
        },
        error: (err) => {
          // Handle 404 by resetting the list instead of crashing
          if (err.status === 404) {
            this.courses.set([]);
            this.totalRecords = 0;
          } else {
            console.error(err);
          }
          this.isLoading.set(false);
        }
      });
  }

  loadStudentEnrollments() {
    this.api.getStudentEnrollments(this.currentUserId).subscribe({
      next: (res: any) => {
        // Convert array to Set for fast "has()" checks in the UI
        const ids = new Set<number>(res.map((e: any) => e.courseID));
        this.enrolledCourseIds.set(ids);
      },
      error: (err) => console.error('Error loading enrollments', err)
    });
  }

  onSearch() {
    this.currentPage = 1; // Reset to page 1 when search term changes
    this.loadCourses();
  }

  onPageChange(newPage: number) {
    if (newPage >= 1 && newPage <= this.totalPages) {
      this.currentPage = newPage;
      this.loadCourses();
    }
  }

  // --- ENROLLMENT LOGIC ---
  enroll(courseId: number) {
    if (!confirm('Do you want to enroll in this course?')) return;

    const enrollmentData = {
      StudentID: this.currentUserId,
      CourseID: courseId,
      EnrollmentStatus: 'Active',
      DateOfEnrollment: new Date().toISOString()
    };

    this.api.enrollStudent(enrollmentData).subscribe({
      next: () => {
        alert('Enrolled Successfully!');
        // Optimistic UI update: Disable button immediately without API reload
        const currentSet = new Set(this.enrolledCourseIds());
        currentSet.add(courseId);
        this.enrolledCourseIds.set(currentSet);
      },
      error: (err) => {
        console.error(err);
        alert('Failed to enroll.');
      }
    });
  }

  // --- CRUD ACTIONS ---

  deleteCourse(id: number) {
    if(confirm(`Are you sure you want to delete Course ID: ${id}?`)) {
      this.api.delete('Course', id).subscribe(() => this.loadCourses());
    }
  }

  openAddModal() {
    this.isEditMode = false;
    this.modalTitle = 'Add New Course';
    // Reset form model for fresh entry
    this.currentCourse = { courseID: 0, courseCode: 0, courseName: '', facultyID: 0 };
    this.isModalOpen = true;
  }

  openEditModal(course: CourseModel) {
    this.isEditMode = true;
    this.modalTitle = 'Edit Course';
    // Create a copy of the object to avoid mutating the table data directly
    this.currentCourse = { ...course };
    this.isModalOpen = true;
  }

  closeModal() {
    this.isModalOpen = false;
  }

  saveCourse() {
    // Basic validation before API call
    if (!this.currentCourse.courseName || !this.currentCourse.courseCode || 
        !this.currentCourse.facultyID) {
      alert('Please fill in Course Name, Code, and Select a Faculty.');
      return;
    }

    if (this.isEditMode) {
      this.api.update('Course', this.currentCourse.courseID, this.currentCourse)
        .subscribe({
          next: () => {
            this.closeModal();
            this.loadCourses();
          },
          error: () => alert('Update Failed')
        });
    } else {
      this.api.create('Course', this.currentCourse)
        .subscribe({
          next: () => {
            this.closeModal();
            this.loadCourses();
          },
          error: () => alert('Create Failed')
        });
    }
  }

  get totalPages() { return Math.ceil(this.totalRecords / this.pageSize); }
}