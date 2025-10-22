using Projects;

var builder = DistributedApplication.CreateBuilder(args);

var weatherApi = builder.AddProject<ApiService>("weather-api")
    .WithHttpHealthCheck("/health")
    .WithReplicas(2);

builder.AddProject<Frontend>("frontend")
    .WithHttpHealthCheck("/health")
    .WithReference(weatherApi)
    .WaitFor(weatherApi);

await builder.Build().RunAsync();
