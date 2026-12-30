namespace PagaLume.Api.Domain;

public abstract class TimestampedEntity(DateTimeOffset createdAt) : Entity
{
    public DateTimeOffset CreatedAt { get; } = createdAt;
}
