# Customer Onboarding Microservice API

A .NET Core Microservice API for onboarding customers, verifying their phone numbers via OTP, listing customers, and fetching bank information from an external API (Wema Alat).

This project demonstrates clean architecture principles, Microservice Design and unit testing.

📌 Features

Customer Onboarding

Accepts: PhoneNumber, Email, Password, StateId, LgaId

Validates that the LGA belongs to the selected state.

Hashes passwords before storing.

Generates and sends a mock OTP via a notification service.

OTP expires after 5 minutes and has a maximum of 5 verification attempts.

Customer Listing

Returns a list of all onboarded customers.

Bank Information

Fetches bank data from the Wema Alat API

Handles API errors gracefully.

🏗 Architecture & Patterns

# Microservice
Customer Service and the BankRequest Service

Engineering Principles

Single Responsibility (SRP)

Dependency Injection (DI)

Separation of concerns

Asynchronous I/O for all DB and HTTP operations

Unit and integration testing

External Packages

Entity Framework Core (SQL Server)

xUnit & Moq (unit testing)

FluentValidation (request validation)

Swagger/OpenAPI

⚡ Getting Started
Prerequisites

.NET 8 SDK or higher

MySQL Server (local or remote)

Visual Studio 2022 / VS Code

Swagger UI for testing

Setup Instructions

Clone the repository:

git clone https://github.com/Peterhamz/CustomerOnboarding_Microservice

cd CustomerOnboardApi


Update appsettings.json with your MySQL Server connection string and Wema API key:

Apply EF Core migrations:

dotnet ef database update --project CustomerOnboard.Infrastructure

Run the API:

📝 API Endpoints
1. Onboard Customer
POST /api/customers


Request Body:

{
  "phoneNumber": "08012345678",
  "email": "test@mail.com",
  "password": "Password123!",
  "stateId": 1,
  "lgaId": 1
}

2. Verify OTP
POST /api/customers/verify-otp


Request Body:

{
  "phoneNumber": "08012345678",
  "code": "123456"
}

3. List Customers
GET /api/customers

4. Get Banks
GET /api/GetBanks


Returns bank data fetched from Wema Alat API.

Integration tests for controllers also included.

📈 Logging & Error Handling

Uses ILogger for structured logging.

Global exception handling returns appropriate HTTP status codes:

400 → Validation errors

404 → Customer or Bank not found

503 → External API failures

500 → Unexpected errors

💡 Notes

OTPs are mocked — no real SMS is sent.

Followed clean architecture and SOLID principles.

Project is future-proof for multi-bank responses.
