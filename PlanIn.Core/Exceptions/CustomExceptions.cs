using System;

namespace PlanIn.Core.Exceptions
{
    /// <summary>
    /// Base exception class for all custom exceptions in the application
    /// </summary>
    public abstract class BaseException : Exception
    {
        public int StatusCode { get; set; }
        
        protected BaseException(string message, int statusCode = 500) : base(message)
        {
            StatusCode = statusCode;
        }
        
        protected BaseException(string message, Exception innerException, int statusCode = 500) 
            : base(message, innerException)
        {
            StatusCode = statusCode;
        }
    }

    /// <summary>
    /// Exception thrown when a requested resource is not found
    /// </summary>
    public class NotFoundException : BaseException
    {
        public NotFoundException(string message) : base(message, 404) { }
        
        public NotFoundException(string resourceName, object key) 
            : base($"{resourceName} with key '{key}' was not found.", 404) { }
    }

    /// <summary>
    /// Exception thrown when validation fails
    /// </summary>
    public class ValidationException : BaseException
    {
        public ValidationException(string message) : base(message, 400) { }
        
        public ValidationException(string message, Exception innerException) 
            : base(message, innerException, 400) { }
    }

    /// <summary>
    /// Exception thrown when business logic rules are violated
    /// </summary>
    public class BusinessException : BaseException
    {
        public BusinessException(string message) : base(message, 400) { }
        
        public BusinessException(string message, Exception innerException) 
            : base(message, innerException, 400) { }
    }

    /// <summary>
    /// Exception thrown when user is not authorized to perform an action
    /// </summary>
    public class UnauthorizedException : BaseException
    {
        public UnauthorizedException(string message = "Unauthorized access.") : base(message, 401) { }
    }

    /// <summary>
    /// Exception thrown when user does not have permission to access a resource
    /// </summary>
    public class ForbiddenException : BaseException
    {
        public ForbiddenException(string message = "Access forbidden.") : base(message, 403) { }
    }
}
