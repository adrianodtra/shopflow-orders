using System.Reflection;
using NetArchTest.Rules;

namespace Orders.ArchitectureTests;

public class LayerTests
{
    private const string SharedKernel = "Orders.SharedKernel";
    private const string Domain = "Orders.Domain";
    private const string Application = "Orders.Application";
    private const string Infrastructure = "Orders.Infrastructure";
    private const string Api = "Orders.Api";
    private const string EfCore = "Microsoft.EntityFrameworkCore";
    private const string Dapper = "Dapper";

    [Fact]
    public void SharedKernel_DoesNotDependOnAnyOtherProject() =>
        ShouldNotDependOn(SharedKernel, Domain, Application, Infrastructure, Api);

    [Fact]
    public void Domain_DoesNotDependOnOuterLayersOrDatabase() =>
        ShouldNotDependOn(Domain, Application, Infrastructure, Api, EfCore, Dapper);

    [Fact]
    public void Application_DoesNotDependOnOuterLayersOrEfCore() =>
        ShouldNotDependOn(Application, Infrastructure, Api, EfCore);

    // sem tipo nenhum as regras de cima passam sem provar nada
    [Theory]
    [InlineData(SharedKernel)]
    [InlineData(Domain)]
    public void Layer_HasTypesToCheck(string layer) =>
        Types.InAssembly(Assembly.Load(layer)).GetTypes().ShouldNotBeEmpty();

    private static void ShouldNotDependOn(string layer, params string[] forbidden)
    {
        var result = Types.InAssembly(Assembly.Load(layer)).ShouldNot().HaveDependencyOnAny(forbidden).GetResult();

        (result.FailingTypeNames ?? []).ShouldBeEmpty();
    }
}
