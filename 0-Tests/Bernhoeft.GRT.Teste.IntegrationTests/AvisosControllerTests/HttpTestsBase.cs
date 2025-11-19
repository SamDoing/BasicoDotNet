namespace Bernhoeft.GRT.Teste.IntegrationTests.AvisosControllerTests
{
    public abstract class HttpTestsBase : IDisposable
    {
        protected readonly HttpClient _client = new();

        public void Dispose()
        {
            _client.Dispose();
        }
    }
}
