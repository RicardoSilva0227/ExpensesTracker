namespace ExpenseTrackerAPI.Common;

/// <summary>Mapped to HTTP 404.</summary>
public class NotFoundException(string message) : Exception(message)
{
    public static NotFoundException For(string entity, int id) => new($"{entity} {id} was not found.");
}

/// <summary>Mapped to HTTP 409.</summary>
public class ConflictException(string message) : Exception(message);
