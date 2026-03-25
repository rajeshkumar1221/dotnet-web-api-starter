using VertexCore.Infrastructure.Identity;
using VertexCore.Infrastructure.Interfaces.Services;

namespace VertexCore.Infrastructure.Services.EmployeeRequest
{
    public class EmployeeRequestService : IEmployeeRequestService
    {
        private readonly ApplicationDbContext _context;

        public EmployeeRequestService(ApplicationDbContext context)
        {
            _context = context;
        }
        async Task<Domain.Entities.EmployeeRequest> IEmployeeRequestService.CreateNewSupportRequest(Domain.Entities.EmployeeRequest employeeRequest, CancellationToken cancellationToken)
        {
            if (employeeRequest.Id == Guid.Empty)
                employeeRequest.Id = Guid.NewGuid();

            _context.EmployeeRequest.Add(employeeRequest);
            await _context.SaveChangesAsync(cancellationToken);
            return employeeRequest;
        }
    }
}
