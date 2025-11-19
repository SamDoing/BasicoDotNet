using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
