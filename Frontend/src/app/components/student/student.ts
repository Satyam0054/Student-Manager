import { Component, inject, OnInit, ChangeDetectorRef } from '@angular/core'; 
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ApiService } from '../../services/api.service';
import { AuthService } from '../../services/auth.service';
import { finalize } from 'rxjs/operators';

// NEW: Import the module we created
// (Adjust the path '../../shared/...' if your folder structure is different)
import { PaginationModule } from '../../shared/modules/pagination/pagination-module'
@Component({
  selector: 'app-student',
  standalone: true,
  // NEW: Add PaginationModule to imports
  imports: [CommonModule, FormsModule, PaginationModule],
  templateUrl: './student.html',
  styleUrls: ['./student.css']
})
export class Student implements OnInit {
  private api = inject(ApiService);
  private router = inject(Router);
  private authService = inject(AuthService);
  private cdr = inject(ChangeDetectorRef); 

  students: any[] = [];
  totalRecords = 0;
  isLoading = false; 

  currentPage = 1;
  pageSize = 5; 
  searchText = '';
  
  userRole: string = '';

  ngOnInit() {
    this.userRole = this.authService.getUserRole();
    this.loadStudents();
  }

  loadStudents() {
    this.isLoading = true;
    this.cdr.detectChanges(); 

    this.api.getPaged('Student', this.currentPage, this.pageSize, this.searchText)
      .pipe(
        finalize(() => {
          this.isLoading = false;
          this.cdr.detectChanges(); 
        })
      )
      .subscribe({
        next: (res: any) => {
          this.students = res.data || [];
          this.totalRecords = res.totalCount || 0;
          this.cdr.detectChanges();
        },
        error: (err: any) => {
          console.error("Error:", err);
          this.isLoading = false;
          this.cdr.detectChanges(); 
        }
      });
  }

  // UPDATED: The validation logic is now inside the child component.
  // We just trust the event that comes out.
  onPageChange(page: number) {
    this.currentPage = page;
    this.loadStudents(); 
  }

  onSearch() {
    this.currentPage = 1; 
    this.loadStudents();
  }

  openAddPage() { this.router.navigate(['/student/add']); }
  
  onEdit(s: any) { 
    this.router.navigate(['/student/edit', s.studentID || s.StudentID]); 
  }
  
  onDelete(id: number) {
    if(confirm('Delete?')) {
      this.api.delete('Student', id).subscribe(() => this.loadStudents());
    }
  }
}