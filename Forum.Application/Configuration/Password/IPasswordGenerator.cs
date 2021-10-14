namespace Forum.Application.Configuration.Password
{
    public interface IPasswordGenerator
    {
        public void SetPasswordLength(int length);
        string Generate();
    }
}
