using Bernhoeft.GRT.Core.Interfaces.Results;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Bernhoeft.GRT.Teste.Application.Requests.Commom.v1
{
    public abstract class AvisoByIdRequestBase
    {
        [FromRoute(Name = "id")]
        public int Id { get; set; }
    }
}
