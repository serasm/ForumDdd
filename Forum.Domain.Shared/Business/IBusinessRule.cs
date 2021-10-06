namespace Forum.Domain.Shared.Business
{
    public interface IBusinessRule
    {
        public string Message { get; }
        public bool IsBroken();
    }
}
