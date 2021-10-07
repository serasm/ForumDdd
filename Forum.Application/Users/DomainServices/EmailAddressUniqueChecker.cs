using Dapper;
using Forum.Application.Configuration.Data;
using Forum.Domain.User;

namespace Forum.Application.Users.DomainServices
{
    public class EmailAddressUniqueChecker : IEmailAddressUniqueChecker
    {
        private readonly ISqlConnectionFactory _sqlConnectionFactory;

        public EmailAddressUniqueChecker(
            ISqlConnectionFactory sqlConnectionFactory
            )
        {
            this._sqlConnectionFactory = sqlConnectionFactory;
        }

        public bool IsUnique(string email)
        {
            const string sql = @"Select TOP 1 1 
                                 From [forum].[Users] as [User] 
                                 Where [User].[EmailAddress] = @Email";

            var connection = this._sqlConnectionFactory.GetOpenConnection();

            var userNumber = connection.QuerySingleOrDefault<int?>(sql,
                new
                {
                    Email = email
                });

            return !userNumber.HasValue;
        }
    }
}
