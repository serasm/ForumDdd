using System;

namespace Forum.Infrastructure.Processing.ExternalServicesCommands
{
    public record ExternalServicesMessageDto
    {
        public Guid Id;
        public string Type;
        public string Data;
    }
}
