using Forum.Domain.Shared.Business;
using Forum.Domain.User.Events;
using Forum.Domain.User.Rules;
using Forum.Domain.User.UserDetails;
using System;

namespace Forum.Domain.User
{
    public class User : Entity
    {
        public int Id { get; private set; }
        public Guid UniqueId { get; private set; }

        private Details _details;

        private AuthCredentials _credentials;

        private string _emailAddress;

        private bool _welcomeEmailWasSend;

        protected User() { }

        private User(
            string email,
            string name
            )
        {
            this.UniqueId = Guid.NewGuid();
            this._emailAddress = email;
            this._credentials = AuthCredentials.Create(name);
            this._welcomeEmailWasSend = false;

            this.AddDomainEvent(new UserRegisteredEvent(this.UniqueId));
            this.AddDomainEvent(new UserPasswordEvent(this.UniqueId));
        }

        public static User Register(
            string email,
            string name,
            IEmailAddressUniqueChecker uniqueChecker
            )
        {
            // Only two rules, the other rules will be used in other methods
            CheckRule(new UserEmailMustBeUnique(uniqueChecker, email));
            CheckRule(new UsernameMustHaveMoreThanOneCharacter(email));

            return new User(email, name);
        }

        public void ChangePassword(
            string newPassword
            )
        {
            CheckRule(new UserAccountPasswordMustHaveAtLeastOneCapitalLetter(newPassword));
            CheckRule(new UserAccountPasswordMustHaveAtLeastOneDigit(newPassword));
            CheckRule(new UserAccountPasswordMustHaveAtLeastOneSymbol(newPassword));

            this._credentials.SetPassword(newPassword);
        }

        public void MarkAsWelcomed()
        {
            this._welcomeEmailWasSend = true;
        }
    }
}
