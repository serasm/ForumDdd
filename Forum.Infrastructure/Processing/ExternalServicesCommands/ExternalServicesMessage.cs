using System;

namespace Forum.Infrastructure.Processing.ExternalServicesCommands
{
    public class ExternalServicesMessage
    {
        public Guid Id { get; set; }
        public DateTime OccurredOn { get; set; }
        public string Type { get; set; }
        public string Data { get; set; }
        public DateTime? ProccessedDate { get; set; }

        private ExternalServicesMessage() {}

        public ExternalServicesMessage(
            DateTime occurredOn,
            string type,
            string data
            )
        {
            this.Id = Guid.NewGuid();
            this.OccurredOn = occurredOn;
            this.Type = type;
            this.Data = data;
        }
    }
}
