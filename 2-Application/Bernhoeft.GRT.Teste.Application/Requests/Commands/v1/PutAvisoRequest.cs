using System.Text.Json.Serialization;
using Bernhoeft.GRT.Core.Interfaces.Results;
using Bernhoeft.GRT.Teste.Application.Responses.Commands.v1;
using MediatR;

namespace Bernhoeft.GRT.Teste.Application.Requests.Queries.v1
{
    public class PutAvisoRequest : IRequest<IOperationResult<PutAvisoResponse>>
    {
        [JsonIgnore]
        public int Id { get; set; }

        public string Titulo { get; set; }

        public string Mensagem { get; set; }
    }
}