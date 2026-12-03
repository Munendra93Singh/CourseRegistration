# Course Registration and Waitlist Management System
## Design Specification

### 1. Project Overview

The Course Registration and Waitlist Management System is an ASP.NET Core Web API application.

The system allows learners to enroll in a course, drop an existing enrollment, and automatically promotes eligible learners from the waitlist when a seat becomes available.

The application currently supports one course offering with a fixed capacity.

### 2. Technology Stack

- Backend: ASP.NET Core Web API
- Language: C#
- Framework: .NET
- Dependency Injection: Built-in ASP.NET Core DI
- Data Storage: In-memory data store
- API Testing: Postman
- Automated Testing: xUnit (planned/in progress)

### 3. Project Structure

CourseRegistration/
- CourseRegistration.Api/
  - Controllers/
  - Data/
  - Models/
  - Services/
  - Program.cs
- CourseRegistration.Tests/
- Documentation/
  - AI-Usage-Record.md
  - Design-Specification.md

### 4. Main Components

#### CourseOffering
Stores course information:
- Course ID
- Course name
- Maximum capacity
- Required prerequisite course code

#### Learner
Stores learner information:
- Learner ID
- Learner name
- Completed course codes

#### Enrollment
Stores active enrollment information:
- Enrollment ID
- Offering ID
- Learner ID
- Enrollment timestamp

#### WaitlistEntry
Stores waitlist information:
- Waitlist ID
- Offering ID
- Learner ID
- Queue number
- Waitlist timestamp

#### InMemoryDataStore
Maintains course, learner, enrollment, and waitlist data in memory.

#### EnrollmentService
Contains the core business logic for enrollment, dropping, prerequisite validation, duplicate prevention, and waitlist promotion.

#### EnrollmentController
Exposes HTTP endpoints for enrollment, dropping, and checking course status.

### 5. Business Rules

1. A learner can enroll only if the required prerequisite is completed.
2. A learner cannot enroll more than once in the same course offering.
3. If seats are available, the learner is enrolled directly.
4. If the course is full, an eligible learner is added to the waitlist.
5. Waitlist processing follows First-In, First-Out (FIFO) order.
6. When an enrolled learner drops the course, the system attempts to promote the next eligible learner.
7. Learners who do not satisfy the prerequisite are skipped during promotion and remain on the waitlist.
8. A learner cannot drop a course if they are not currently enrolled.
9. Repeated enrollment and drop requests are handled without creating duplicate records or changing state incorrectly.

### 6. API Endpoints

#### Enroll Learner
- Method: POST
- Endpoint: /api/enrollment/enroll
- Input: LearnerId
- Purpose: Enrolls an eligible learner or adds them to the waitlist if capacity is full.

#### Drop Enrollment
- Method: POST
- Endpoint: /api/enrollment/drop
- Input: LearnerId
- Purpose: Drops an active enrollment and attempts waitlist promotion.

#### Get Course Status
- Method: GET
- Endpoint: /api/enrollment/status
- Purpose: Returns course capacity, enrolled learners, and waitlist details.

### 7. Waitlist Promotion Flow

1. An enrolled learner drops the course.
2. The enrollment record is removed.
3. The system checks the waitlist in ascending queue-number order.
4. The first eligible learner is selected.
5. The selected learner is removed from the waitlist and enrolled.
6. If no eligible learner is found, the seat remains available.

### 8. Data Storage and Concurrency

The current implementation uses an in-memory data store registered as a singleton service.

A synchronization lock is used in the enrollment service to protect enrollment and waitlist state changes within the running application instance.

Data is not persisted. All records are reset when the application restarts.

### 9. Assumptions and Limitations

- Only one course offering is supported.
- Course capacity is fixed.
- Learner records are seeded as demo data.
- No database persistence is implemented.
- No authentication or authorization is implemented.
- No frontend application is included.
- The application is intended as a focused assessment implementation, not a production-ready registration platform.

### 10. Future Improvements

- Integrate SQL Server or another persistent database.
- Add learner management APIs.
- Support multiple course offerings.
- Add authentication and role-based authorization.
- Add integration and concurrency tests.
- Improve API validation and error responses.