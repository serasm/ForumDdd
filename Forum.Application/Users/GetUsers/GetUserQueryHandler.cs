using Dapper;
using Forum.Application.Configuration.Data;
using Forum.Application.Configuration.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Forum.Application.Users.GetUsers
{
    public class GetUserQueryHandler : IQueryHandler<GetUsersQuery, List<UserDto>>
    {
        private readonly ISqlConnectionFactory _sqlConnectionFactory;

        public GetUserQueryHandler(
            ISqlConnectionFactory sqlConnectionFactory
            )
        {
            this._sqlConnectionFactory = sqlConnectionFactory;
        }

        public async Task<List<UserDto>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
        {
            const string sql = "Select [User].[Id], [Auth].[UserName], [Details].[FirstName] "
                             + "From [forum].[Users] as [User] "
                             + "Left Join [forum].[Credentials] as [Auth] on [Auth].[UserId] = [User].[Id] "
                             + "Left Join [forum].[Details] on [Details].[UserId] = [User].[Id]";

            var connection = this._sqlConnectionFactory.GetOpenConnection();

            var result = await connection.QueryAsync<UserDto>(sql);

            return result.ToList();
        }
    }
}
