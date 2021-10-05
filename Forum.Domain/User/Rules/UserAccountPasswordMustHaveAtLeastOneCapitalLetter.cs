using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Forum.Domain.User.Rules
{
    public class UserAccountPasswordMustHaveAtLeastOneCapitalLetter
    {
        private readonly string _password;

        public UserAccountPasswordMustHaveAtLeastOneCapitalLetter(
            string password
            )
        {
            this._password = password;
        }

        public string Message => "Password must contain at least one capital letter";

        public bool IsBroken() => !(this._password.Any(char.IsUpper));
    }
}
