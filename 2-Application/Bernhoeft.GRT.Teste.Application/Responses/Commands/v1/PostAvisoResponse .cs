using Bernhoeft.GRT.ContractWeb.Domain.SqlServer.ContractStore.Entities;
using Bernhoeft.GRT.Teste.Application.Responses.Commom.v1;

namespace Bernhoeft.GRT.Teste.Application.Responses.Commands.v1
{
    public class PostAvisoResponse : AvisoResponse
    {
        public static implicit operator PostAvisoResponse(AvisoEntity entity)
        {
            var result = new PostAvisoResponse();

            result.FromEntity(entity);

            return result;
        }
    }
}