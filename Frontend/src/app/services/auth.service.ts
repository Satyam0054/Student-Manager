import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router'; 
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private baseUrl = 'https://localhost:7194/api/User'; 
  
  constructor(private http: HttpClient, private router: Router) { }

  register(userObj: any): Observable<any> {
    return this.http.post(`${this.baseUrl}/register`, userObj);
  }

  login(loginObj: any): Observable<any> {
    return this.http.post(`${this.baseUrl}/login`, loginObj);
  }

  isLoggedIn(): boolean {
    return !!localStorage.getItem('user');
  }

  getUserRole(): string {
    const user = localStorage.getItem('user');
    if (user) {
      const userObj = JSON.parse(user);
      return userObj.role || ''; 
    }
    return '';
  }

  
  getUserId(): number {
    const user = localStorage.getItem('user');
    if (user) {
      const userObj = JSON.parse(user);
      // Checks for various casing possibilities to be safe
      return userObj.userID || userObj.userId || userObj.id || 0;
    }
    return 0;
  }


  getToken(): string | null {
    const user = localStorage.getItem('user');
    if (user) {
      const userObj = JSON.parse(user);
      return userObj.token || null; 
    }
    return null;
  }

  logout() {
    localStorage.removeItem('user');
    this.router.navigate(['/login']);
  }
}