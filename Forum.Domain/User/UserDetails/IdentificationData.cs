namespace Forum.Domain.User.UserDetails
{
    public class IdentificationData
    {
        public string FirstName { get; }
        public string MiddleName { get; }
        public string LastName { get; }

        protected IdentificationData() {}

        private IdentificationData(
            string firstName,
            string middleName,
            string lastName
            )
        {
            this.FirstName = firstName;
            this.MiddleName = middleName;
            this.LastName = lastName;
        }

        public static IdentificationData Create(
            string firstName,
            string lastName
            )
        {
            return new IdentificationData(firstName, string.Empty, lastName);
        }

        public static IdentificationData Create(
            string firstName,
            string middleName,
            string lastName
            )
        {
            return new IdentificationData(firstName, middleName, lastName);
        }
    }
}
