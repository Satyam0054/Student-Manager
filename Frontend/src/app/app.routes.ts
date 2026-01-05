import { Routes } from '@angular/router';
import { HomeComponent } from './components/home/home';
import { LoginComponent } from './components/login/login';
import { RegisterComponent } from './components/register/register';
import { authGuard } from './guards/auth.guard';
import { AccessDenied } from './components/access-denied/access-denied';

export const routes: Routes = [
  // 1. Redirect root URL to Login
  { path: '', redirectTo: 'login', pathMatch: 'full' },

  // 2. Public Routes
  { path: 'login', component: LoginComponent },
  { path: 'register', component: RegisterComponent },

  // 3. Protected Routes (Only accessible after login)
  { 
    path: 'home', 
    component: HomeComponent, 
    canActivate: [authGuard] 
  },
  
  // --- STUDENT ROUTES ---
  { 
    path: 'student', 
    loadComponent: () => import('./components/student/student').then(m => m.Student),
    canActivate: [authGuard] 
  },
  { 
    path: 'student/add', 
    loadComponent: () => import('./components/student-form/student-form').then(m => m.StudentForm),
    canActivate: [authGuard],
    data: { roles: ['Faculty'] } 
  },
  { 
    path: 'student/edit/:id', 
    loadComponent: () => import('./components/student-form/student-form').then(m => m.StudentForm),
    canActivate: [authGuard],
    data: { roles: ['Faculty'] } 
  },

  // --- DEPARTMENT ROUTES ---
  { 
    path: 'department', 
    loadComponent: () => import('./components/department/department').then(m => m.Department),
    canActivate: [authGuard] 
  },

  // --- FACULTY ROUTES ---
  {
    path: 'faculty',
    loadComponent: () => import('./components/faculty/faculty').then(m => m.Faculty),
    canActivate: [authGuard]
  },

  // --- COURSE ROUTES ---
  {
    path: 'course',
    loadComponent: () => import('./components/course/course').then(m => m.Course),
    canActivate: [authGuard]
  },

  // --- ENROLLMENT ROUTES---
  {
    path: 'enrollments',
    // Adjust the path string if your file name is different (e.g. enrollment.component)
    loadComponent: () => import('./components/enrollment/enrollment').then(m => m.EnrollmentComponent),
    canActivate: [authGuard]
  },
 // --- RESULT ROUTES---
  {
    path: 'results',
    loadComponent: () => import('./components/results/results').then(m => m.ResultsComponent),
    canActivate: [authGuard]
  },

  // --- ERROR ROUTES ---
  { 
    path: 'access-denied', 
    component: AccessDenied 
  },

  // 4. Wildcard - Redirect invalid URLs to login (MUST BE LAST)
  { path: '**', redirectTo: 'login' }
];