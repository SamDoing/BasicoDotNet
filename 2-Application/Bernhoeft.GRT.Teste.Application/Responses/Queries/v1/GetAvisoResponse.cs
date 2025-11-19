using Bernhoeft.GRT.ContractWeb.Domain.SqlServer.ContractStore.Entities;
using Bernhoeft.GRT.Teste.Application.Responses.Commands.v1;
using Bernhoeft.GRT.Teste.Application.Responses.Commom.v1;

namespace Bernhoeft.GRT.Teste.Application.Responses.Queries.v1
{
    public class GetAvisoResponse : AvisoResponse
    {
        public static implicit operator GetAvisoResponse(AvisoEntity entity)
        {
            var result = new GetAvisoResponse();

            result.FromEntity(entity);

            return result;
        }
    }
}