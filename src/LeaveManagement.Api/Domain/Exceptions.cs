namespace LeaveManagement.Api.Domain;

public sealed class DomainException(string message) : Exception(message);

public sealed class ForbiddenException(string message) : Exception(message);

public sealed class NotFoundException(string message) : Exception(message);
