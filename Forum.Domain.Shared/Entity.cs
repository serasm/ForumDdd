namespace Forum.Domain.Shared
{
    public abstract class Entity
    {
        protected static void CheckRule(IBusinessRule rule)
        {
            if (rule.IsBroken())
            {
                // TODO: coś przekazać
                throw new BusinessRuleValidationException();
            }
        }
    }
}
