namespace ExpenseTrackerAPI.Domain;

/// <summary>
/// Thrown when a domain rule is broken. Mapped to HTTP 400.
/// </summary>
public class DomainException(string message) : Exception(message);
