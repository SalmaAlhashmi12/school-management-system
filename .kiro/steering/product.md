# Product Overview

## School Management Website

A web-based platform for educational institutions using ASP.NET MVC architecture.

**Core Purpose**: Enable teachers to manage courses, students, attendance, and quizzes while providing students access to course content and assessments.

**User Roles**:
- **Teachers**: Full administrative control (register, manage students, create courses/quizzes, track attendance)
- **Students**: Consumer role (view courses, attempt quizzes, check attendance) - accounts created by teachers only

**Key Workflows**:
1. Teacher registration → Student creation → Course assignment
2. Course creation → Quiz/Assignment setup → Student enrollment
3. Attendance tracking per course and date
4. Quiz creation with timer → Student attempts → Auto-submission

**Business Rules**:
- Role-based access control (teachers manage, students consume)
- One-time quiz attempts with enforced timers
- Attendance recorded per date, no retroactive editing
- Teachers only manage their own courses