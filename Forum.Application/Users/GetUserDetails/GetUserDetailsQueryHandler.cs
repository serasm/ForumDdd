using Dapper;
using Forum.Application.Configuration.Data;
using Forum.Application.Configuration.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Forum.Application.Users.GetUserDetails
{
    public class GetUserDetailsQueryHandler : IQueryHandler<GetUserDetailsQuery, UserDetailsDto>
    {
        private readonly ISqlConnectionFactory _sqlConnectionFactory;

        public GetUserDetailsQueryHandler(
            ISqlConnectionFactory sqlConnectionFactory
            )
        {
            this._sqlConnectionFactory = sqlConnectionFactory;
        }

        public async Task<UserDetailsDto> Handle(GetUserDetailsQuery request, CancellationToken cancellationToken)
        {
            const string sql = "Select "
                             + "[User].[EmailAddress], [Auth].[UserName], [Details].[FirstName] "
                             + "From [forum].[Users] as [User] "
                             + "Left Join [forum].[Credentials] as [Auth] on [Auth].[UserId] = [User].[Id] "
                             + "Left Join [forum].[Details] on [Details].[UserId] = [User].[Id] "
                             + "Where [User].[Id] = @UserId";

            var connection = this._sqlConnectionFactory.GetOpenConnection();

            var model = await connection.QuerySingleOrDefaultAsync<UserDetailsDto>(sql, new
            {
                UserId = request.UserId
            });

            return model;
        }
    }
}
