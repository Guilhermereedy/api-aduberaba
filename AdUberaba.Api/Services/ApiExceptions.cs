namespace AdUberaba.Api.Services;

public sealed class ResourceNotFoundException : Exception
{
    public ResourceNotFoundException(string message) : base(message) { }
}

public sealed class ResourceConflictException : Exception
{
    public ResourceConflictException(string message) : base(message) { }
}
