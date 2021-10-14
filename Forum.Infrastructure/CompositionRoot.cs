using Autofac;

namespace Forum.Infrastructure
{
    /*public static class CompositionRoot
    {
        private static IContainer _container;

        public static void SetContainer(IContainer container)
        {
            _container = container;
        }

        internal static ILifetimeScope BeginLifetimeScope()
        {
            return _container.BeginLifetimeScope();
        }
    }*/

    internal class CompositionRoot : ICompositionRoot
    {
        private ILifetimeScope _lifetimeScope;

        public CompositionRoot(
            ILifetimeScope lifetimeScope
            )
        {
            this._lifetimeScope = lifetimeScope;
        }

        public ILifetimeScope BeginLifetimeScope()
        {
            return this._lifetimeScope.BeginLifetimeScope();
        }
    }

    internal interface ICompositionRoot
    {
        ILifetimeScope BeginLifetimeScope();
    }
}
