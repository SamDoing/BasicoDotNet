using Bernhoeft.GRT.Core.Interfaces.Results;
using Bernhoeft.GRT.Teste.Application.Requests.Commom.v1;
using Bernhoeft.GRT.Teste.Application.Responses.Commands.v1;
using Bernhoeft.GRT.Teste.Application.Responses.Queries.v1;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Bernhoeft.GRT.Teste.Application.Requests.Queries.v1
{
    public class PutAvisoRequest : AvisoByIdRequestBase, IRequest<IOperationResult<PutAvisoResponse>>
    {
        [FromBody]
        public string Titulo { get; set; }

        [FromBody]
        public string Mensagem { get; set; }
    }
}