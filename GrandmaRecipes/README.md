# Recipe Application – LexisNexis Technical Screening

This repository contains a basic Recipe Management application created as part of the **LexisNexis technical screening** process.

The goal of this project is to demonstrate a clean and maintainable approach to building a modern ASP.NET Core application using:

- Blazor Web App (.NET 8)
- Razor Pages
- Entity Framework Core
- SQL Server
- Bootstrap for UI styling

---

## Original Requirements

Create a new recipe application using Blazor (Web Assembly or Server). Application should use SQL Server.

### Requirements 

1. Allow users to create a recipe  
   Recipes have the following:
   - Title  
   - Description  
   - Image  
   - Ingredients (multiple)  
   - Instructions  

2. Recipes should be persisted to the database

3. List of recipes  
   - Viewing the list of recipes should be done with ASP.NET Core via an MVC View or Razor Page  
   - Scaffolding should not be used  
   - The recipes list should be filterable'

4. Individual Recipe  
   - Viewing an individual recipe should be done via a Razor Page 

5. Site should use Bootstrap or some other type of front-end framework

6. Queries should use Entity Framework

---

## Solution Overview

This applicationw as designed with a clean seperation of concerns in mind. To keep the codebase organized and maintainable, the solution is broken into three projects:

- **RecipeApp.Web**
- **RecipeApp.Application**
- **RecipeApp.Infrastructure**

In a real world scenario there might be a different breakdown but I wanted to demonstrate an understanding of CLEAN architecture principles while keeping the scope relatively small. 

---

## Project Breakdown

### Web (UI Layer)
This is the main ASP.NET Core Host Project.

Responsibilities include:
- Hosting the Blazor Web App
- Providing interactive UI pages for recipe creation/editing
- Implementing Razor Pages for:
	- Recipe list browsing
	- Recipe detail viewing
- Wiring up dependency injection and application startup

---
### Application Layer
This project contains the core application logic and abstractions.

Responsibilities include:
- Defining service interfaces
- Holding ViewModels / DTOs used by the UI
- Centralizing business logic that should not live in pages or components

This prevents the UI from directly depending on Entity Framework entities and keeps the logic reusable and testable

---
### Infrastructure (Persistence Layer)
This project contains all infrastructure and database concerns.

Responsibilities include:
- Entity Framework Core 'DbContext'
- EF Core migrations
- Implementations of application services
- Image/file storage support
