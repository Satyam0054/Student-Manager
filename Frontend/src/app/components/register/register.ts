import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './register.html',
  styleUrls: ['./register.css']
})
export class RegisterComponent {
  role: string = 'Student'; 
  facultyId: string = '';
  studentId: string = '';
  name: string = '';
  email: string = '';
  password: string = '';
  errorMessage: string = '';
  successMessage: string = '';
  isLoading: boolean = false;

  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  onSubmit(): void {
    // Reset messages
    this.errorMessage = '';
    this.successMessage = '';
    this.isLoading = true;

    

    
    const registerRequest = {
      userID: 0, 
      userName: this.name,      
      email: this.email,
      password: this.password,
      role: this.role,
      studentID: this.role === 'Student' && this.studentId ? Number(this.studentId) : null, 
      facultyID: this.role === 'Faculty' && this.facultyId ? Number(this.facultyId) : null
    };

    // 2. Call API
    this.authService.register(registerRequest).subscribe({
      next: (response) => {
        this.isLoading = false;
        this.successMessage = 'Registration successful!';
        setTimeout(() => {
          this.router.navigate(['/login']);
        }, 1500);
      },
      error: (error) => {
        this.isLoading = false;
        console.error('Registration error:', error);
        
        // Handle backend specific errors (like "Student id not found")
        if (error.error && error.error.message) {
          this.errorMessage = error.error.message;
        } else {
          this.errorMessage = 'Registration failed. Please try again.';
        }
      }
    });
  }

  goBack(): void {
    this.router.navigate(['/']); 
  }
}