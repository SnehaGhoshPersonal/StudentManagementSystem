import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

import { Student } from './Services/student';
import { Auth } from './Services/auth';
@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './app.html',
  styleUrls: ['./app.css']
})
export class App {

  students: any[] = [];

  username = '';
  password = '';

  student: any = {
  id: '',
  name: '',
  email: '',
  age: 0,
  course: '',
  createdDate: ''
};
resetForm() {
  this.student = {
    id: '',
    name: '',
    email: '',
    age: 0,
    course: '',
    createdDate: ''
  };
}

  isLoggedIn = false;

  constructor(
    private studentService: Student,
    private authService:Auth
  ) {
    this.isLoggedIn = !!this.authService.getToken();
    if (this.isLoggedIn) this.loadStudents();
  }

  login() {
  console.log("Login clicked"); 

  this.authService.login(this.username, this.password).subscribe(res => {
    console.log("API Response:", res); 

    this.authService.saveToken(res.token || res.Token);
    this.isLoggedIn = true;
    this.loadStudents();
  });
}
  logout() {
    this.authService.logout();
    this.isLoggedIn = false;
  }

  loadStudents() {
  this.studentService.getStudents().subscribe(res => {

    this.students = res.data.map((s: any) => ({
      ...s,
      createdDate: s.createdDate ? s.createdDate.split('T')[0] : ''
    }));

  });
}
  addStudent() {
    this.studentService.addStudent(this.student).subscribe(() => {
      this.loadStudents();
      this.student = { name: '', email: '', age: 0, course: '' };
    });
  }

  deleteStudent(id: string) {
    this.studentService.deleteStudent(id).subscribe(() => {
      this.loadStudents();
    });
  }
  saveStudent() {

  let payload = { ...this.student };

  if (!payload.id) {
    delete payload.id;
  }

  if (payload.createdDate) {
    payload.createdDate = new Date(payload.createdDate).toISOString();
  }

  if (payload.id) {
    this.studentService.updateStudent(payload.id, payload)
      .subscribe({
        next: () => {
          this.loadStudents();
          this.resetForm();
        },
        error: err => console.log(err) 
      });
  } else {
    this.studentService.addStudent(payload)
      .subscribe({
        next: () => {
          this.loadStudents();
          this.resetForm();
        },
        error: err => console.log(err)
      });
  }
}
  editStudent(s: any) {
  this.student = { ...s };

  if (this.student.createdDate) {
    this.student.createdDate = this.student.createdDate.split('T')[0];
  }
}

}