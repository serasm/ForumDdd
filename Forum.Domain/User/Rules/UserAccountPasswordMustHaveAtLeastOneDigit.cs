using System.Linq;

namespace Forum.Domain.User.Rules
{
    public class UserAccountPasswordMustHaveAtLeastOneDigit
    {
        private readonly string _password;

        public UserAccountPasswordMustHaveAtLeastOneDigit(
            string password
            )
        {
            this._password = password;
        }

        public string Message => "User password must contain at least one digit";

        public bool IsBroken() => !(this._password.All(char.IsDigit));
    }
}
