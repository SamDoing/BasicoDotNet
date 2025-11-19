using Bernhoeft.GRT.Teste.Application.Requests.Commom.v1.Validations;
using FluentValidation;

namespace Bernhoeft.GRT.Teste.Application.Requests.Commands.v1.Validations
{
    public class DeleteAvisoRequestValidation : AbstractValidator<DeleteAvisoRequest>
    {
        public DeleteAvisoRequestValidation()
        {
            Include(new AvisoByIdRequestValidation());
        }
    }
}