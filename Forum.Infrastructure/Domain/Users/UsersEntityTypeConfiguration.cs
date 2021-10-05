using Forum.Domain.User;
using Forum.Domain.User.UserDetails;
using Forum.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Forum.Infrastructure.Domain.Users
{
    public class UsersEntityTypeConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users", SchemaNames.Users);

            builder.HasKey(s => s.Id);
            builder.HasKey(s => s.UniqueId);

            builder.Property(s => s.Id).ValueGeneratedOnAdd();
            builder.Property(s => s.UniqueId).ValueGeneratedNever();

            builder.Property("_emailAddress").HasColumnName("EmailAddress");
            builder.Property("_welcomeEmailWasSend").HasColumnName("WelcomeEmailWasSend");

            builder.OwnsOne<AuthCredentials>("_credentials", y => 
            {
                y.WithOwner().HasForeignKey("UserId");

                y.ToTable("Credentials", SchemaNames.Users);

                y.HasKey(s => s.Id);

                y.Property(s => s.Id).ValueGeneratedOnAdd();

                y.Property("_name").HasColumnName("UserName").IsRequired(false);
                y.Property("_password").HasColumnName("Password").IsRequired(false);
                y.Property("_passwordExpirationDate").HasColumnName("PasswordExpirationDate").IsRequired(false);
            });

            builder.OwnsOne<Details>("_details", y =>
            {
                y.WithOwner().HasForeignKey("UserId");

                y.ToTable("Details", SchemaNames.Users);

                y.HasKey(s => s.Id);
                y.Property(s => s.Id).ValueGeneratedOnAdd();

                y.Property("_dateOfBirth").HasColumnName("DateOfBirth").IsRequired(false);

                y.OwnsOne<Address>("_address", x =>
                {
                    x.Property(s => s.BuildingNumber).IsRequired(false);
                    x.Property(s => s.FlatNumber).IsRequired(false);
                    x.Property(s => s.PostCode).IsRequired(false);
                    x.Property(s => s.Street).IsRequired(false);
                    x.Property(s => s.Town).IsRequired(false);
                });

                y.OwnsOne<IdentificationData>("_identificationData", a =>
                {
                    a.Property(s => s.FirstName).IsRequired(false);
                    a.Property(s => s.MiddleName).IsRequired(false);
                    a.Property(s => s.LastName).IsRequired(false);
                });
            });
        }
    }
}
