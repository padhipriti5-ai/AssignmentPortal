import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface AssignmentSubmission {
    id: number;
    assignmentId: number;
    studentId: number;

    submissionText?: string;
    submissionDate?: string;

    marks?: number;
    feedback?: string;

    aiMarks?: number;
    aiFeedback?: string;

    status?: string;
}

@Injectable({
    providedIn: 'root'
})
export class SubmissionService {

    private apiUrl =
        'http://localhost:5063/api/AssignmentSubmission';

    constructor(private http: HttpClient) { }

    getByAssignment(
        assignmentId: number
    ): Observable<AssignmentSubmission[]> {

        return this.http.get<AssignmentSubmission[]>(
            `${this.apiUrl}/assignment/${assignmentId}`
        );
    }

    getByStudent(
        studentId: number,
        assignmentId: number
    ): Observable<AssignmentSubmission> {

        return this.http.get<AssignmentSubmission>(
            `${this.apiUrl}/student/${studentId}/assignment/${assignmentId}`
        );
    }

    submit(
        formData: FormData
    ): Observable<AssignmentSubmission> {

        return this.http.post<AssignmentSubmission>(
            this.apiUrl,
            formData
        );
    }

    review(
        id: number,
        marks: number,
        feedback: string
    ): Observable<any> {

        return this.http.put(
            `${this.apiUrl}/review/${id}`,
            {
                marks: marks,
                feedback: feedback
            },
            {
                responseType: 'text'
            }
        );
    }

    aiReview(
        id: number
    ): Observable<any> {

        return this.http.post(
            `${this.apiUrl}/ai-review/${id}`,
            {},
            {
                responseType: 'json'
            }
        );
    }
}