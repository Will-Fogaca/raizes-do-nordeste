using RaizesDoNordeste.Domain.Abstractions;

namespace RaizesDoNordeste.Domain.Entities;

public sealed class Profile : BaseEntity, IAggregateRoot
{
    public string Name { get; private set; }
    public string? Description { get; private set; }

}
