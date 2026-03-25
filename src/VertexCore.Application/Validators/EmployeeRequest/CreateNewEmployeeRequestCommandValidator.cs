using FluentValidation;
using VertexCore.Application.Commands.EmployeeRequest;

namespace VertexCore.Application.Validators.EmployeeRequest
{
    public class CreateNewEmployeeRequestCommandValidator : AbstractValidator<CreateNewEmployeeRequestCommand>
    {
        public CreateNewEmployeeRequestCommandValidator()
        {
            RuleFor(x => x.UserName)
              .NotEmpty()
              .WithErrorCode("VALIDATION_ERROR")
              .WithMessage("User name is required.");
        }
    }
}
