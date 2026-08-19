using FluentValidation;
using ProductClientHub.Communication.Requests;

namespace ProductClientHub.API.UseCase.Clients.Register
{
    public class RegisterClienteValidator : AbstractValidator<RequestClientJson>
    {
        public RegisterClienteValidator()
        {

            RuleFor(client => client.Name).NotEmpty().WithMessage("O nome não pode ser vazio");
            RuleFor(client => client.Email).EmailAddress().WithMessage("O Email não é valido.");
        }
    }
}
