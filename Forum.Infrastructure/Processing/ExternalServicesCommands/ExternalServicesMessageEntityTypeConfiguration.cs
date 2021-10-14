using Forum.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Forum.Infrastructure.Processing.ExternalServicesCommands
{
    public class ExternalServicesMessageEntityTypeConfiguration : IEntityTypeConfiguration<ExternalServicesMessage>
    {
        public void Configure(EntityTypeBuilder<ExternalServicesMessage> builder)
        {
            builder.ToTable("ExternalServiceMessages", SchemaNames.Application);

            builder.HasKey(s => s.Id);
            builder.Property(s => s.Id).ValueGeneratedNever();
        }
    }
}
