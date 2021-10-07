using System;

namespace Forum.Domain.User
{
    public class AuthCredentials
    {
        public int Id { get; }

        private string _name;
        private string _password;
        private DateTime? _passwordExpirationDate;

        protected AuthCredentials() {}

        private AuthCredentials(
            string name
            )
        {
            this._name = name;
        }

        public static AuthCredentials Create(
            string name
            )
        {
            return new AuthCredentials(name);
        }

        public void SetPassword(string password)
        {
            this._password = password;
            this._passwordExpirationDate = DateTime.Now.AddMonths((int)Period.HalfAYear);
        }
    }
}
