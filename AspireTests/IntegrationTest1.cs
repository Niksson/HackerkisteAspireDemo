using Microsoft.Extensions.Logging;

namespace AspireTests.Tests
{
    public class IntegrationTest1
    {
        private static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(30);

        [Fact]
        public async Task GetWebResourceRootReturnsOk()
        {
            // Act
            var cancellationToken = new CancellationTokenSource(DefaultTimeout).Token;

            var appHost =
                await DistributedApplicationTestingBuilder.CreateAsync<Projects.AspireHost>(cancellationToken);

            await using var app =
                await appHost.BuildAsync(cancellationToken);

            await app.StartAsync(cancellationToken);

            // Act
            var httpClient = app.CreateHttpClient("frontend");
            await app.ResourceNotifications.WaitForResourceHealthyAsync("frontend", cancellationToken)
                .WaitAsync(DefaultTimeout, cancellationToken);

            var response = await httpClient.GetAsync("/", cancellationToken);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

    }
}