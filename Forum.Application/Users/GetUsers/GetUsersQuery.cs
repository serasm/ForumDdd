using Forum.Application.Configuration.Queries;
using System.Collections.Generic;

namespace Forum.Application.Users.GetUsers
{
    public record GetUsersQuery() : IQuery<List<UserDto>>;
}
