using Bernhoeft.GRT.ContractWeb.Domain.SqlServer.ContractStore.Interfaces.Repositories;
using Bernhoeft.GRT.Core.Interfaces.Results;
using Bernhoeft.GRT.Core.Models;
using Bernhoeft.GRT.Teste.Application.Requests.Commands.v1;
using Bernhoeft.GRT.Teste.Application.Requests.Queries.v1;
using Bernhoeft.GRT.Teste.Application.Responses.Commands.v1;
using Bernhoeft.GRT.Teste.Application.Responses.Queries.v1;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Bernhoeft.GRT.Teste.Application.Handlers.Commands.v1
{
    public class PutAvisoHandler : IRequestHandler<PutAvisoRequest, IOperationResult<PutAvisoResponse>>
    {
        private readonly IServiceProvider _serviceProvider;

        private IAvisoRepository _avisoRepository => _serviceProvider.GetRequiredService<IAvisoRepository>();

        public PutAvisoHandler(IServiceProvider serviceProvider) => _serviceProvider = serviceProvider;

        public async Task<IOperationResult<PutAvisoResponse>> Handle(PutAvisoRequest request, CancellationToken cancellationToken)
        {
            var entity = await _avisoRepository.ObterAvisoPorIdAsync(request.Id, cancellationToken: cancellationToken);
            if(entity is null)
                return OperationResult<PutAvisoResponse>.ReturnNotFound();

            entity.ModificarMensagem(request.Mensagem);

            await _avisoRepository.SalvarModificacoesAsync(cancellationToken);

            return OperationResult<PutAvisoResponse>.ReturnOk(entity);
        }
    }
}