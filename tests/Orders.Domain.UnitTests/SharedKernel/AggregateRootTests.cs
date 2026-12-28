using Orders.SharedKernel;

namespace Orders.Domain.UnitTests.SharedKernel;

public class AggregateRootTests
{
    private readonly Cart _cart = new(new CartId(Guid.NewGuid()));

    [Fact]
    public void DomainEvents_WhenNothingHappened_IsEmpty() => _cart.DomainEvents.ShouldBeEmpty();

    [Fact]
    public void RaiseDomainEvent_WhenCalledTwice_KeepsTheOrder()
    {
        _cart.Add("caneca");
        _cart.Add("camiseta");

        _cart.DomainEvents.ShouldBe([new ItemAdded("caneca"), new ItemAdded("camiseta")]);
    }

    [Fact]
    public void RaiseDomainEvent_WhenEventIsNull_Throws() =>
        Should.Throw<ArgumentNullException>(_cart.RaiseNull);

    [Fact]
    public void ClearDomainEvents_WhenThereAreEvents_RemovesAll()
    {
        _cart.Add("caneca");

        _cart.ClearDomainEvents();

        _cart.DomainEvents.ShouldBeEmpty();
    }

    [Fact]
    public void DomainEvents_WhenCastToList_CannotBeChanged()
    {
        var events = (IList<IDomainEvent>)_cart.DomainEvents;

        Should.Throw<NotSupportedException>(() => events.Add(new ItemAdded("caneca")));
    }

    private readonly record struct CartId(Guid Value);

    private sealed record ItemAdded(string Name) : IDomainEvent;

    private sealed class Cart(CartId id) : AggregateRoot<CartId>(id)
    {
        public void Add(string name) => RaiseDomainEvent(new ItemAdded(name));

        public void RaiseNull() => RaiseDomainEvent(null!);
    }
}
