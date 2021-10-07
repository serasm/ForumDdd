using Forum.Application.Users.IntegrationHandlers;
using System.Reflection;

namespace Forum.Infrastructure.Processing
{
    internal static class Assemblies
    {
        public static readonly Assembly Application = typeof(MarkUserAsWelcomedCommand).Assembly;
    }
}
