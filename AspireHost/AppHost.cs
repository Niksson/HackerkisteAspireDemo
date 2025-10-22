using Projects;

var builder = DistributedApplication.CreateBuilder(args);

var weatherApi = builder.AddProject<ApiService>("weather-api");

builder.AddProject<Frontend>("frontend")
    .WithEnvironment("WeatherApi:BaseUrl", weatherApi.GetEndpoint("https"));

await builder.Build().RunAsync();
