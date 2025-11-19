using Bernhoeft.GRT.Core.Interfaces.Results;
using MediatR;

namespace Bernhoeft.GRT.Teste.Application.Requests.Commom.v1
{
    public abstract class AvisoByIdRequestBase : IRequest<IOperationResultBase>
    {
        public int Id { get; set; }
    }
}
