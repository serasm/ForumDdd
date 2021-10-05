namespace Forum.Domain.User
{
    public interface IEmailAddressUniqueChecker
    {
        bool IsUnique(string email);
    }
}
