using Bernhoeft.GRT.Core.Interfaces.Results;
using Bernhoeft.GRT.Teste.Application.Responses.Commands.v1;
using MediatR;

namespace Bernhoeft.GRT.Teste.Application.Requests.Queries.v1
{
    public class PostAvisoRequest : IRequest<IOperationResult<PostAvisoResponse>>
    {
        public string Titulo { get; set; }

        public string Mensagem { get; set; }
    }
}