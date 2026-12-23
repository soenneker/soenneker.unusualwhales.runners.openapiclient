using Soenneker.Tests.HostedUnit;

namespace Soenneker.UnusualWhales.Runners.OpenApiClient.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class UnusualWhalesOpenApiClientRunnerTests : HostedUnitTest
{
    public UnusualWhalesOpenApiClientRunnerTests(Host host) : base(host)
    {
    }

    [Test]
    public void Default()
    {

    }
}
