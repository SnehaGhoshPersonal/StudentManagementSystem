import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable, from,map, filter } from 'rxjs';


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
myObservable= from([2,4,6,8,10,12])
//.pipe(map((val)=>{
//   return val*5;
// }),
// filter((val,i)=>{
//   return val%4===0;
// }));


getData(){
  this.myObservable.pipe(map((val:any)=>val*5),
  filter((val:any)=> val%4===0))
  .subscribe((val:any)=>{
    console.log(val);
  })
}

}