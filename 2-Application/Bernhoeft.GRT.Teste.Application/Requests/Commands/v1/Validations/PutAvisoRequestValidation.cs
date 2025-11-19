using Bernhoeft.GRT.Core.Interfaces.Results;
using Bernhoeft.GRT.Teste.Application.Requests.Commom.v1;
using Bernhoeft.GRT.Teste.Application.Requests.Commom.v1.Validations;
using Bernhoeft.GRT.Teste.Application.Requests.Queries.v1;
using Bernhoeft.GRT.Teste.Application.Responses.Commands.v1;
using Bernhoeft.GRT.Teste.Application.Responses.Queries.v1;
using Bernhoeft.GRT.Teste.Domain.Seedwork;
using FluentValidation;
using MediatR;

namespace Bernhoeft.GRT.Teste.Application.Requests.Commands.v1.Validations
{
    public class PutAvisoRequestValidation : AbstractValidator<PutAvisoRequest>
    {
        public PutAvisoRequestValidation()
        {
            Include(new AvisoByIdRequestValidation());

            RuleFor(x => x.Mensagem)
                .NotNull()
                .NotEmpty()
                .MaximumLength(Constantes.ValidacoesRequisicao.Restricoes.MENSAGEM_TAMANHO_MAXIMO)
                .WithMessage(Constantes.ValidacoesRequisicao.Erros.MENSAGEM_INVALIDA);

            RuleFor(x => x.Titulo)
                .Null()
                .WithMessage(Constantes.ValidacoesRequisicao.Erros.TITULO_NAO_PERMITIDO);
        }
    }
}