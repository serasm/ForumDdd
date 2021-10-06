using Forum.Domain.Shared.Business;
using System.Linq;

namespace Forum.Domain.User.Rules
{
    public class UserAccountPasswordMustHaveAtLeastOneSymbol : IBusinessRule
    {
        private readonly string _password;

        public UserAccountPasswordMustHaveAtLeastOneSymbol(
            string password
            )
        {
            this._password = password;
        }

        public string Message => "User password must contains at least one symbol";

        public bool IsBroken() => !(this._password.Any(ch => !char.IsLetterOrDigit(ch)));
    }
}
