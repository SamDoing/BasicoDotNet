using Bernhoeft.GRT.Teste.Application.Requests.Commom.v1.Validations;
using FluentValidation;

namespace Bernhoeft.GRT.Teste.Application.Requests.Queries.v1.Validations
{
    public class GetAvisoRequestValidation : AbstractValidator<GetAvisoRequest>
    {
        public GetAvisoRequestValidation()
        {
            Include(new AvisoByIdRequestValidation());
        }
    }
}