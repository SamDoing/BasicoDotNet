using Bernhoeft.GRT.ContractWeb.Domain.SqlServer.ContractStore.Entities;
using Bernhoeft.GRT.Teste.Application.Responses.Commom.v1;

namespace Bernhoeft.GRT.Teste.Application.Responses.Commands.v1
{
    public class PutAvisoResponse : AvisoResponse
    {
        public static implicit operator PutAvisoResponse(AvisoEntity entity)
        {
            var result = new PutAvisoResponse();

            result.FromEntity(entity);

            return result;
        }
    }
}