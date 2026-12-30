namespace PagaLume.Api.Domain;

public abstract class Entity
{
    public Guid Id { get; private init; } = Guid.CreateVersion7();
}
