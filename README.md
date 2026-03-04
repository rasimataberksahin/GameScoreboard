# Game Scoreboard MVC

This project is a **learning-focused ASP.NET Core MVC application** developed to understand and practice core backend concepts such as authentication, authorization, database interaction, and MVC architecture.

The application allows users to log in and submit their scores to a scoreboard system.

---

## Purpose of the Project

The main goal of this project is to gain hands-on experience with:

* ASP.NET Core MVC architecture
* Authentication & Authorization concepts
* JWT (JSON Web Token) based authentication
* Cookie-based token storage
* Entity Framework Core
* Database interaction using DbContext
* Basic security practices in web applications

This is **not intended for production use**, but rather as a structured learning project to understand how modern backend systems work.

---

## Features

* User Login system
* JWT token generation after authentication
* Token stored in **HTTP-only cookies**
* Protected routes using **[Authorize]**
* Score submission system
* Leaderboard / scoreboard display
* Automatic database creation and seed data

---

## Technologies Used

* ASP.NET Core MVC
* Entity Framework Core
* JWT Authentication
* SQL Server
* Razor Views
* Dependency Injection

---

## Project Structure

```
GameScoreboard
│
├── GameScoreboard.Data
│   ├── Entities
│   ├── DbContext
│   └── DataExtensions
│
└── GameScoreboard.Mvc
    ├── Controllers
    ├── Models
    ├── Views
    ├── Program.cs
    └── Authentication Logic
```

The project is separated into two layers:

**GameScoreboard.Data**

* Contains database entities and DbContext.

**GameScoreboard.Mvc**

* Contains controllers, views, authentication logic, and application configuration.

---

## Authentication Flow

1. User submits login credentials.
2. Credentials are validated against the database.
3. A **JWT token** is generated.
4. The token is stored in a **secure HTTP-only cookie**.
5. For each request, the middleware reads the token from the cookie.
6. Authorized endpoints are protected using `[Authorize]`.

---

## Default Seed Users

When the application starts for the first time, the database is automatically created and seeded.

Default users:

```
user1 / 1234
user2 / 1234
user3 / 1234
```

---

## Configuration

The project requires a **JWT secret key** inside `appsettings.json`.

Example configuration:

```json
"Jwt": {
  "Secret": "CHANGE_THIS_SECRET"
}
```

You can replace this with your own secret key when running the project.

---

## Learning Outcomes

While building this project, the following topics were practiced and understood:

* MVC request pipeline
* Dependency Injection usage
* JWT token generation and validation
* Claims-based identity
* Cookie security settings
* Middleware authentication flow
* Database seeding and EF Core usage

---

## Disclaimer

This project was created for **educational purposes** to practice backend development concepts.
Security practices such as password hashing, refresh tokens, and advanced authentication flows can be further improved for production-level systems.

---

## Author

Backend learning project focused on understanding **ASP.NET Core MVC and authentication systems**.
