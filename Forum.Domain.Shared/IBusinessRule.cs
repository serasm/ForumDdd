namespace Forum.Domain.Shared
{
    public interface IBusinessRule
    {
        public string Message { get; }
        public bool IsBroken();
    }
}
