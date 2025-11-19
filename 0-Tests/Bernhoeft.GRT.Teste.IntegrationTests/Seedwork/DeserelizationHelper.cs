using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Bernhoeft.GRT.Teste.IntegrationTests.Seedwork
{
    public static class DeserializeHelper
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static async Task<T> DeserializeAnonAsync<T>(HttpResponseMessage responseMessage, T anonType) where T : class
        {
            var json = await responseMessage.Content.ReadAsStringAsync();

            return JsonConvert.DeserializeObject<T>(json);
        }
    }
}
