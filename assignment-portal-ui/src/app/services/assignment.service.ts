import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Assignment {
    id: number;
    teacherId: number;
    title: string;
    description?: string;
    dueDate: string;
    totalMarks: number;
    isActive: boolean;
    createdDate: string;
    modifiedDate?: string;
}

@Injectable({
    providedIn: 'root'
})
export class AssignmentService {

    private apiUrl = 'http://localhost:5063/api/Assignment';

    constructor(private http: HttpClient) { }

    // Get all assignments
    getAll(): Observable<Assignment[]> {
        return this.http.get<Assignment[]>(this.apiUrl);
    }

    // Get assignments by teacher
    getByTeacher(teacherId: number): Observable<Assignment[]> {
        return this.http.get<Assignment[]>(
            `${this.apiUrl}/teacher/${teacherId}`
        );
    }

    // Get single assignment
    getById(id: number): Observable<Assignment> {
        return this.http.get<Assignment>(
            `${this.apiUrl}/${id}`
        );
    }

    // Create assignment
    create(assignment: any): Observable<Assignment> {
        return this.http.post<Assignment>(
            this.apiUrl,
            assignment
        );
    }

    // Update assignment
    update(id: number, assignment: any): Observable<any> {
        return this.http.put(`${this.apiUrl}/${id}`, assignment, {
            responseType: 'text'
        });
    }

    // Delete assignment
    delete(id: number): Observable<any> {
        return this.http.delete(`${this.apiUrl}/${id}`, {
            responseType: 'text'
        });
    }
}