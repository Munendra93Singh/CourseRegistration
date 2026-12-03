# AI Usage Record

## 1. AI Tool
- Tool: ChatGPT
- Used for: Development assistance and debugging.

## 2. Purpose of AI Usage

I used ChatGPT as a development assistant to understand the requirements and implement the Course Registration and Waitlist Management System using ASP.NET Core Web API.

## 3. Development Activities Where AI Was Used

### Project Setup
AI helped me understand the solution structure and the purpose of API and test projects.

### Data Models
AI provided guidance on designing:
- CourseOffering
- Learner
- Enrollment
- WaitlistEntry

### Business Logic
AI helped me understand:
- Learner enrollment.
- Course capacity validation.
- Prerequisite validation.
- Duplicate enrollment prevention.
- FIFO waitlist management.
- Automatic promotion after a learner drops a course.

### Debugging
AI helped me investigate a Dependency Injection error:

Error:
No service for type 'InMemoryDataStore' has been registered.

The issue was resolved by registering the services before builder.Build().

## 4. Example AI Prompts

1. Help me design a course registration system using ASP.NET Core Web API.
2. Explain how FIFO waitlist promotion works.
3. Help me debug the Dependency Injection issue in Program.cs.
4. Explain how to validate course prerequisites.
5. Suggest automated test cases for enrollment and drop operations.

## 5. Verification

The following manual API scenarios were tested using Postman:

- Eligible learner enrollment.
- Enrollment when course capacity is full.
- Rejection when prerequisite is missing.
- Dropping an enrolled learner.
- Automatic waitlist promotion.
- Repeated drop request rejection.

Automated test results will be added after completing the xUnit test suite.

## 6. Limitations

AI-generated suggestions were reviewed and adapted to the project requirements. Some suggestions required debugging and further validation.

## 7. Developer Responsibility

I reviewed the implementation, executed the API locally, tested the endpoints using Postman, and evaluated the results against the expected business rules.