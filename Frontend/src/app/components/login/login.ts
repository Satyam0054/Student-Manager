import { Component, ChangeDetectorRef, inject } from '@angular/core'; // 1. Import ChangeDetectorRef
import { Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './login.html',
  styleUrls: ['./login.css']
})
export class LoginComponent {
  email: string = '';
  password: string = '';
  role: string = 'Student'; 
  
  errorMessage: string = '';
  isLoading: boolean = false;

  // 2. Inject ChangeDetectorRef
  private cdr = inject(ChangeDetectorRef);

  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  onSubmit(): void {
    if (!this.email || !this.password) {
      this.errorMessage = 'Please fill in all fields';
      return;
    }

    this.isLoading = true;
    this.errorMessage = '';
    
    // Force screen update to show loading spinner immediately
    this.cdr.detectChanges(); 

    const loginRequest = {
      email: this.email,
      password: this.password,
      role: this.role 
    };

    this.authService.login(loginRequest).subscribe({
      next: (response) => {
        this.isLoading = false;
        // Save token
        localStorage.setItem('user', JSON.stringify(response));
        this.router.navigate(['/home']); 
      },
      error: (error) => {
        // 3. STOP LOADING
        this.isLoading = false;
        console.error('Login error:', error);
        
        // 4. SET ERROR MESSAGE
        if (error.status === 404) {
          this.errorMessage = 'User not found. Please register first';
        } 
        else if (error.status === 401) {
          this.errorMessage = 'Invalid Password';
        } 
        else {
          // Fallback: try to read the message from backend, or use default
          this.errorMessage = error.error?.message || 'Login failed. Please try again.';
        }

        
        this.cdr.detectChanges(); 
      }
    });
  }

  navigateToRegister(): void {
    this.router.navigate(['/register']);
  }
}