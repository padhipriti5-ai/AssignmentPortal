import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';

import {
  AssignmentService,
  Assignment
} from './services/assignment.service';

import {
  StudentService,
  Student
} from './services/student.service';

import {
  SubmissionService,
  AssignmentSubmission
} from './services/submission.service';

import {
  TeacherService,
  Teacher
} from './services/teacher.service';


@Component({
  selector: 'app-root',
  standalone: true,

  imports: [
    CommonModule,
    FormsModule
  ],

  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent implements OnInit {

  // ================= ASSIGNMENTS =================

  assignments: Assignment[] = [];

  activeRole: 'superadmin' | 'teacher' | 'student' = 'superadmin';

  activePage = 'dashboard';

  showAddForm = false;
  showView = false;

  selectedAssignment: Assignment | null = null;

  editingAssignmentId: number | null = null;

  isEditMode = false;
  isSaving = false;


  // ================= TEACHERS =================

  teachers: Teacher[] = [];

  showTeacherForm = false;

  editingTeacherId: number | null = null;

  isTeacherEditMode = false;

  isTeacherSaving = false;

  newTeacher = {
    name: '',
    isActive: true
  };


  // ================= STUDENTS =================

  students: Student[] = [];

  showStudentForm = false;

  editingStudentId: number | null = null;

  isStudentEditMode = false;

  isStudentSaving = false;


  // ================= SUBMISSIONS =================

  submissions: AssignmentSubmission[] = [];

  mySubmissions: AssignmentSubmission[] = [];

  isLoadingMySubmissions = false;

  selectedSubmissionAssignmentId: number | null = null;

  selectedReviewSubmission: AssignmentSubmission | null = null;

  reviewMarks = 0;

  reviewFeedback = '';

  aiMarks: number | null = null;

  aiFeedback = '';

  showReviewForm = false;

  isReviewing = false;


  // ================= STUDENT SUBMISSION =================

  showSubmissionForm = false;

  selectedSubmissionAssignment: Assignment | null = null;

  submissionText = '';

  isSubmitting = false;

  currentStudentId = 1;


  // ================= FORMS =================

  newStudent = {
    name: '',
    isActive: true
  };


  newAssignment = {
    teacherId: 1,
    title: '',
    description: '',
    dueDate: '',
    totalMarks: 0
  };


  // ================= CONSTRUCTOR =================

  constructor(
    private assignmentService: AssignmentService,
    private studentService: StudentService,
    private submissionService: SubmissionService,
    private teacherService: TeacherService
  ) { }


  // ================= ON INIT =================

  ngOnInit(): void {

    this.loadAssignments();

    this.loadStudents();

    this.loadTeachers();

  }


  // =========================================================
  // TEACHER MANAGEMENT
  // =========================================================

  loadTeachers(): void {

    this.teacherService.getAll().subscribe({

      next: (data) => {

        console.log('Teachers from API:', data);

        this.teachers = data;

      },

      error: (error) => {

        console.error('Teacher API Error:', error);

      }

    });

  }


  openTeacherForm(): void {

    this.isTeacherEditMode = false;

    this.editingTeacherId = null;

    this.newTeacher = {

      name: '',

      isActive: true

    };

    this.showTeacherForm = true;

  }


  closeTeacherForm(): void {

    this.showTeacherForm = false;

    this.isTeacherEditMode = false;

    this.editingTeacherId = null;

    this.newTeacher = {

      name: '',

      isActive: true

    };

  }


  createTeacher(): void {

    if (!this.newTeacher.name.trim()) {

      alert('Please enter teacher name.');

      return;

    }

    this.isTeacherSaving = true;

    this.teacherService
      .create(this.newTeacher)
      .subscribe({

        next: () => {

          alert('Teacher added successfully!');

          this.isTeacherSaving = false;

          this.closeTeacherForm();

          this.loadTeachers();

        },

        error: (error) => {

          console.error(
            'Create Teacher Error:',
            error
          );

          alert('Failed to add teacher.');

          this.isTeacherSaving = false;

        }

      });

  }


  editTeacher(teacher: Teacher): void {

    this.isTeacherEditMode = true;

    this.editingTeacherId = teacher.id;

    this.newTeacher = {

      name: teacher.name,

      isActive: teacher.isActive

    };

    this.showTeacherForm = true;

  }


  updateTeacher(): void {

    if (!this.newTeacher.name.trim()) {

      alert('Please enter teacher name.');

      return;

    }

    if (this.editingTeacherId === null) {

      return;

    }

    this.isTeacherSaving = true;

    this.teacherService
      .update(
        this.editingTeacherId,
        this.newTeacher
      )
      .subscribe({

        next: () => {

          alert(
            'Teacher updated successfully!'
          );

          this.isTeacherSaving = false;

          this.closeTeacherForm();

          this.loadTeachers();

        },

        error: (error) => {

          console.error(
            'Update Teacher Error:',
            error
          );

          alert(
            'Failed to update teacher.\n' +
            'Status: ' +
            error.status
          );

          this.isTeacherSaving = false;

        }

      });

  }


  deleteTeacher(id: number): void {

    const confirmDelete = confirm(
      'Are you sure you want to delete this teacher?'
    );

    if (!confirmDelete) {

      return;

    }

    this.teacherService
      .delete(id)
      .subscribe({

        next: () => {

          alert(
            'Teacher deleted successfully!'
          );

          this.loadTeachers();

        },

        error: (error) => {

          console.error(
            'Delete Teacher Error:',
            error
          );

          alert(
            'Failed to delete teacher.\n' +
            'Status: ' +
            error.status
          );

        }

      });

  }


  // =========================================================
  // ASSIGNMENT MANAGEMENT
  // =========================================================

  loadAssignments(): void {

    this.assignmentService
      .getAll()
      .subscribe({

        next: (data) => {

          console.log(
            'Assignments from API:',
            data
          );

          this.assignments = data;

          this.loadMySubmissions();

        },

        error: (error) => {

          console.error(
            'Assignment API Error:',
            error
          );

        }

      });

  }


  getAssignmentTitle(
    assignmentId: number
  ): string {

    const assignment =
      this.assignments.find(
        a => a.id === assignmentId
      );

    return assignment
      ? assignment.title
      : 'Unknown Assignment';

  }


  getTotalMarks(): number {

    return this.assignments.reduce(
      (total, assignment) =>
        total + assignment.totalMarks,
      0
    );

  }


  // =========================================================
  // ROLE SWITCH
  // =========================================================

  switchRole(
    role: 'superadmin' | 'teacher' | 'student'
  ): void {

    this.activeRole = role;

    this.activePage = 'dashboard';

  }


  // =========================================================
  // ASSIGNMENT ADD FORM
  // =========================================================

  openAddForm(): void {

    this.isEditMode = false;

    this.editingAssignmentId = null;

    this.newAssignment = {

      teacherId: 1,

      title: '',

      description: '',

      dueDate: '',

      totalMarks: 0

    };

    this.showAddForm = true;

  }


  closeAddForm(): void {

    this.showAddForm = false;

    this.isEditMode = false;

    this.editingAssignmentId = null;

    this.newAssignment = {

      teacherId: 1,

      title: '',

      description: '',

      dueDate: '',

      totalMarks: 0

    };

  }


  // =========================================================
  // CREATE ASSIGNMENT
  // =========================================================

  createAssignment(): void {

    if (
      !this.newAssignment.title ||
      !this.newAssignment.dueDate ||
      !this.newAssignment.totalMarks
    ) {

      alert(
        'Please fill all required fields.'
      );

      return;

    }

    this.isSaving = true;


    const formData = new FormData();


    formData.append(
      'teacherId',
      this.newAssignment.teacherId.toString()
    );


    formData.append(
      'title',
      this.newAssignment.title
    );


    formData.append(
      'description',
      this.newAssignment.description
    );


    formData.append(
      'dueDate',
      this.newAssignment.dueDate
    );


    formData.append(
      'totalMarks',
      this.newAssignment.totalMarks.toString()
    );


    this.assignmentService
      .create(formData)
      .subscribe({

        next: (response) => {

          console.log(
            'Assignment created successfully:',
            response
          );

          alert(
            'Assignment created successfully!'
          );

          this.isSaving = false;

          this.closeAddForm();

          this.loadAssignments();

        },

        error: (error) => {

          console.error(
            'Create Assignment Error:',
            error
          );

          alert(
            'Failed to create assignment.'
          );

          this.isSaving = false;

        }

      });

  }


  // =========================================================
  // EDIT ASSIGNMENT
  // =========================================================

  editAssignment(
    assignment: Assignment
  ): void {

    this.isEditMode = true;

    this.editingAssignmentId =
      assignment.id;


    this.newAssignment = {

      teacherId:
        assignment.teacherId,

      title:
        assignment.title,

      description:
        assignment.description || '',

      dueDate:
        assignment.dueDate
          ? assignment.dueDate.substring(0, 16)
          : '',

      totalMarks:
        assignment.totalMarks

    };


    this.showAddForm = true;

  }


  // =========================================================
  // UPDATE ASSIGNMENT
  // =========================================================

  updateAssignment(): void {

    if (
      !this.newAssignment.title ||
      !this.newAssignment.dueDate ||
      !this.newAssignment.totalMarks
    ) {

      alert(
        'Please fill all required fields.'
      );

      return;

    }


    if (
      this.editingAssignmentId === null
    ) {

      return;

    }


    this.isSaving = true;


    const updateData = {

      id: this.editingAssignmentId,

      teacherId:
        this.newAssignment.teacherId,

      title:
        this.newAssignment.title,

      description:
        this.newAssignment.description,

      dueDate:
        this.newAssignment.dueDate,

      totalMarks:
        this.newAssignment.totalMarks,

      isActive: true

    };


    this.assignmentService
      .update(
        this.editingAssignmentId,
        updateData
      )
      .subscribe({

        next: (response) => {

          console.log(
            'Assignment updated:',
            response
          );

          alert(
            'Assignment updated successfully!'
          );

          this.isSaving = false;

          this.closeAddForm();

          this.loadAssignments();

        },

        error: (error) => {

          console.error(
            'Update Assignment Error:',
            error
          );

          console.error(
            'Status:',
            error.status
          );

          console.error(
            'Message:',
            error.message
          );

          console.error(
            'Error Body:',
            error.error
          );


          alert(
            'Update failed!\n' +
            'Status: ' +
            error.status +
            '\nMessage: ' +
            JSON.stringify(
              error.error
            )
          );


          this.isSaving = false;

        }

      });

  }


  // =========================================================
  // VIEW ASSIGNMENT
  // =========================================================

  viewAssignment(
    assignment: Assignment
  ): void {

    this.selectedAssignment =
      assignment;

    this.showView = true;

  }


  closeView(): void {

    this.showView = false;

    this.selectedAssignment =
      null;

  }


  // =========================================================
  // DELETE ASSIGNMENT
  // =========================================================

  deleteAssignment(
    id: number
  ): void {

    const confirmDelete = confirm(
      'Are you sure you want to delete this assignment?'
    );


    if (!confirmDelete) {

      return;

    }


    this.assignmentService
      .delete(id)
      .subscribe({

        next: () => {

          alert(
            'Assignment deleted successfully!'
          );

          this.loadAssignments();

        },

        error: (error) => {

          console.error(
            'Delete Assignment Error:',
            error
          );


          alert(
            'Delete failed!\n' +
            'Status: ' +
            error.status +
            '\nMessage: ' +
            error.message +
            '\nBody: ' +
            JSON.stringify(
              error.error
            )
          );

        }

      });

  }


  // =========================================================
  // STUDENT MANAGEMENT
  // =========================================================

  loadStudents(): void {

    this.studentService
      .getAll()
      .subscribe({

        next: (data) => {

          console.log(
            'Students from API:',
            data
          );

          this.students = data;

        },

        error: (error) => {

          console.error(
            'Student API Error:',
            error
          );

        }

      });

  }


  openStudentForm(): void {

    this.isStudentEditMode = false;

    this.editingStudentId = null;

    this.newStudent = {

      name: '',

      isActive: true

    };

    this.showStudentForm = true;

  }


  closeStudentForm(): void {

    this.showStudentForm = false;

    this.isStudentEditMode = false;

    this.editingStudentId = null;

    this.newStudent = {

      name: '',

      isActive: true

    };

  }


  createStudent(): void {

    if (!this.newStudent.name.trim()) {

      alert(
        'Please enter student name.'
      );

      return;

    }


    this.isStudentSaving = true;


    this.studentService
      .create(this.newStudent)
      .subscribe({

        next: () => {

          alert(
            'Student added successfully!'
          );

          this.isStudentSaving = false;

          this.closeStudentForm();

          this.loadStudents();

        },

        error: (error) => {

          console.error(
            'Create Student Error:',
            error
          );

          alert(
            'Failed to add student.'
          );

          this.isStudentSaving = false;

        }

      });

  }


  editStudent(
    student: Student
  ): void {

    this.isStudentEditMode = true;

    this.editingStudentId =
      student.id;


    this.newStudent = {

      name:
        student.name,

      isActive:
        student.isActive

    };


    this.showStudentForm = true;

  }


  updateStudent(): void {

    if (
      !this.newStudent.name.trim()
    ) {

      alert(
        'Please enter student name.'
      );

      return;

    }


    if (
      this.editingStudentId === null
    ) {

      return;

    }


    this.isStudentSaving = true;


    this.studentService
      .update(
        this.editingStudentId,
        this.newStudent
      )
      .subscribe({

        next: () => {

          alert(
            'Student updated successfully!'
          );

          this.isStudentSaving = false;

          this.closeStudentForm();

          this.loadStudents();

        },

        error: (error) => {

          console.error(
            'Update Student Error:',
            error
          );


          alert(
            'Failed to update student.\n' +
            'Status: ' +
            error.status
          );


          this.isStudentSaving = false;

        }

      });

  }


  deleteStudent(
    id: number
  ): void {

    const confirmDelete = confirm(
      'Are you sure you want to delete this student?'
    );


    if (!confirmDelete) {

      return;

    }


    this.studentService
      .delete(id)
      .subscribe({

        next: () => {

          alert(
            'Student deleted successfully!'
          );

          this.loadStudents();

        },

        error: (error) => {

          console.error(
            'Delete Student Error:',
            error
          );


          alert(
            'Failed to delete student.\n' +
            'Status: ' +
            error.status
          );

        }

      });

  }


  // =========================================================
  // STUDENT MY ASSIGNMENTS / SUBMISSION
  // =========================================================

  openSubmissionForm(
    assignment: Assignment
  ): void {

    this.selectedSubmissionAssignment =
      assignment;

    this.showSubmissionForm = true;

    this.submissionText = '';

  }


  closeSubmissionForm(): void {

    this.showSubmissionForm = false;

    this.selectedSubmissionAssignment =
      null;

    this.submissionText = '';

  }


  // =========================================================
  // SUBMIT ASSIGNMENT
  // TEXT ONLY
  // =========================================================

  submitAssignment(): void {

    if (
      !this.selectedSubmissionAssignment
    ) {

      return;

    }


    if (
      !this.submissionText.trim()
    ) {

      alert(
        'Please enter submission text.'
      );

      return;

    }


    this.isSubmitting = true;


    const formData = new FormData();


    formData.append(
      'assignmentId',
      this.selectedSubmissionAssignment.id.toString()
    );


    formData.append(
      'studentId',
      this.currentStudentId.toString()
    );


    formData.append(
      'submissionText',
      this.submissionText
    );


    this.submissionService
      .submit(formData)
      .subscribe({

        next: (response) => {

          console.log(
            'Submission successful:',
            response
          );


          alert(
            'Assignment submitted successfully!'
          );


          this.isSubmitting = false;


          this.closeSubmissionForm();


          this.loadMySubmissions();

        },


        error: (error) => {

          console.error(
            'Submission Error:',
            error
          );


          alert(
            'Failed to submit assignment.\n' +
            'Status: ' +
            error.status +
            '\nMessage: ' +
            error.message
          );


          this.isSubmitting = false;

        }

      });

  }


  // =========================================================
  // LOAD MY SUBMISSIONS
  // =========================================================

  loadMySubmissions(): void {

    this.isLoadingMySubmissions = true;

    this.mySubmissions = [];


    if (
      this.assignments.length === 0
    ) {

      this.isLoadingMySubmissions = false;

      return;

    }


    let completed = 0;


    this.assignments.forEach(
      (assignment) => {

        this.submissionService
          .getByStudent(
            this.currentStudentId,
            assignment.id
          )
          .subscribe({

            next: (submission) => {

              console.log(
                'Submission found:',
                submission
              );


              this.mySubmissions.push(
                submission
              );

            },


            error: (error) => {

              if (
                error.status !== 404
              ) {

                console.error(
                  'My Submission API Error:',
                  error
                );

              }


              completed++;


              if (
                completed ===
                this.assignments.length
              ) {

                this.isLoadingMySubmissions =
                  false;

              }

            },


            complete: () => {

              completed++;


              if (
                completed ===
                this.assignments.length
              ) {

                this.isLoadingMySubmissions =
                  false;

              }

            }

          });

      });

  }


  // =========================================================
  // TEACHER / ADMIN SUBMISSIONS
  // =========================================================

  loadSubmissionsByAssignment(
    assignmentId: number
  ): void {

    this.submissionService
      .getByAssignment(
        assignmentId
      )
      .subscribe({

        next: (data) => {

          console.log(
            'Submissions from API:',
            data
          );

          this.submissions = data;

        },

        error: (error) => {

          console.error(
            'Submission API Error:',
            error
          );

          alert(
            'Failed to load submissions.'
          );

        }

      });

  }


  onSubmissionAssignmentChange(): void {

    if (
      this.selectedSubmissionAssignmentId ===
      null
    ) {

      this.submissions = [];

      return;

    }


    this.loadSubmissionsByAssignment(
      this.selectedSubmissionAssignmentId
    );

  }


  // =========================================================
  // REVIEW SUBMISSION
  // =========================================================
  aiReviewSubmission(
    submission: AssignmentSubmission
  ): void {

    if (!submission.submissionText?.trim()) {
      alert('Student submission text is empty.');
      return;
    }

    this.isReviewing = true;

    this.submissionService
      .aiReview(submission.id)
      .subscribe({
        next: (response) => {

          console.log('AI Review Response:', response);

          // IMPORTANT
          submission.aiMarks = Number(response.aiMarks);
          submission.aiFeedback = response.aiFeedback;

          console.log(
            'AI Marks saved in UI object:',
            submission.aiMarks
          );

          console.log(
            'AI Feedback saved in UI object:',
            submission.aiFeedback
          );

          this.isReviewing = false;

          alert(
            'AI review completed successfully!'
          );
        },

        error: (error) => {

          console.error(
            'AI Review Error:',
            error
          );

          alert(
            'AI review failed.\n' +
            'Status: ' +
            error.status +
            '\nMessage: ' +
            (
              error.error?.message ||
              error.message
            )
          );

          this.isReviewing = false;
        }
      });
  }


  openReviewForm(
    submission: AssignmentSubmission
  ): void {

    this.selectedReviewSubmission = submission;

    // Teacher marks already saved hain to wahi show honge
    this.reviewMarks = submission.marks ?? 0;

    // Agar teacher ka final feedback already hai,
    // to wahi show karo.
    // Agar nahi hai, to AI feedback ko editable starting text banao.
    this.reviewFeedback =
      submission.feedback?.trim()
        ? submission.feedback
        : submission.aiFeedback ?? '';

    this.showReviewForm = true;

  }


  closeReviewForm(): void {

    this.showReviewForm = false;

    this.selectedReviewSubmission =
      null;


    this.reviewMarks = 0;

    this.reviewFeedback = '';

  }


  saveReview(): void {

    if (
      !this.selectedReviewSubmission
    ) {

      return;

    }


    if (
      this.reviewMarks < 0
    ) {

      alert(
        'Marks cannot be negative.'
      );

      return;

    }


    this.isReviewing = true;


    this.submissionService
      .review(
        this.selectedReviewSubmission.id,
        this.reviewMarks,
        this.reviewFeedback
      )
      .subscribe({

        next: () => {

          alert(
            'Submission reviewed successfully!'
          );


          this.isReviewing = false;

          this.closeReviewForm();


          if (
            this.selectedSubmissionAssignmentId !==
            null
          ) {

            this.loadSubmissionsByAssignment(
              this.selectedSubmissionAssignmentId
            );

          }

        },


        error: (error) => {

          console.error(
            'Review Error:',
            error
          );


          alert(
            'Failed to review submission.\n' +
            'Status: ' +
            error.status +
            '\nMessage: ' +
            error.message
          );


          this.isReviewing = false;

        }

      });

  }

}