using Microsoft.Extensions.DependencyInjection;

namespace AspireHost;

public class ConsulResource(string name, string? entrypoint = null)
    : ContainerResource(name, entrypoint), IResourceWithConnectionString
{
    internal const string HttpEndpointName = "http";

    private EndpointReference? _httpReference;
    public EndpointReference HttpEndpoint => _httpReference ??= new(this, HttpEndpointName);

    public ReferenceExpression ConnectionStringExpression => ReferenceExpression.Create(
        $"http://{HttpEndpoint.Property(EndpointProperty.Host)}:{HttpEndpoint.Property(EndpointProperty.Port)}");
}

public static class ConsulResourceBuilderExtensions
{
    /// <summary>
    /// Adds a Consul resource to the orchestration host.
    /// <para><b>Important: </b> This method doesn't specify an image tag for Consul.
    /// Use <see cref="ContainerResourceBuilderExtensions.WithImage{T}"/> to specify an image tag.
    /// </para>
    /// </summary>
    internal static IResourceBuilder<ConsulResource> AddConsul(this IDistributedApplicationBuilder builder, string name, int? port = null)
    {
        var resource = new ConsulResource(name);
        var consulHealthCheckName = $"{name}-health";
        builder.Services.AddHealthChecks().AddConsul(opts =>
        {
            opts.HostName = resource.HttpEndpoint.Host;
            opts.Port = resource.HttpEndpoint.Port;
        }, name: consulHealthCheckName);

        return builder.AddResource(resource)
            .WithImage("hashicorp/consul")
            .WithHttpEndpoint(name: ConsulResource.HttpEndpointName, port: port, targetPort: 8500)
            .WithUrlForEndpoint(ConsulResource.HttpEndpointName, url => url.DisplayText = "Consul Dashboard")
            .WithHealthCheck(consulHealthCheckName);
    }
}