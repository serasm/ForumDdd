using Microsoft.Extensions.DependencyInjection;

namespace Forum.Infrastructure.Processing
{
    public static class CompositionRoot
    {
        private static IServiceScopeFactory _container;

        public static void SetContainer(
            IServiceScopeFactory container
            )
        {
            _container = container;
        }

        internal static IServiceScope BeginLifetimeScope()
        {
            return _container.CreateScope();
        }
    }
}
