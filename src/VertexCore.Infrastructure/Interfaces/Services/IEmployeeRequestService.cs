using VertexCore.Domain.Entities;

namespace VertexCore.Infrastructure.Interfaces.Services
{
    public interface IEmployeeRequestService
    {
        Task<EmployeeRequest> CreateNewSupportRequest(EmployeeRequest employeeRequest, CancellationToken cancellationToken);
    }
}
