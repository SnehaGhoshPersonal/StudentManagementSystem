import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class Student {

  private apiUrl = 'https://localhost:7252/api/StudentManagementSystem';

  constructor(private http: HttpClient) {}

  private getHeaders() {
    const token = localStorage.getItem('token');
    return {
      headers: new HttpHeaders({
        Authorization: `Bearer ${token}`
      })
    };
  }

  getStudents() {
    return this.http.get<any>(this.apiUrl, this.getHeaders());
  }

  addStudent(student: any) {
    return this.http.post<any>(this.apiUrl, student, this.getHeaders());
  }

  deleteStudent(id: string) {
    return this.http.delete(`${this.apiUrl}/${id}`, this.getHeaders());
  }
  updateStudent(id: string, student: any) {
  return this.http.put(`${this.apiUrl}/${id}`, student, this.getHeaders());
}
}