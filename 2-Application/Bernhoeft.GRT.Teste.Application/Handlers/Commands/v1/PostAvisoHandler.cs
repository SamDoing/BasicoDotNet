using System.Net;
using Bernhoeft.GRT.ContractWeb.Domain.SqlServer.ContractStore.Entities;
using Bernhoeft.GRT.ContractWeb.Domain.SqlServer.ContractStore.Interfaces.Repositories;
using Bernhoeft.GRT.Core.Enums;
using Bernhoeft.GRT.Core.Interfaces.Results;
using Bernhoeft.GRT.Core.Models;
using Bernhoeft.GRT.Teste.Application.Requests.Queries.v1;
using Bernhoeft.GRT.Teste.Application.Responses.Commands.v1;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Bernhoeft.GRT.Teste.Application.Handlers.Commands.v1
{
    public class PostAvisoHandler : IRequestHandler<PostAvisoRequest, IOperationResult<PostAvisoResponse>>
    {
        private readonly IServiceProvider _serviceProvider;

        private IAvisoRepository _avisoRepository => _serviceProvider.GetRequiredService<IAvisoRepository>();

        public PostAvisoHandler(IServiceProvider serviceProvider) => _serviceProvider = serviceProvider;

        public async Task<IOperationResult<PostAvisoResponse>> Handle(PostAvisoRequest request, CancellationToken cancellationToken)
        {
            var entity = new AvisoEntity(request.Titulo, request.Mensagem);

            await _avisoRepository.CriarAviso(entity, cancellationToken);

            return OperationResult<PostAvisoResponse>.Return(CustomHttpStatusCode.Created, entity);
        }
    }
}