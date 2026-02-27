# Contributing to PlanIn.BackEnd

Thank you for your interest in contributing to PlanIn.BackEnd! This document provides guidelines and standards for contributing to the project.

## 🎯 Code of Conduct

- Be respectful and inclusive
- Provide constructive feedback
- Focus on what is best for the community
- Show empathy towards other contributors

## 🚀 Getting Started

1. Fork the repository
2. Clone your fork: `git clone https://github.com/yourusername/PlanIn.BackEnd.git`
3. Create a feature branch: `git checkout -b feature/your-feature-name`
4. Make your changes
5. Commit your changes: `git commit -m "Add: your feature description"`
6. Push to your fork: `git push origin feature/your-feature-name`
7. Open a Pull Request

## 📝 Coding Standards

### C# Style Guide

#### Naming Conventions

- **Classes, Methods, Properties**: PascalCase
  ```csharp
  public class EventService { }
  public void CreateEvent() { }
  public string EventTitle { get; set; }
  ```

- **Private fields**: _camelCase with underscore prefix
  ```csharp
  private readonly IEventService _eventService;
  ```

- **Local variables, parameters**: camelCase
  ```csharp
  var eventId = 123;
  public void GetEvent(int eventId) { }
  ```

- **Constants**: PascalCase
  ```csharp
  public const string AdminRole = "Admin";
  ```

#### Code Organization

1. **Use proper layering**:
   - Controllers should only handle HTTP concerns
   - Business logic belongs in Service classes
   - Database operations belong in Repository classes

2. **Dependency Injection**:
   - Always use constructor injection
   - Inject interfaces, not concrete types
   ```csharp
   public class EventController : ControllerBase
   {
       private readonly IEventService _eventService;
       
       public EventController(IEventService eventService)
       {
           _eventService = eventService;
       }
   }
   ```

3. **Exception Handling**:
   - Use custom exceptions from `PlanIn.Core.Exceptions`
   - Let the global exception middleware handle exceptions
   - Don't use try-catch in controllers
   ```csharp
   // ❌ Bad
   try
   {
       var event = await _eventService.GetEventAsync(id);
       return Ok(event);
   }
   catch (Exception ex)
   {
       return StatusCode(500, ex.Message);
   }
   
   // ✅ Good
   var event = await _eventService.GetEventAsync(id);
   return Ok(event);
   ```

4. **Async/Await**:
   - Always use async methods for I/O operations
   - Suffix async methods with "Async"
   ```csharp
   public async Task<Event> GetEventAsync(int id)
   {
       return await _context.Events.FindAsync(id);
   }
   ```

5. **LINQ and EF Core**:
   - Use `AsNoTracking()` for read-only queries
   - Use explicit `Include()` to avoid N+1 queries
   - Project to DTOs in the query when possible
   ```csharp
   var events = await _context.Events
       .AsNoTracking()
       .Include(e => e.Category)
       .Include(e => e.Theme)
       .Select(e => new EventDto { ... })
       .ToListAsync();
   ```

### API Design

1. **RESTful conventions**:
   - Use proper HTTP verbs (GET, POST, PUT, DELETE)
   - Use plural nouns for resources (`/api/events`, not `/api/event`)
   - Use hierarchical URLs (`/api/events/{id}/participants`)

2. **Response format**:
   - Use `ApiResponse<T>` wrapper for consistency
   - Return appropriate HTTP status codes
   ```csharp
   return Ok(ApiResponse<EventDto>.SuccessResponse(event));
   return NotFound(ApiResponse.Error("Event not found"));
   ```

3. **Validation**:
   - Use FluentValidation for complex validation
   - Validate in the service layer, not controllers

### Database

1. **Migrations**:
   - Use descriptive names: `AddUserBanFields`, not `mig1`
   - Always test migrations on a copy of production data
   ```bash
   dotnet ef migrations add AddUserBanFields
   ```

2. **Entities**:
   - Inherit from `BaseEntity` for common fields
   - Use navigation properties for relationships
   - Configure relationships in `OnModelCreating`

### Security

1. **Never commit sensitive data**:
   - Use `appsettings.example.json` as template
   - Store secrets in environment variables or Azure Key Vault
   - Add sensitive files to `.gitignore`

2. **Authentication**:
   - Use `[Authorize]` attribute on protected endpoints
   - Use role-based authorization when needed
   ```csharp
   [Authorize(Roles = AppConstants.Roles.Admin)]
   public class AdminController : ControllerBase { }
   ```

3. **Input validation**:
   - Always validate user input
   - Use DTOs for request/response
   - Sanitize data before storing

## 🧪 Testing

1. **Write tests for**:
   - Business logic in services
   - Complex LINQ queries
   - Edge cases and error handling

2. **Test naming**:
   ```csharp
   [Fact]
   public async Task GetEventAsync_WithValidId_ReturnsEvent()
   {
       // Arrange
       // Act
       // Assert
   }
   ```

## 📋 Pull Request Process

1. **Before submitting**:
   - Ensure all tests pass
   - Update documentation if needed
   - Follow the coding standards
   - Rebase on latest main branch

2. **PR Description**:
   - Describe what changes you made and why
   - Reference any related issues
   - Include screenshots for UI changes

3. **Review process**:
   - Address reviewer feedback
   - Keep discussions professional
   - Be open to suggestions

## 🐛 Bug Reports

When reporting bugs, include:

1. Steps to reproduce
2. Expected behavior
3. Actual behavior
4. Environment details (OS, .NET version, etc.)
5. Error messages and stack traces

## 💡 Feature Requests

When suggesting features:

1. Describe the problem you're trying to solve
2. Explain your proposed solution
3. Consider alternative solutions
4. Discuss potential impact on existing features

## 📚 Documentation

- Update README.md for major changes
- Add XML comments to public APIs
- Update Swagger descriptions
- Document breaking changes

## ❓ Questions?

If you have questions, feel free to:

- Open a discussion on GitHub
- Ask in pull request comments
- Contact the maintainers

Thank you for contributing to PlanIn.BackEnd! 🎉
