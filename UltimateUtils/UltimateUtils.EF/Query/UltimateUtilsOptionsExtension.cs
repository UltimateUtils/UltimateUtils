using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Extensions.DependencyInjection;

namespace UltimateUtils.EF.Query;

/// <summary>
/// Adds <see cref="UltimateUtilsEvaluatableExpressionFilterPlugin"/> to the internal service provider of EF Core.
/// </summary>
internal sealed class UltimateUtilsOptionsExtension : IDbContextOptionsExtension
{
    private ExtensionInfo? _info;

    public DbContextOptionsExtensionInfo Info => _info ??= new ExtensionInfo(this);

    public void ApplyServices(IServiceCollection services)
    {
        new EntityFrameworkServicesBuilder(services)
            .TryAdd<IEvaluatableExpressionFilterPlugin, UltimateUtilsEvaluatableExpressionFilterPlugin>();
    }

    public void Validate(IDbContextOptions options)
    {
    }

    private sealed class ExtensionInfo(IDbContextOptionsExtension extension) : DbContextOptionsExtensionInfo(extension)
    {
        public override bool IsDatabaseProvider => false;

        public override string LogFragment => "using UltimateUtils ";

        // There is nothing to configure, so all contexts with this extension can share a service provider.
        public override int GetServiceProviderHashCode() => 0;

        public override bool ShouldUseSameServiceProvider(DbContextOptionsExtensionInfo other) => other is ExtensionInfo;

        public override void PopulateDebugInfo(IDictionary<string, string> debugInfo)
        {
            debugInfo["UltimateUtils"] = "1";
        }
    }
}
