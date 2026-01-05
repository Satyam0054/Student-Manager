import { Component, inject, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { ApiService } from '../../services/api.service';

@Component({
  selector: 'app-student-form',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './student-form.html',
  styleUrls: ['./student-form.css']
})
export class StudentForm implements OnInit {
  private api: ApiService = inject(ApiService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  private cdr: ChangeDetectorRef = inject(ChangeDetectorRef);

  isEditMode = false;
  studentId: number | null = null;
  departments: any[] = [];

  student: any = {
    studentID: 0, // Default to 0. The backend will ignore this and generate a new ID.
    name: '',
    email: '',
    contactDetails: '',
    dateOfBirth: '',
    address: '',
    semester: 1,
    departmentID: null
  };

  ngOnInit() {
    this.loadDepartments();

    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEditMode = true;
      this.studentId = +id;
      this.loadStudentData(this.studentId);
    }
  }

  loadDepartments() {
    // FIX: Using .getAll() as confirmed previously
    this.api.getAll('Department').subscribe({
      next: (data: any) => {
        this.departments = data;
      },
      error: (err: any) => console.error('Error fetching departments:', err)
    });
  }

  loadStudentData(id: number) {
    this.api.getById('Student', id).subscribe({
      next: (data: any) => {
        this.student = { 
            ...data, 
            studentID: id 
        };
        
        if (this.student.dateOfBirth) {
            this.student.dateOfBirth = this.student.dateOfBirth.split('T')[0];
        }
        this.cdr.detectChanges();
      },
      error: (err: any) => console.error('Error fetching student:', err)
    });
  }

  onSubmit() {
    
    if (this.isEditMode && this.studentId) {
      this.student.studentID = this.studentId;
      
      this.api.update('Student', this.studentId, this.student).subscribe({
        next: () => {
            alert('Student updated successfully');
            this.router.navigate(['/student']);
        },
        error: (err: any) => console.error(err)
      });
    } 
    
    else {
      this.api.create('Student', this.student).subscribe({
        next: () => {
            alert('Student created successfully');
            this.router.navigate(['/student']);
        },
        error: (err: any) => console.error(err)
      });
    }
  }

  onCancel() {
    this.router.navigate(['/student']);
  }
}