using Forum.Domain.Shared.Business;
using System;

namespace Forum.Domain.User.Rules
{
    public class UserMustBeAtLeast12YearsOld : IBusinessRule
    {
        private DateTime _dateOfBirth;

        public UserMustBeAtLeast12YearsOld(
            DateTime dateOfBirth
            )
        {
            this._dateOfBirth = dateOfBirth;
        }

        public string Message => "You must be at least 12 years old";

        public bool IsBroken()
        {
            var currentDate = DateTime.Now;
            var date12YearsAgo = new DateTime(currentDate.Year - 12, currentDate.Month, currentDate.Day);

            return this._dateOfBirth < date12YearsAgo;
        }
    }
}
