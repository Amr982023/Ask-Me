namespace AskMe.Domain.Exceptions;

// Raised by the persistence layer when a UNIQUE constraint is violated, so
// callers (Application services) can react to it without knowing anything
// about EF Core or the database provider.
public class UniqueConstraintViolationException : Exception
{
    public UniqueConstraintViolationException(Exception? innerException = null)
        : base("A unique constraint was violated.", innerException) { }
}
