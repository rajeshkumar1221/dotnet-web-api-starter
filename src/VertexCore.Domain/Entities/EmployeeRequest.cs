using VertexCore.Domain.Enums;
namespace VertexCore.Domain.Entities
{

    public class EmployeeRequest : BaseEntity<Guid>
    {
        public required string UserName { get; set; }
        public required string Title { get; set; }
        public string? Description { get; set; }
        public RequestCategory Category { get; set; }
        public RequestPriority Priority { get; set; }


    }
}
