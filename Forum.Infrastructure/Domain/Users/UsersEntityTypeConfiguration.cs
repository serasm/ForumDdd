using Forum.Domain.User;
using Forum.Domain.User.UserDetails;
using Forum.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Forum.Infrastructure.Domain.Users
{
    public class UsersEntityTypeConfiguration : IEntityTypeConfiguration<User>
    {
        internal const string Credentials = "_credentials";
        internal const string Details = "_details";
        internal const string Address = "_address";
        internal const string IdentificationData = "_identificationData";

        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users", SchemaNames.Forum);

            builder.HasKey(s => s.Id);

            builder.Property(s => s.Id).ValueGeneratedOnAdd();
            builder.Property(s => s.UniqueId).ValueGeneratedNever();

            builder.Property("_emailAddress").HasColumnName("EmailAddress");
            builder.Property("_welcomeEmailWasSend").HasColumnName("WelcomeEmailWasSend");

            builder.OwnsOne<AuthCredentials>(Credentials, y => 
            {
                y.WithOwner().HasForeignKey("UserId");

                y.ToTable("Credentials", SchemaNames.Forum);

                y.HasKey(s => s.Id);
                y.Property(s => s.Id).ValueGeneratedOnAdd();

                y.Property("_name").HasColumnName("UserName").IsRequired(false);
                y.Property("_password").HasColumnName("Password").IsRequired(false);
                y.Property("_passwordExpirationDate").HasColumnName("PasswordExpirationDate").IsRequired(false);
            });

            builder.OwnsOne<Details>(Details, y =>
            {
                y.WithOwner().HasForeignKey("UserId");

                y.ToTable("Details", SchemaNames.Forum);

                y.HasKey(s => s.Id);
                y.Property(s => s.Id).ValueGeneratedOnAdd();

                y.Property("_dateOfBirth").HasColumnName("DateOfBirth").IsRequired(false);

                y.OwnsOne<Address>(Address, x =>
                {
                    x.Property(s => s.BuildingNumber).HasColumnName("BuildingNumber").IsRequired(false);
                    x.Property(s => s.FlatNumber).HasColumnName("FlatNumber").IsRequired(false);
                    x.Property(s => s.PostCode).HasColumnName("PostCode").IsRequired(false);
                    x.Property(s => s.Street).HasColumnName("Street").IsRequired(false);
                    x.Property(s => s.Town).HasColumnName("Town").IsRequired(false);
                });

                y.OwnsOne<IdentificationData>(IdentificationData, a =>
                {
                    a.Property(s => s.FirstName).HasColumnName("FirstName").IsRequired(false);
                    a.Property(s => s.MiddleName).HasColumnName("MiddleName").IsRequired(false);
                    a.Property(s => s.LastName).HasColumnName("LastName").IsRequired(false);
                });
            });
        }
    }
}
