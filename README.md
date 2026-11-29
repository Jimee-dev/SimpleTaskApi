# SimpleTaskApi - .NET Web API

A clean, production-structured RESTful Web API built with **.NET** demonstrating core backend engineering principles.

## 🚀 Key Concepts & Architecture
- **OOPs Principles:** Inheritance (`BaseEntity`) and Encapsulation.
- **Dependency Injection (DI):** Loosely coupled Service layer (`ITaskService` & `TaskService`).
- **JWT Authentication:** Stateless token-based security with Swagger Bearer integration.
- **DTOs & Validation:** Separated API contracts (`CreateTaskDto`, `UpdateTaskDto`, `TaskResponseDto`) with Data Annotations.
- **Global Exception Handling:** Custom middleware for centralized error responses.
- **Async/Await:** Non-blocking asynchronous database operations.
- **In-Memory Database:** Zero external DB setup required (EF Core In-Memory).
- **Repository Pattern (N-Tier Architecture):** Separated data access logic (`ITaskRepository` & `TaskRepository`) from business logic (`TaskService`).


## 🛠️ How to Run
1. Clone the repository.
2. Open `SimpleTaskApi.sln` in Visual Studio.
3. Press `F5` to run and open `/swagger` in your browser.
4. Use `POST /api/Task/login` with credentials (`admin` / `1234`) to get a JWT token and authorize Swagger.

