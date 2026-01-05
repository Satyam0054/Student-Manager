import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class ApiService {
  private http = inject(HttpClient);
  private baseUrl = 'https://localhost:7194/api';

  getPaged(endpoint: string, page: number, pageSize: number, search: string = ''): Observable<any> {
    let params = new HttpParams()
      .set('page', page)
      .set('pageSize', pageSize);

    if (search) {
      params = params.set('searchText', search);
    }

    return this.http.get(`${this.baseUrl}/${endpoint}/paged`, { params });
  }

  getAll(endpoint: string): Observable<any> {
    return this.http.get(`${this.baseUrl}/${endpoint}`);
  }

  getById(endpoint: string, id: number): Observable<any> {
    return this.http.get(`${this.baseUrl}/${endpoint}/${id}`);
  }

  create(endpoint: string, data: any): Observable<any> {
    return this.http.post(`${this.baseUrl}/${endpoint}`, data);
  }

  post(endpoint: string, data: any): Observable<any> {
    return this.http.post(`${this.baseUrl}/${endpoint}`, data);
  }

  update(endpoint: string, id: number, data: any): Observable<any> {
    return this.http.put(`${this.baseUrl}/${endpoint}/${id}`, data);
  }

  delete(endpoint: string, id: number): Observable<any> {
    return this.http.delete(`${this.baseUrl}/${endpoint}/${id}`);
  }
// Courses Methods 
  getCourses(): Observable<any> {
    return this.getAll('Courses');
  }

  addCourse(data: any): Observable<any> {
    return this.post('Courses', data);
  }

 updateCourse(id: number, data: any): Observable<any> {
  
  return this.http.put('Courses', data);
}
  deleteCourse(id: number): Observable<any> {
    return this.delete('Courses', id);
  }

  // Faculty methods
  getFaculties(page: number, pageSize: number, search: string = ''): Observable<any> {
    
    return this.getAll('Faculty');
  }

  addFaculty(data: any): Observable<any> {
    return this.post('Faculty', data);
  }

  updateFaculty(id: number, data: any): Observable<any> {
    
    return this.http.put(`${this.baseUrl}/Faculty`, data);
  }

  deleteFaculty(id: number): Observable<any> {
    return this.delete('Faculty', id);
  }

  getDepartments(): Observable<any> {
    return this.getAll('Department');
  }

  // ---  ENROLLMENT METHODS ---

  getStudentEnrollments(studentId: number): Observable<any> {
    return this.http.get(`${this.baseUrl}/Enrollment/Student/${studentId}`);
  }

  getFacultyEnrollments(facultyId: number): Observable<any> {
    return this.http.get(`${this.baseUrl}/Enrollment/Faculty/${facultyId}`);
  }

  enrollStudent(data: any): Observable<any> {
    return this.http.post(`${this.baseUrl}/Enrollment`, data);
  }

  deleteEnrollment(id: number): Observable<any> {
    return this.http.delete(`${this.baseUrl}/Enrollment/${id}`);
  }

// ---  RESULT METHODS ---

  getStudentResults(studentId: number): Observable<any> {
    return this.http.get(`${this.baseUrl}/Result/Student/${studentId}`);
  }

  getFacultyResults(facultyId: number): Observable<any> {
    return this.http.get(`${this.baseUrl}/Result/Faculty/${facultyId}`);
  }

  addResult(data: any): Observable<any> {
    return this.http.post(`${this.baseUrl}/Result`, data);
  }

  updateResult(data: any): Observable<any> {
    return this.http.put(`${this.baseUrl}/Result`, data);
  }

  deleteResult(id: number): Observable<any> {
    return this.http.delete(`${this.baseUrl}/Result/${id}`);
  }

  getDashboardStats(): Observable<any> {
    return this.http.get(`${this.baseUrl}/Dashboard/stats`);
  }
}