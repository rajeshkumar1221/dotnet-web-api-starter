using MediatR;
using VertexCore.Application.Common.Models;
using VertexCore.Domain.Enums;
using VertexCore.Infrastructure.Interfaces.Services;

namespace VertexCore.Application.Commands.EmployeeRequest
{
    public class CreateNewEmployeeRequestCommand : IRequest<Result>
    {
        public required string UserName { get; set; }
        public required string Title { get; set; }
        public string? Description { get; set; }
        public RequestCategory Category { get; set; }
        public RequestPriority Priority { get; set; }
    }

    public class CreateNewEmployeeRequestCommandHandler : IRequestHandler<CreateNewEmployeeRequestCommand, Result>
    {
        private readonly IEmployeeRequestService _employeeRequestService;
        public CreateNewEmployeeRequestCommandHandler(IEmployeeRequestService employeeRequestService)
        {
            _employeeRequestService = employeeRequestService;
        }
        public async Task<Result> Handle(CreateNewEmployeeRequestCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var employeeRequest = new VertexCore.Domain.Entities.EmployeeRequest
                {
                    Id = Guid.NewGuid(),
                    UserName = request.UserName,
                    Title = request.Title,
                    Description = request.Description,
                    Category = request.Category,
                    Priority = request.Priority,
                };
                var result = _employeeRequestService.CreateNewSupportRequest(employeeRequest, cancellationToken);
                if (result == null)
                    return Result.Failure("ServiceRequestfailed", "Failed to create Service request");
                return Result.Success("Service request created successfully");
            }
            catch (Exception ex)
            {
                return Result.Failure(ex, "Failed to create Service request.");
            }
        }
    }
}
