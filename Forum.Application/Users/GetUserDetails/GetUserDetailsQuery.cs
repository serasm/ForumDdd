using Forum.Application.Configuration.Queries;
using System;

namespace Forum.Application.Users.GetUserDetails
{
    public record GetUserDetailsQuery(int UserId) : IQuery<UserDetailsDto>;
}
