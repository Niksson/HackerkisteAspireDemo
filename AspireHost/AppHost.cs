using Projects;

var builder = DistributedApplication.CreateBuilder(args);

var weatherApi = builder.AddProject<ApiService>("weather-api")
    .WithHttpHealthCheck("/health");

builder.AddProject<Frontend>("frontend")
    .WithHttpHealthCheck("/health")
    .WithEnvironment("WeatherApi:BaseUrl", weatherApi.GetEndpoint("https"))
    .WaitFor(weatherApi);

await builder.Build().RunAsync();
