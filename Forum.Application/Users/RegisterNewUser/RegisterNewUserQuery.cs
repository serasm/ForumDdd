using Forum.Application.Configuration.Queries;

namespace Forum.Application.Users.RegisterNewUser
{
    public record RegisterNewUserQuery(string Email, string UserName) : IQuery<RegisteredUserDataDto>;
}
