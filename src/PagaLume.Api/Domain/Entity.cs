namespace PagaLume.Api.Domain;

public abstract class Entity
{
    public Guid Id { get; } = Guid.CreateVersion7();
}
