import { Component, inject, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { ApiService } from '../../services/api.service';
import { AuthService } from '../../services/auth.service';
import { finalize } from 'rxjs/operators';
// Added PaginationModule import
import { PaginationModule } from '../../shared/modules/pagination/pagination-module';

@Component({
  selector: 'app-department',
  standalone: true,
  // Added PaginationModule to imports
  imports: [CommonModule, FormsModule, PaginationModule],
  templateUrl: './department.html',
  styleUrls: ['./department.css']
})
export class Department implements OnInit {
  private api = inject(ApiService);
  private authService = inject(AuthService);
  private cdr = inject(ChangeDetectorRef);

  departments: any[] = [];
  totalRecords = 0;
  isLoading = true;

  // Pagination
  currentPage = 1;
  pageSize = 5;
  searchText = '';

  // Role for Access Control
  userRole: string = '';

  // Modal Variables
  isModalOpen = false;
  isEditMode = false; // Tracks if we are Adding or Editing
  
  
  currentDepartment: any = { departmentID: 0, departmentName: '' };

  ngOnInit() {
    this.userRole = this.authService.getUserRole();
    this.loadDepartments();
  }

  loadDepartments() {
    this.isLoading = true;
    this.cdr.detectChanges();

    this.api.getPaged('Department', this.currentPage, this.pageSize, this.searchText)
      .pipe(finalize(() => {
        this.isLoading = false;
        this.cdr.detectChanges();
      }))
      .subscribe({
        next: (res: any) => {
          this.departments = res.data || [];
          this.totalRecords = res.totalCount || 0;
          this.cdr.detectChanges();
        },
        error: (err: any) => console.error("Error loading departments:", err)
      });
  }

  onPageChange(page: number) {
    if (page >= 1 && page <= this.totalPages) {
      this.currentPage = page;
      this.loadDepartments();
    }
  }

  onSearch() {
    this.currentPage = 1;
    this.loadDepartments();
  }

  get totalPages() { return Math.ceil(this.totalRecords / this.pageSize); }

  // --- MODAL ACTIONS ---

  openAddModal() { 
    this.isEditMode = false;
    // Set ID to 0 so the database knows to Auto-Increment
    this.currentDepartment = { departmentID: 0, departmentName: '' };
    this.isModalOpen = true;
  }

  openEditModal(id: number) { 
    const dept = this.departments.find(d => (d.departmentID ?? d.DepartmentID) === id);
    if (dept) {
      this.isEditMode = true;
      this.currentDepartment = { 
        departmentID: dept.departmentID ?? dept.DepartmentID, 
        departmentName: dept.departmentName ?? dept.DepartmentName 
      };
      this.isModalOpen = true;
    }
  }

  closeModal() {
    this.isModalOpen = false;
    this.currentDepartment = { departmentID: 0, departmentName: '' };
  }

  saveDepartment() {
    if (!this.currentDepartment.departmentName) {
      alert("Department Name is required");
      return;
    }

    if (this.isEditMode) {
      // UPDATE
      this.api.update('Department', this.currentDepartment.departmentID, this.currentDepartment)
        .subscribe({
          next: () => {
            this.loadDepartments();
            this.closeModal();
            alert("Department updated successfully!");
          },
          error: (err: any) => {
            console.error("Error updating:", err);
            alert("Failed to update department.");
          }
        });
    } else {
      // CREATE (Backend handles ID generation)
      this.api.create('Department', this.currentDepartment)
        .subscribe({
          next: () => {
            this.loadDepartments();
            this.closeModal();
            alert("Department created successfully!");
          },
          error: (err: any) => {
            console.error("Error creating:", err);
            alert("Failed to create department.");
          }
        });
    }
  }

  onDelete(id: number) {
    if(confirm('Are you sure you want to delete this Department?')) {
      this.api.delete('Department', id).subscribe(() => this.loadDepartments());
    }
  }

  min(a: number, b: number): number { return Math.min(a, b); }
}