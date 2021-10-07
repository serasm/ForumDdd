namespace Forum.Domain.User.UserDetails
{
    public class Address
    {
        public string Town { get; }
        public string Street { get; }
        public string BuildingNumber { get; }
        public int? FlatNumber { get; }
        public string PostCode { get; }

        protected Address() {}

        private Address(
            string town,
            string street,
            string buildingNo,
            string postCode,
            int? flatNo
            )
        {
            this.Town = town;
            this.Street = street;
            this.BuildingNumber = buildingNo;
            this.PostCode = postCode;
            this.FlatNumber = flatNo;
        }

        public static Address Create(
            string town,
            string street,
            string buildingNo,
            string postCode,
            int flatNo
            )
        {
            return new Address(town, street, buildingNo, postCode, flatNo);
        }

        public static Address Create(
            string town,
            string street,
            string buildingNo,
            string postCode
            )
        {
            return new Address(town, street, buildingNo, postCode, null);
        }
    }
}
