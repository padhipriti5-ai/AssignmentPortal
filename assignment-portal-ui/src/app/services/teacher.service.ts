import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Teacher {
    id: number;
    name: string;
    isActive: boolean;
    createdDate: string;
}

@Injectable({
    providedIn: 'root'
})
export class TeacherService {

    private apiUrl = 'http://localhost:5063/api/Teacher';

    constructor(private http: HttpClient) { }

    getAll(): Observable<Teacher[]> {
        return this.http.get<Teacher[]>(this.apiUrl);
    }

    getById(id: number): Observable<Teacher> {
        return this.http.get<Teacher>(`${this.apiUrl}/${id}`);
    }

    create(teacher: any): Observable<any> {
        return this.http.post(this.apiUrl, teacher);
    }

    update(id: number, teacher: any): Observable<any> {
        return this.http.put(`${this.apiUrl}/${id}`, teacher, {
            responseType: 'text'
        });
    }

    delete(id: number): Observable<any> {
        return this.http.delete(`${this.apiUrl}/${id}`, {
            responseType: 'text'
        });
    }
}