using Bernhoeft.GRT.Teste.Application.Requests.Queries.v1;
using Bernhoeft.GRT.Teste.Domain.Seedwork;
using FluentValidation;

namespace Bernhoeft.GRT.Teste.Application.Requests.Commands.v1.Validations
{
    public class PostAvisoRequestValidation : AbstractValidator<PostAvisoRequest>
    {
        public PostAvisoRequestValidation()
        {
            RuleFor(x => x.Mensagem)
                .NotNull()
                .NotEmpty()
                .MaximumLength(Constantes.ValidacoesRequisicao.Restricoes.MENSAGEM_TAMANHO_MAXIMO)
                .WithMessage(Constantes.ValidacoesRequisicao.Erros.MENSAGEM_INVALIDA);

            RuleFor(x => x.Titulo)
                .NotNull()
                .NotEmpty()
                .MaximumLength(Constantes.ValidacoesRequisicao.Restricoes.TITULO_TAMANHO_MAXIMO)
                .WithMessage(Constantes.ValidacoesRequisicao.Erros.TITULO_INVALIDO);
        }
    }
}