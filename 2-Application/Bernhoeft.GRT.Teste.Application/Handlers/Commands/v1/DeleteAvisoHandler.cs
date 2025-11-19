using Bernhoeft.GRT.ContractWeb.Domain.SqlServer.ContractStore.Interfaces.Repositories;
using Bernhoeft.GRT.Core.Interfaces.Results;
using Bernhoeft.GRT.Core.Models;
using Bernhoeft.GRT.Teste.Application.Requests.Commands.v1;
using Bernhoeft.GRT.Teste.Application.Responses.Commands.v1;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Bernhoeft.GRT.Teste.Application.Handlers.Commands.v1
{
    public class DeleteAvisoHandler : IRequestHandler<DeleteAvisoRequest, IOperationResultBase>
    {
        private readonly IServiceProvider _serviceProvider;

        private IAvisoRepository _avisoRepository => _serviceProvider.GetRequiredService<IAvisoRepository>();

        public DeleteAvisoHandler(IServiceProvider serviceProvider) => _serviceProvider = serviceProvider;

        public async Task<IOperationResultBase> Handle(DeleteAvisoRequest request, CancellationToken cancellationToken)
        {
            var entity = await _avisoRepository.ObterAvisoPorIdAsync(request.Id, cancellationToken: cancellationToken);
            if (entity is null)
                return OperationResultBase.ReturnNotFound();

            entity.Desativar();

            await _avisoRepository.SalvarModificacoesAsync(cancellationToken);

            return OperationResultBase.ReturnNoContent();
        }
    }
}