# Course Registration and Waitlist Management System

## 1. Project Overview

This project is an ASP.NET Core Web API application developed to manage course enrollment and waitlist operations.

It allows learners to enroll in a course, drop an existing enrollment, and automatically promotes eligible learners from the waitlist when a seat becomes available.

The system follows FIFO (First-In, First-Out) ordering for waitlist processing.

## 2. Key Features

1- Learner enrollment.
2- Course capacity validation.
3- Prerequisite validation.
4- Duplicate enrollment prevention.
5- FIFO-based waitlist management.
6- Automatic promotion after a learner drops a course.
7- Invalid and repeated drop request handling.
8- Course enrollment status API.

## 3. Technology Stack

- C#
- ASP.NET Core Web API
- .NET
- In-memory data storage
- xUnit for automated testing
- Postman for API testing

## 4. Project Structure

```text
CourseRegistration/
│
├── CourseRegistration.Api/
│   ├── Controllers/
│   ├── Data/
│   ├── Models/
│   ├── Services/
│   └── Program.cs
│
├── CourseRegistration.Tests/
│
└── Documentation/
    ├── AI-Usage-Record.md
    └── Design-Specification.md
```

## 5. Prerequisites

Install the following tools:

- .NET SDK compatible with the project target framework.
- Visual Studio or Visual Studio Code.
- Postman (for API testing).

## 6. How to Run the Project

Clone or download the project.

Open a terminal in the solution root directory.

Restore dependencies