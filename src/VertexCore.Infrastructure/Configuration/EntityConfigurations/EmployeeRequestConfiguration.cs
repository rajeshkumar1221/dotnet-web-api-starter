using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VertexCore.Domain.Entities;

namespace VertexCore.Infrastructure.Configuration.EntityConfigurations
{
    public class EmployeeRequestConfiguration : IEntityTypeConfiguration<EmployeeRequest>
    {
        public void Configure(EntityTypeBuilder<EmployeeRequest> builder)
        {
            builder.ToTable("EmployeeRequest");
            builder.HasKey(s => s.Id);
            builder.Property(s => s.UserName)
                   .IsRequired();
            builder.Property(s => s.Title);
            builder.Property(s => s.Description);
            builder.Property(s => s.Category);
            builder.Property(s => s.Priority);
        }
    }
}
