using ProductClientHub.Communication.Requests;
using ProductClientHub.Communication.Responses;
using System.Runtime.InteropServices;

namespace ProductClientHub.API.UseCase.Clients.Register
{
    public class RegisterClientUseCase
    {
        public ResponseClientJson Execute(RequestClientJson request)
        {

            var validator = new RegisterClienteValidator();

            var result = validator.Validate(request);

            if(result.IsValid == false)
            {
                throw new ArgumentException("ERRO NOS DADOS RECEBIDOS");
            }

            return new ResponseClientJson();
        }
    }
}
