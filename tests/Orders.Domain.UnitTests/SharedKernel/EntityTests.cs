using Orders.SharedKernel;

namespace Orders.Domain.UnitTests.SharedKernel;

public class EntityTests
{
    private static readonly SampleId Id = new(Guid.NewGuid());

    [Fact]
    public void Equals_WhenSameTypeAndId_IgnoresOtherData()
    {
        var one = new Product(Id, "caneca");
        var other = new Product(Id, "caneca azul");

        one.ShouldBe(other);
        (one == other).ShouldBeTrue();
        (one != other).ShouldBeFalse();
        one.GetHashCode().ShouldBe(other.GetHashCode());
    }

    [Fact]
    public void Equals_WhenIdsDiffer_ReturnsFalse()
    {
        var one = new Product(Id, "caneca");
        var other = new Product(new SampleId(Guid.NewGuid()), "caneca");

        one.ShouldNotBe(other);
        (one == other).ShouldBeFalse();
        (one != other).ShouldBeTrue();
    }

    [Fact]
    public void Equals_WhenTypesDiffer_ReturnsFalse()
    {
        Entity<SampleId> product = new Product(Id, "caneca");
        Entity<SampleId> store = new Store(Id);

        product.Equals(store).ShouldBeFalse();
    }

    [Fact]
    public void Equals_WhenComparedToNull_ReturnsFalse()
    {
        Product? missing = null;
        var product = new Product(Id, "caneca");

        product.Equals(missing).ShouldBeFalse();
        (product == missing).ShouldBeFalse();
        (missing == product).ShouldBeFalse();
    }

    [Fact]
    public void Constructor_WhenIdIsEmpty_Throws() =>
        Should.Throw<ArgumentException>(() => new Product(default, "caneca")).ParamName.ShouldBe("id");

    private readonly record struct SampleId(Guid Value);

    private sealed class Product(SampleId id, string name) : Entity<SampleId>(id)
    {
        public string Name { get; } = name;
    }

    private sealed class Store(SampleId id) : Entity<SampleId>(id);
}
