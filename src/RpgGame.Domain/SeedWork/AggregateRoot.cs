namespace RpgGame.Domain.SeedWork;

public abstract class AggregateRoot<TId>
{
    public TId Id { get; protected set; } = default!;
}
