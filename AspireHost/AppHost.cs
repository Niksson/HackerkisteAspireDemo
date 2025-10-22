using Projects;

var builder = DistributedApplication.CreateBuilder(args);

var redis = builder.AddRedis("redis");

var weatherApi = builder.AddProject<ApiService>("weather-api")
    .WithHttpHealthCheck("/health")
    .WithReplicas(2);

builder.AddProject<Frontend>("frontend")
    .WithHttpHealthCheck("/health")
    .WithReference(weatherApi)
    .WaitFor(weatherApi)
    .WithReference(redis)
    .WaitFor(redis);

builder.AddKubernetesEnvironment("k8s");

await builder.Build().RunAsync();
