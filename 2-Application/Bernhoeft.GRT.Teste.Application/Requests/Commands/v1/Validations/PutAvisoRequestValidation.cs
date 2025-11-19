using Bernhoeft.GRT.Teste.Application.Requests.Queries.v1;
using Bernhoeft.GRT.Teste.Domain.Seedwork;
using FluentValidation;

namespace Bernhoeft.GRT.Teste.Application.Requests.Commands.v1.Validations
{
    public class PutAvisoRequestValidation : AbstractValidator<PutAvisoRequest>
    {
        public PutAvisoRequestValidation()
        {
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