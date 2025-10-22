using Aspire.Hosting.Lifecycle;
using Microsoft.Extensions.Configuration;

namespace AspireHost;

public class ImmediateStart(IConfiguration configuration) : IDistributedApplicationLifecycleHook
{
    public Task BeforeStartAsync(DistributedApplicationModel appModel,
        CancellationToken cancellationToken = default)
    {
        var immediateStartResourceNames = configuration.GetSection("StartImmediately").Get<string[]>() ?? [];

        if (immediateStartResourceNames.Length == 0)
            return Task.CompletedTask;

        var resources = appModel.Resources.IntersectBy(immediateStartResourceNames, r => r.Name);

        foreach (var resource in resources)
        {
            if (!resource.TryGetLastAnnotation(out ExplicitStartupAnnotation? annotation))
                continue;

            resource.Annotations.Remove(annotation);
        }

        return Task.CompletedTask;
    }
}