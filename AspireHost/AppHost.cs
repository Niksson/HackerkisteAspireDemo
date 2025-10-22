using Aspire.Hosting.Lifecycle;
using AspireHost;
using Projects;

var builder = DistributedApplication.CreateBuilder(args);

var redis = builder.AddRedis("redis");

var weatherApi = builder.AddProject<ApiService>("weather-api")
    .WithHttpHealthCheck("/health")
    .WithExplicitStart();

builder.AddProject<Frontend>("frontend")
    .WithHttpHealthCheck("/health")
    .WithReference(weatherApi)
    .WaitFor(weatherApi)
    .WithReference(redis)
    .WaitFor(redis);

builder.AddKubernetesEnvironment("k8s");

builder.Services.AddLifecycleHook<ImmediateStart>();

await builder.Build().RunAsync();
