using System;

namespace Forum.Domain.User.UserDetails
{
    public class Details
    {
        public int Id { get; private set; }

        private Address _address;
        private IdentificationData _identificationData;

        private DateTime? _dateOfBirth;

        protected Details() {}

        private Details(
            Address address,
            IdentificationData identificationData,
            DateTime? birthDate
            )
        {
            this._address = address;
            this._identificationData = identificationData;
            this._dateOfBirth = birthDate;
        }

        public static Details Create(
            Address address,
            IdentificationData identificationData,
            DateTime? birthDate
            )
        {
            return new Details(address, identificationData, birthDate);
        }

        public static Details Create(
            Address address,
            IdentificationData identificationData
            )
        {
            return new Details(address, identificationData, null);
        }
    }
}
