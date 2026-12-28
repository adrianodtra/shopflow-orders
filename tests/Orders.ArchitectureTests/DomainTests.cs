using System.Reflection;
using Orders.Domain.Orders;
using Orders.SharedKernel;

namespace Orders.ArchitectureTests;

public class DomainTests
{
    [Fact]
    public void Entities_DoNotHavePublicSetters()
    {
        var entities = typeof(Order).Assembly.GetTypes().Where(IsEntity).ToList();

        entities.ShouldContain(typeof(Order));
        entities
            .SelectMany(entity => entity.GetProperties(BindingFlags.Instance | BindingFlags.Public))
            .Where(property => property.SetMethod is { IsPublic: true })
            .Select(property => $"{property.DeclaringType?.Name}.{property.Name}")
            .ShouldBeEmpty();
    }

    private static bool IsEntity(Type type)
    {
        for (var current = type.BaseType; current is not null; current = current.BaseType)
        {
            if (current.IsGenericType && current.GetGenericTypeDefinition() == typeof(Entity<>))
            {
                return true;
            }
        }

        return false;
    }
}
