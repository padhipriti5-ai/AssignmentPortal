import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Student {
    id: number;
    name: string;
    isActive: boolean;
    createdDate: string;
}

@Injectable({
    providedIn: 'root'
})
export class StudentService {

    private apiUrl = 'http://localhost:5063/api/Student';

    constructor(private http: HttpClient) { }

    getAll(): Observable<Student[]> {
        return this.http.get<Student[]>(this.apiUrl);
    }

    getById(id: number): Observable<Student> {
        return this.http.get<Student>(`${this.apiUrl}/${id}`);
    }

    create(student: any): Observable<any> {
        return this.http.post(this.apiUrl, student);
    }

    update(id: number, student: any): Observable<any> {
        return this.http.put(`${this.apiUrl}/${id}`, student, {
            responseType: 'text'
        });
    }

    delete(id: number): Observable<any> {
        return this.http.delete(`${this.apiUrl}/${id}`, {
            responseType: 'text'
        });
    }
}