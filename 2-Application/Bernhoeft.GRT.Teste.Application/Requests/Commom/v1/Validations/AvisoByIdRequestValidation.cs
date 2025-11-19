using Bernhoeft.GRT.Teste.Domain.Seedwork;
using FluentValidation;

namespace Bernhoeft.GRT.Teste.Application.Requests.Commom.v1.Validations
{
    public class AvisoByIdRequestValidation : AbstractValidator<AvisoByIdRequestBase>
    {
        public AvisoByIdRequestValidation()
        {
            RuleFor(static x => x.Id).GreaterThan(0)
                .WithMessage(Constantes.ValidacoesRequisicao.Erros.ID_INVALIDO);
        }
    }
}
