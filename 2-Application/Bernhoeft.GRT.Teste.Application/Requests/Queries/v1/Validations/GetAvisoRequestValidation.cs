using Bernhoeft.GRT.Core.Interfaces.Results;
using Bernhoeft.GRT.Teste.Application.Requests.Commom.v1;
using Bernhoeft.GRT.Teste.Application.Requests.Commom.v1.Validations;
using Bernhoeft.GRT.Teste.Application.Requests.Queries.v1;
using Bernhoeft.GRT.Teste.Application.Responses.Commands.v1;
using Bernhoeft.GRT.Teste.Application.Responses.Queries.v1;
using FluentValidation;
using MediatR;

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