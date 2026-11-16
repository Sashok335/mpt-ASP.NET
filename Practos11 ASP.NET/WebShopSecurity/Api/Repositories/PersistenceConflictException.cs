namespace WebShopApi.Repositories;

public sealed class PersistenceConflictException(string message, Exception innerException)
    : Exception(message, innerException);
